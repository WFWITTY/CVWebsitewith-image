namespace CVWebsite
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // 1. Enable Static Files (ESSENTIAL for CSS/Images)
            app.UseStaticFiles();

            app.UseRouting();
            app.UseAuthorization();

            // 2. Simplified Routing for .NET 10
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=CV}/{action=Index}/{id?}");

            app.Run();
        }
    }
}