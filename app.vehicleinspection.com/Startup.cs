using System.IO;
using app.vehicleinspection.com.Implementation;
using app.vehicleinspection.com.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi;

namespace app.vehicleinspection.com
{
    public class Startup
    {
        private readonly IConfiguration _configuration;

        public Startup(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddTransient<VehicleInspection.ILog.ILog, VehicleInspection.LogNLog.LogNLog>();

            bool isSqlServerDatabase = true;

            if (_configuration.GetConnectionString("IsSqlServer") != null)
                bool.TryParse(_configuration.GetConnectionString("IsSqlServer"), out isSqlServerDatabase);

            if (isSqlServerDatabase)
                services.AddTransient<IAppRepository, AppRepository>();
            else
                services.AddTransient<IAppRepository, MySqlAppRepository>();

            services.AddSession();
            services.AddResponseCompression();
            services.AddMemoryCache();
            services.AddDirectoryBrowser();

            // Swagger
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Vehicle Inspection",
                    Description = "Doc consists all API endpoints",
                    Version = "v1"
                });
            });

            // CORS
            services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy", builder =>
                    builder.AllowAnyOrigin()
                           .AllowAnyMethod()
                           .AllowAnyHeader());
            });

            // Controllers (replaces AddMvc + CompatibilityVersion)
            services.AddControllers()
                .AddJsonOptions(options =>
                {
                    // Preserve original property casing (like old 2.2)
                    options.JsonSerializerOptions.PropertyNamingPolicy = null;
                });
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseForwardedHeaders(new ForwardedHeadersOptions
            {
                ForwardedHeaders =
                    ForwardedHeaders.XForwardedFor |
                    ForwardedHeaders.XForwardedProto
            });

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseHsts();
            }

            app.UseHttpsRedirection();


            app.UseSession();

            app.UseStaticFiles();

            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(
                    Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images")),
                RequestPath = "/wwwroot/Images"
            });

            app.UseDirectoryBrowser(new DirectoryBrowserOptions
            {
                FileProvider = new PhysicalFileProvider(
                    Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images")),
                RequestPath = "/wwwroot/Images"
            });

            app.UseRouting();

            app.UseCors("CorsPolicy");

            app.UseResponseCompression();

            // Swagger
            app.UseSwagger();

            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Vehicle Inspection API");
                c.DefaultModelsExpandDepth(-1);
            });

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
