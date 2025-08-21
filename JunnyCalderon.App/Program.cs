using Blazored.LocalStorage;
using CurrieTechnologies.Razor.SweetAlert2;
using JunnyCalderon.App.Components;
using JunnyCalderon.App.Contracts.Repositories;
using JunnyCalderon.App.Contracts.Services;
using JunnyCalderon.App.Data;
using JunnyCalderon.App.Repositories;
using JunnyCalderon.App.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContextFactory<JunnyCalderonDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<ICitaRepository, CitaRepository>();
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<ICompraProveedorRepository, CompraProveedorRepository>();
builder.Services.AddScoped<IEmpleadoRepository, EmpleadoRepository>();
builder.Services.AddScoped<IMarcaRepository, MarcaRepository>();
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
builder.Services.AddScoped<IProveedorRepository, ProveedorRepository>();
builder.Services.AddScoped<IServicioRepository, ServicioRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IVentaRepository, VentaRepository>();
builder.Services.AddScoped<ICorteCajaRepository, CorteCajaRepository>();


//servicios 

builder.Services.AddScoped<IEmpleadoDataService, EmpleadoDataService>();
builder.Services.AddScoped<ICategoriaDataService, CategoriaDataService>();
builder.Services.AddScoped<ICitaDataService, CitaDataService>();
builder.Services.AddScoped<IClienteDataService, ClienteDataService>();
builder.Services.AddScoped<ICompraProveedorDataService, CompraProveedorDataService>();
builder.Services.AddScoped<IMarcaDataService, MarcaDataService>();
builder.Services.AddScoped<IProductoDataService, ProductoDataService>();
builder.Services.AddScoped<IProveedorDataService, ProveedorDataService>();
builder.Services.AddScoped<IServicioDataService, ServicioDataService>();
builder.Services.AddScoped<IUsuarioDataService, UsuarioDataService>();
builder.Services.AddScoped<IVentaDataService, VentaDataService>();
builder.Services.AddScoped<ICorteCajaDataService, CorteCajaDataService>();



builder.Services.AddScoped<IPdfService, PdfService>();
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();


builder.Services.AddSweetAlert2();
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddBlazoredLocalStorage();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
