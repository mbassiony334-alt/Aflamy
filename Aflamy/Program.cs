using Aflamy.Areas.admin.Models;
using Aflamy.Data;
using Aflamy.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Aflamy
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<CinemaContext>(OP => OP.UseSqlServer(
                builder.Configuration.GetConnectionString("Mycineam")));
            builder.Services.AddScoped<IRepo<CinemaModel>, Reposatory<CinemaModel>>();
            builder.Services.AddScoped<IRepo<ActorsModel>, Reposatory<ActorsModel>>();
            builder.Services.AddScoped<IRepo<MoviesModel>, Reposatory<MoviesModel>>();

            builder.Services.AddIdentity<AppUseModel, IdentityRole>(op =>
            {
                op.User.RequireUniqueEmail = true;
                op.Password.RequiredLength = 6;
                op.Password.RequireNonAlphanumeric = false;
                op.Password.RequireUppercase = true;

            }).AddEntityFrameworkStores<CinemaContext>();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
          

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                  name: "areas",
                  pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
                );

                endpoints.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            });
            app.Run();
        }
    }
}
