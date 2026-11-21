using Microsoft.EntityFrameworkCore;
using Elayio.Data;
using Elayio.Services;
using Elayio.Middleware;
using FluentValidation;
using Elayio.DTOs.Validators;

var builder = WebApplication.CreateBuilder(args);

// 1. Σύνδεση DbContext με SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Εγγραφή του BookingService
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<GlobalValidationHandler>();
builder.Services.AddScoped<GlobalExceptionHandler>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateBookingDtoValidator>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<GlobalExceptionHandler>();
app.UseMiddleware<GlobalValidationHandler>();

app.UseHttpsRedirection();
app.MapControllers();
app.Run();