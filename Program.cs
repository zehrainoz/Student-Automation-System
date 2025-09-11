using Microsoft.EntityFrameworkCore;
using StudentAutomationSystem.Api.Data;
using StudentAutomationSystem.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<UserService>();
builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();
//app.UseHttpsRedirection();
app.Run();

