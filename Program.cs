using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;
using System.Linq;


namespace WebApplication2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddIdentity<User, IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();

            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();   // 👈 هنا الصح
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                if (!context.Vaccines.Any())
                {


                    context.Vaccines.AddRange(
    new VaccinesModel
    {
        VaccineName = "BCG",
        Description = "Tuberculosis vaccine",
        DosesCount = 1,
        Age = 0,
        SideEffects = "None",
        MaxDelayDays = 30
    },

    new VaccinesModel
    {
        VaccineName = "Polio",
        Description = "Polio vaccine",
        DosesCount = 3,
        Age = 2,
        SideEffects = "Mild fever",
        MaxDelayDays = 30
    },

    new VaccinesModel
    {
        VaccineName = "MMR",
        Description = "Measles vaccine",
        DosesCount = 1,
        Age = 12,
        SideEffects = "Rash",
        MaxDelayDays = 30
    }


                 );


                    try
                    {
                        context.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("ERROR: " + ex.InnerException?.Message);
                        throw;
                    }

                }
            }


            app.Run();
        }
    }
}
