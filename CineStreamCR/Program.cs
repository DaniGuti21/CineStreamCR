using CineStreamCR.BLL.Services;
using CineStreamCR.DAL.Data;
using CineStreamCR.DAL.Repositories;
using CineStreamCR.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.Configure<CatalogoOptions>(
    builder.Configuration.GetSection(CatalogoOptions.Seccion));

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositorios
builder.Services.AddScoped<UsuarioRepository>();
builder.Services.AddScoped<PeliculaRepository>();
builder.Services.AddScoped<DirectorRepository>();
builder.Services.AddScoped<ActorRepository>();
builder.Services.AddScoped<GeneroRepository>();
builder.Services.AddScoped<IWatchListRepository, WatchListRepository>();
builder.Services.AddScoped<ICalificacionRepository, CalificacionRepository>();

// Servicios
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<PeliculaService>();
builder.Services.AddScoped<DirectorService>();
builder.Services.AddScoped<ActorService>();
builder.Services.AddScoped<GeneroService>();
builder.Services.AddScoped<IWatchListService, WatchListService>();
builder.Services.AddScoped<ICalificacionService, CalificacionService>();

builder.Services.AddSession();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Login/Index");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");

app.Run();