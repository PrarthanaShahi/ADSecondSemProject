using L3C4WebApi.Data;
using L3C4WebApi.Data.Entities;
using L3C4WebApi.Middlewares;
using L3C4WebApi.Models;
using L3C4WebApi.Services.Implementations;
using L3C4WebApi.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<Student>(
    builder.Configuration.GetSection("Student")
    );


builder.Services.AddDbContext<AppDbContext>(
    options => options.UseNpgsql(builder.Configuration.GetConnectionString("Postgres"))
);

builder.Services.AddScoped<IModuleService,ModuleService>();
builder.Services.AddScoped<IAuthService, AuthService>();

//identity framework registration
builder.Services.AddIdentity<User, IdentityRole<Guid>>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddCors(options =>
{
	// Development - open to all origins
	options.AddPolicy("all", policy =>
	{
		policy.AllowAnyOrigin()
			  .AllowAnyMethod()
			  .AllowAnyHeader();
	});
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("all");

app.UseHttpsRedirection();


app.UseMiddleware<RequestLoggerMiddleware>();

app.UseAuthentication();
app.UseAuthorization();



app.MapControllers();

using (var scope = app.Services.CreateScope())
{
	var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
	db.Database.Migrate();
}


app.Run();
