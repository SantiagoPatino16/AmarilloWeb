using Amarillo.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

//creación del constructor de la aplicación web
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//creación del contexto de la base de datos y configuración de la cadena de conexión
builder.Services.AddDbContext<AmarilloDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AmarilloConnection")));

//habilita el uso de controladores y vistas en la aplicación
builder.Services.AddControllersWithViews();
//creación de la aplicación web
var app = builder.Build();

//aplica las migraciones pendientes al iniciar la aplicación
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AmarilloDbContext>();
    //aplica las migraciones pendientes a la base de datos
    dbContext.Database.Migrate();
}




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

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Productos}/{action=Index}/{id?}");

app.Run();
