using BookNest.DatabaseContext;
using BookNest.Interfaces;
using BookNest.IServices;
using BookNest.Repositories;
using BookNest.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

namespace BookNest
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<IHome, HomeService>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<ICartService,CartService>();
            builder.Services.AddScoped< IBookService,BookService>();
            builder.Services.AddScoped<IBookRepository, BookRepository>();
            builder.Services.AddScoped<ICartRepository, CartRepository>();
            builder.Services.AddScoped<IOrderRepository, OrderRepository>();
            builder.Services.AddScoped<IOrderService, OrderService>();
            builder.Services.AddScoped<IClubHostService, ClubHostService>();
            builder.Services.AddScoped<IClubHostRepository, ClubHostRepository>();
            builder.Services.AddScoped<IBookWaitlistService, BookWaitlistService>();
            builder.Services.AddScoped<IPublicationService, PublicationService>();
            builder.Services.AddScoped<ISalesService, SalesService>();
            builder.Services.AddScoped<AdminDeleteService>();
            builder.Services.AddOptions<WaitlistOptions>()
                .Bind(builder.Configuration.GetSection("Waitlist"))
                .Validate(options => options.OfferDurationHours > 0, "Waitlist offer duration must be greater than zero.")
                .Validate(options => options.ExpiryCheckIntervalSeconds > 0, "Waitlist expiry interval must be greater than zero.")
                .ValidateOnStart();
            builder.Services.AddHostedService<WaitlistExpiryWorker>();
            builder.Services.AddScoped<CartService>();

            builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddSession();
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Home/Login";
                    options.AccessDeniedPath = "/Home/Dashboard";

                    options.ExpireTimeSpan = TimeSpan.FromMinutes(30); // ⏱ 30 minutes
                    options.SlidingExpiration = true;                  // 🔁 extend on activity
                });
            var app = builder.Build();
            FirstAdminSetup.Run(app.Services, app.Configuration);
            app.UseSession();
            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Login}/{id?}");

            app.Run();
        }
    }
}
