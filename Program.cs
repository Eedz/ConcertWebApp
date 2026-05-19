using ConcertWebApp.Data;
using ConcertWebApp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

#if DEBUG
builder.Services.AddSingleton<IConcertService, ConcertLocalService>();
#else 
    builder.Services.AddHttpClient<ConcertWebApp.Services.ConcertApiService>(client =>
    {
        client.BaseAddress = new Uri("https://localhost:7063/"); // CHANGE to your API port
    });
#endif

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

DbInitializer.Initialize();

app.Run();
