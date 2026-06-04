using DatabaseFirst.Data;
using DatabaseFirst.Exceptions;
using DatabaseFirst.Models;
using DatabaseFirst.Models.Dtos;
using Microsoft.EntityFrameworkCore;

namespace DatabaseFirst.Services;

public class PatientsService(DbFirstContext dbFirstContext) : IPatientsService
{
    public async Task<ICollection<PatientDto>> FindPatientsAsync(string? search)
    {
        var pattern = $"%{search}%";
        return await dbFirstContext.Patients
            .Where(p => EF.Functions.Like(p.FirstName, pattern) || EF.Functions.Like(p.LastName, pattern))
            .Select(p => new PatientDto
            {
                Pesel = p.Pesel,
                FirstName = p.FirstName,
                LastName = p.LastName,
                Age = p.Age,
                Sex = p.Sex,
                Admissions = p.Admissions
                    .Select(a => new AdmissionDto
                    {
                        Id = a.Id,
                        AdmissionDate = a.AdmissionDate,
                        DischargeDate = a.DischargeDate,
                        Ward = new WardDto
                        {
                            Id = a.Ward.Id,
                            Name = a.Ward.Name,
                            Description = a.Ward.Description
                        }
                    })
                    .ToList(),
                BedAssignments = p.BedAssignments
                    .Select(ba => new BedAssignmentDto
                    {
                        Id = ba.Id,
                        From = ba.From,
                        To = ba.To,
                        Bed = new BedDto
                        {
                            Id = ba.Bed.Id,
                            BedType = new BedTypeDto
                            {
                                Id = ba.Bed.BedType.Id,
                                Name = ba.Bed.BedType.Name,
                                Description = ba.Bed.BedType.Description
                            },
                            Room = new RoomDto
                            {
                                Id = ba.Bed.Room.Id,
                                HasTv = ba.Bed.Room.HasTv,
                                Ward = new WardDto
                                {
                                    Id = ba.Bed.Room.Ward.Id,
                                    Name = ba.Bed.Room.Ward.Name,
                                    Description = ba.Bed.Room.Ward.Description
                                }
                            }
                        }
                    })
                    .ToList()
            })
            .ToListAsync();
    }

    public async Task AssignBedToPatient(string pesel, AssignBedDto assignBedDto)
    {
        var patient = await dbFirstContext.Patients.FirstOrDefaultAsync(p => p.Pesel == pesel);
        if (patient == null)
            throw new NotFoundException($"Patient with pesel {pesel} does not exist.");

        var bed = await dbFirstContext.Beds
            .Where(b => b.BedType.Name == assignBedDto.BedType)
            .Where(b => b.Room.Ward.Name == assignBedDto.Ward)
            .FirstOrDefaultAsync(b => !b.BedAssignments
                .Any(ba => (ba.To == null || assignBedDto.From < ba.To) && (assignBedDto.To == null || assignBedDto.To > ba.From)));
        if (bed == null)
            throw new NotFoundException($"No available beds for Type: {assignBedDto.BedType} and Ward: {assignBedDto.Ward}.");

        await dbFirstContext.BedAssignments.AddAsync(new BedAssignment
        {
            From = assignBedDto.From,
            To = assignBedDto.To,
            Bed = bed,
            PatientPeselNavigation = patient
        });
        await dbFirstContext.SaveChangesAsync();
    }
}