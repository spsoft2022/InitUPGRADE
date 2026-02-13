using System;
using app.vehicleinspection.com.Implementation;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;

var builder = WebApplication.CreateBuilder(args);

// ✅ REQUIRED for Session
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ✅ Controllers + Newtonsoft
builder.Services.AddControllers()
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
        options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
    });

// ✅ Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = "Operations Vehicle Inspection",
        Description = "Doc consists all API endpoints",
        Version = "v1"
    });
});

builder.Services.AddTransient<
    VehicleInspection.ILog.ILog,
    VehicleInspection.LogNLog.LogNLog>();

builder.Services.AddScoped<
    app.vehicleinspection.com.Interfaces.IAppRepository,
    app.vehicleinspection.com.Implementation.MySqlAppRepository>();

builder.Services.AddMemoryCache();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "NEW UPDATED");
});



app.UseRouting();

app.UseCors("AllowAll");

// ✅ REQUIRED for Session
app.UseSession();

app.UseAuthorization();

app.MapControllers();

app.Run();
