namespace Api
{
    using Application.Interfaces.Modules.Art;
    using Application.Logic.Art;
    using Data.Logic.Modules.Art;
    using Domain.Logic.Interfaces.Repository.Modules.Art;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.OpenApi.Models;

    public class Startup
    {
        private readonly IConfiguration _configuration;

        public Startup(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();
            services.AddAutoMapper(typeof(Startup));

            services.AddSwaggerGen(c => { c.SwaggerDoc("v1", new OpenApiInfo { Title = "Api", Version = "v1" }); });

            //services.AddScoped((_) => new BIContext(_configuration.GetConnectionString("BIConnection")));

            services.AddScoped(typeof(IArtJsonSincronizacaoMobileRepository), typeof(ArtJsonSincronizacaoMobileRepository));
            services.AddScoped(typeof(IArtJsonSincronizacaoMobileApplication), typeof(ArtJsonSincronizacaoMobileApplication));
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Api v1"));
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthorization();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}