using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

// CC2026: Added OpenTelemetry for monitoring and observability
using Microsoft.OpenTelemetry;

namespace BPCalculator
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.

        // CC2026: Removed original as part of OpenTelemetry integration, replaced with new ConfigureServices method below
        // public void ConfigureServices(IServiceCollection services)
        //      {
        //    services.AddRazorPages();
        // }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddRazorPages();

            if (!string.IsNullOrWhiteSpace(
                Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]))
            {
                services.AddOpenTelemetry()
                    .UseMicrosoftOpenTelemetry(options =>
                    {
                        options.Exporters = ExportTarget.AzureMonitor;
                    });
            }
            else
            {
                Console.Error.WriteLine(
                    "Application Insights telemetry is not configured.");
            }
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Error");
            }

            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapRazorPages();
            });
        }
    }
}
