using Microsoft.Extensions.Options;
using RomeTownAssessmentGrading.BusinessLogic.Dtos;
using RomeTownAssessmentGrading.WebApi;
using System.Net.Mail;
using RomeTownAssessmentGrading.Infrastructure.MockData.BasicSeeding;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.Configure<AppSettings>(
    builder.Configuration.GetSection("AppSettings"));
builder.Services.AddDatabase().
    RegisterServices().
    RegisterSwagger();
builder.Services.AddSingleton(resolver =>
    resolver.GetRequiredService<IOptions<AppSettings>>().Value);
builder.Services.AddTransient<SmtpClient>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseSeeding();
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
