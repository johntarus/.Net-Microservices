using CommandsService.AsyncDataService;
using CommandsService.Data;
using CommandsService.EventProcessing;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;
var env = builder.Environment;

// Configure Services
// if (env.IsProduction())
// {
//     Console.WriteLine("--> Using SqlServer Db");
//     // Uncomment when you have SQL Server configured
//     // builder.Services.AddDbContext<AppDbContext>(opt =>
//     //     opt.UseSqlServer(configuration.GetConnectionString("PlatformsConn")));
//     
//     builder.Services.AddDbContext<AppDbContext>(opt =>
//         opt.UseInMemoryDatabase("InMem"));
// }
// else
// {
     Console.WriteLine("--> Using InMem Db");
     builder.Services.AddDbContext<AppDbContext>(opt =>
         opt.UseInMemoryDatabase("InMem"));
// }

builder.Services.AddScoped<ICommandRepo, CommandRepo>();
builder.Services.AddControllers();
builder.Services.AddHostedService<MessageBusSubscriber>();
builder.Services.AddSingleton<IEventProcessor, EventProcessor>();
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "CommandsService", Version = "v1" });
});

var app = builder.Build();

// Configure Middleware
// if (app.Environment.IsDevelopment())
// {
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "CommandsService v1"));
// }

app.UseRouting();
app.MapControllers();

app.Run();