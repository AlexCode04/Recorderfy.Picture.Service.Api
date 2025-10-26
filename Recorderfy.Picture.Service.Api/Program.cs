using Microsoft.EntityFrameworkCore;
using Recorderfy.Service.Picture.BILL.Interfaces;
using Recorderfy.Service.Picture.BILL.Services;
using Recorderfy.Service.Picture.DAL;
using Recorderfy.Service.Picture.DAL.Interfaces;
using Recorderfy.Service.Picture.DAL.Repository;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Injection of dependencies
builder.Services.AddScoped<IFoto, FotoRepository>();
builder.Services.AddScoped<IFotoService, FotoService>();

var app = builder.Build();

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
