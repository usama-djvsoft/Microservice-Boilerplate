using Microsoft.EntityFrameworkCore;
using UserMgmtService.Application.Extensions;
using UserMgmtService.Application.Middleware;
using UserMgmtService.Repository.DB;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


var config = builder.Configuration;
var provider = config["DatabaseSettings:Provider"] ?? "MSSQL";
var services = builder.Services;

if (provider == "MSSQL")
{
    var conn = config["DatabaseSettings:MSSQL:ConnectionString"];
    services.AddDbContext<AppDbContext>(opt =>
        opt.UseSqlServer(conn));
}
else if (provider == "PostgreSQL")
{
    var conn = config["DatabaseSettings:PostgreSQL:ConnectionString"];
    services.AddDbContext<AppDbContext>(opt =>
        opt.UseNpgsql(conn));
}
else
{
    throw new Exception("Unsupported DB provider.");
}

services.AddApplicationServices();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
