using StreamWorks.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IServicio_API, Servicio_API>();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options => {
    options.IdleTimeout = TimeSpan.FromMinutes(10); // Tiempo de expiración   
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Access}/{action=Login}/{id?}");

app.MapControllerRoute(
    name: "pelicula",
    pattern: "Home/Pelicula/{id?}",
    defaults: new { controller = "Home", action = "Pelicula" });

app.MapControllerRoute(
    name: "serie",
    pattern: "Home/Serie/{id?}",
    defaults: new { controller = "Home", action = "Serie" });

app.MapControllerRoute(
    name: "infoUsuario",
    pattern: "Home/InfoUsuario",
    defaults: new { controller = "Home", action = "InfoUsuario" });


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=InfoUsuario}"
);





app.Run();
