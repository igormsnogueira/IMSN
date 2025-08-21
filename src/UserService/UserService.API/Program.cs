using UserService.Domain.Interfaces;
using UserService.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using UserService.Application.Mapping;
using UserService.Application.Messaging;
using UserService.Infrastructure.Messaging;
using UserService.Application.Interfaces;
using UserService.Infrastructure.Services;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("AccountDb"))
           .EnableSensitiveDataLogging()
           .UseLoggerFactory(LoggerFactory.Create(builder => builder.AddConsole()))
);

builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);
builder.Services.AddMediatR(typeof(UserService.Application.AssemblyReference).Assembly);
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

string rabbitMqConnString = builder.Configuration.GetValue<string>("RabbitMQ:ConnectionString");
builder.Services.AddSingleton<IEventPublisher>(sp => new EventPublisher(rabbitMqConnString));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();