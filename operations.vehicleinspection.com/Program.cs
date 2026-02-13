using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;

var builder = WebApplication.CreateBuilder(args);

// ✅ Controllers + Newtonsoft (same behavior as .NET Core 2.2)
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
    operations.vehicleinspection.com.Interfaces.IBackOfficeRepository,
    operations.vehicleinspection.com.Implementation.BackOfficeRepository>();

builder.Services.AddMemoryCache();

var app = builder.Build();

// ✅ Middleware pipeline
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Operations Vehicle Inspection V1");
});


app.UseRouting();

app.UseCors("AllowAll");


app.UseAuthorization();

app.MapControllers();

app.Run();
