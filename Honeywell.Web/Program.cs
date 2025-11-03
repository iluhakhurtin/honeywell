using Honeywell.Common;
using Honeywell.Services;
using Honeywell.Web.Middlewares;
using Microsoft.AspNetCore.Http.Features;

internal class Program
{
    private const string UPLOAD_FILES_PATH_KEY = "UploadFilesPath";

    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllersWithViews();

        builder.Services.Configure<FormOptions>(options =>
        {
            options.MultipartBodyLengthLimit = Constants.MAX_ALLOWED_FILE_SIZE;
        });

        InitDependencies(builder);

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        //app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseVideoFileUploadMiddleware();

        //app.UseAuthorization();

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");

        app.Run();
    }

    private static void InitDependencies(WebApplicationBuilder builder)
    {
        string? uploadFilesPath = builder.Configuration[UPLOAD_FILES_PATH_KEY];
        if (String.IsNullOrEmpty(uploadFilesPath))
        {
            throw new ArgumentNullException("Files upload path is not configured (null or empty) in appsettings.json.");
        }

        string fullUploadFilesPath = Path.Combine(builder.Environment.ContentRootPath, uploadFilesPath);
        var services = new Honeywell.Services.Services(fullUploadFilesPath);
        builder.Services.AddSingleton<IServices>(services);
    }
}