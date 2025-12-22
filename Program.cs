using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using ToDoList.Api.Data;
using ToDoList.Api.Interface;
using ToDoList.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddFluentValidationAutoValidation();

var connectionString = builder.Configuration.GetConnectionString("ToDoList");
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(connectionString));

builder.Services.AddScoped<ITodoListService, TodoListService>();
builder.Services.AddScoped<IStatusService, StatusServices>();
builder.Services.AddControllers();

var app = builder.Build();

// app.MapToDoListEndPointsAsync();

await app.MigrateDbAsync();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
