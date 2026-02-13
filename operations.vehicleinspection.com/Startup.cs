using System.IO;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi;
using operations.vehicleinspection.com.Implementation;
using operations.vehicleinspection.com.Interfaces;

namespace operations.vehicleinspection.com
{
    /// <summary>
    /// Start of the application.
    /// </summary>
    public class Startup
    {
        private readonly IConfiguration _configuration;

        public Startup(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            // Logging
            services.AddTransient<VehicleInspection.ILog.ILog, VehicleInspection.LogNLog.LogNLog>();

            // Database selection
            bool isSqlServerDatabase = true;

            if (_configuration.GetConnectionString("IsSqlServer") != null)
                bool.TryParse(_configuration.GetConnectionString("IsSqlServer"), out isSqlServerDatabase);

            if (isSqlServerDatabase)
                services.AddTransient<IBackOfficeRepository, BackOfficeRepository>();
            else
                services.AddTransient<IBackOfficeRepository, MySqlBackOfficeRepository>();

            // Sessions, compression, caching
            services.AddSession();
            services.AddResponseCompression();
            services.AddMemoryCache();
            services.AddDirectoryBrowser();

            // Swagger
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Operations Vehicle Inspection",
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
                    // Preserve original property casing (like old 2.2 behavior)
                    options.JsonSerializerOptions.PropertyNamingPolicy = null;
                });
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            // Forwarded headers (for proxy / load balancer)
            app.UseForwardedHeaders(new ForwardedHeadersOptions
            {
                ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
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

            // Swagger middleware
            app.UseSwagger();

            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Vehicle Inspection API");
                c.DefaultModelsExpandDepth(-1);
            });

            // Endpoint routing (replaces UseMvc)
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
