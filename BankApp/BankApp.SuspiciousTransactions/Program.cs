using BankApp.Data;
using BankApp.Services;
using BankApp.SuspiciousTransactions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddScoped<ISuspiciousTransactionService, SuspiciousTransactionService>();
builder.Services.AddScoped<SuspiciousTransactionRunner>();

using var host = builder.Build();
using var scope = host.Services.CreateScope();
var runner = scope.ServiceProvider.GetRequiredService<SuspiciousTransactionRunner>();
var reportFolder = Path.GetFullPath(builder.Configuration["ReportFolder"] ?? "Reports");

await runner.RunAsync(reportFolder);
Console.WriteLine("Done.");



