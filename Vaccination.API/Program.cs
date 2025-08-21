using Microsoft.EntityFrameworkCore;
using Vaccination.Infrastructure.Contexts;
using Vaccination.Domain;
using Vaccination.Infrastructure;
using MediatR;
using FluentValidation;
using Vaccination.Domain.Interfaces;
using Vaccination.Application.Commands;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
});
});

builder.Services.AddMediatR(cfg =>
{
    cfg.AddOpenRequestPreProcessor(typeof(ValidationBehavior<>));
    cfg.RegisterServicesFromAssemblyContaining<RegisterUserCommand>();
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<VaccineContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddTransient<IRepository, Repository>();

builder.Services.AddValidatorsFromAssembly(typeof(RegisterVaccineCommandValidator).Assembly);

//builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseCors("AllowFrontend");

app.MapControllers();

app.Run();
