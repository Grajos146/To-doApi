using FluentValidation;
using ToDoList.Api.Data;
using ToDoList.Api.MyEndPoints;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidatorsFromAssemblyContaining<Program>();

var connectionString = builder.Configuration.GetConnectionString("ToDoList");
builder.Services.AddDbContext<ToDoListContext>(options => 
options.UseSqlite(connectionString));
    
var app = builder.Build();

app.MapToDoListEndPointsAsync();
app.MapStatusEndPointAsync();

await app.MigrateDbAsync();

app.Run();