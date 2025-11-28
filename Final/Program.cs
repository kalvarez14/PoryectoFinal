using Final.Components;
using Final.Data;
using Final.Repositories;
using Final.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Configure DB connection (SQL Server)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
    "Server=(localdb)\\mssqllocaldb;Database=FinalDb;Trusted_Connection=True;MultipleActiveResultSets=true";

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Register repository implementations
builder.Services.AddScoped<IEstudianteRepository, EstudianteRepository>();
builder.Services.AddScoped<IRepository<Final.Models.Estudiante>>(sp => sp.GetRequiredService<IEstudianteRepository>());
builder.Services.AddScoped<IRepository<Final.Models.Materia>, MateriaRepository>();
builder.Services.AddScoped<IRepository<Final.Models.Inscripcion>, InscripcionRepository>();
// register new interface for Inscripcion
builder.Services.AddScoped<IInscripcionRepository, InscripcionRepository>();

// role service for simple role-based UI behavior
builder.Services.AddSingleton<IRoleService, RoleService>();

var app = builder.Build();

// Apply pending migrations or recreate DB in development to ensure database schema matches the model
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    if (app.Environment.IsDevelopment())
    {
        // WARNING: this deletes the database and recreates it from the current model. Only for development.
        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();
    }
    else
    {
        db.Database.Migrate();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
