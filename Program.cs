using System.Text.Json.Serialization;
using DatabaseFirst.Data;
using DatabaseFirst.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});
builder.Services.AddOpenApi();
builder.Services.AddScoped<IPatientsService, PatientsService>();
builder.Services.AddDbContext<DbFirstContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddRouting(options =>
{
    options.LowercaseUrls = true;
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "v1"));
}

app.UseAuthorization();

app.MapControllers();

app.Run();

//komendy w terminalu
//dotnet ef dbcontext scaffold Name=ConnectionStrings:DefaultConnection --context-dir Data --output-dir Models Microsoft.EntityFrameworkCore.SqlServer -> odtwarza bazę danych w kodzie