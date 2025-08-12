using AccountService.Application.Messaging;
using AccountService.Domain.Repositories;
using AccountService.Infrastructure.Messaging;
using AccountService.Infrastructure.Persistence;
using AccountService.Infrastructure.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AccountDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("AccountDb"))
           .EnableSensitiveDataLogging()
           .UseLoggerFactory(LoggerFactory.Create(builder => builder.AddConsole()))
);
builder.Services.AddMediatR(typeof(AccountService.Application.AssemblyReference).Assembly);

builder.Services.AddScoped<IAccountRepository, AccountRepository>();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

string rabbitMqConnString = builder.Configuration.GetValue<string>("RabbitMQ:ConnectionString");
builder.Services.AddSingleton<IEventPublisher>(sp => new EventPublisher(rabbitMqConnString));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseAuthorization();

app.MapControllers();

app.Run();
