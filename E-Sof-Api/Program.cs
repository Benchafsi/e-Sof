
using E_Sof_Api.Data;
using E_Sof_Api.Services;
using Microsoft.EntityFrameworkCore;

namespace E_Sof_Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            // Register the DbContext with connection string from configuration
            builder.Services
                .AddDbContext<EShopDbContext>(
                    options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Register your application services
            builder.Services.AddScoped<ProductsService>();
            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services
                .AddCors(
                    options =>
                    {
                        options.AddPolicy(
                            "AllowAll",
                            policy =>
                            {
                                policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
                            });
                    });

            var app = builder.Build();

            using(var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<EShopDbContext>();
                var logger = app.Logger;

                try
                {
                    logger.LogInformation("Applying EF Core migrations");
                    db.Database.Migrate();
                    db.Database.EnsureCreated();
                    logger.LogInformation("Starting database seeding");
                    DatabaseSeeder.Seed(db);
                    logger.LogInformation("Database seeding completed.");
                }
                catch(Exception ex)
                {
                    logger.LogError(ex, "Fatal error during migration/seeding.");
                    throw;
                }
            }

            // Configure the HTTP request pipeline.
            if(app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            //app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();
            app.UseCors("AllowAll");
            app.Run();
        }
    }
}
