using Microsoft.EntityFrameworkCore;
using SchoolAPI.Models;
using SchoolAPI.Repositories;

var builder = WebApplication.CreateBuilder(args);

// --- Services ---

// DbContext avec SQL Server
builder.Services.AddDbContext<SchoolDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SchoolConnection")));

// AutoMapper
builder.Services.AddAutoMapper(typeof(Program));

// Repository (Partie IV)
builder.Services.AddScoped<IUniversityRepository, SchoolRepository>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// --- Pipeline ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
