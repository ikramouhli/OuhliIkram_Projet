using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OuhliIkram_MVC.Data;
using OuhliIkram_MVC.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Base de données : Entity Framework Core avec SQL Server.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ASP.NET Core Identity : gestion des utilisateurs et des rôles.
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;

    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedAccount = false;

    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Services applicatifs (CRUD).
builder.Services.AddScoped<IFiliereService, FiliereService>();
builder.Services.AddScoped<IClasseService, ClasseService>();
builder.Services.AddScoped<IMatiereService, MatiereService>();
builder.Services.AddScoped<IEtudiantService, EtudiantService>();
builder.Services.AddScoped<IEnseignantService, EnseignantService>();
builder.Services.AddScoped<IAffectationService, AffectationService>();

// Services de l'espace Enseignant (notes et absences).
builder.Services.AddScoped<IEnseignantEspaceService, EnseignantEspaceService>();
builder.Services.AddScoped<INoteService, NoteService>();
builder.Services.AddScoped<IAbsenceService, AbsenceService>();

// Service de l'espace Étudiant (lecture seule).
builder.Services.AddScoped<IEtudiantEspaceService, EtudiantEspaceService>();

// Service du tableau de bord Administrateur.
builder.Services.AddScoped<IDashboardService, DashboardService>();

var app = builder.Build();

// Données initiales : rôles et compte Administrateur (mot de passe via user-secrets).
using (var scope = app.Services.CreateScope())
{
    await DbSeeder.SeedAsync(scope.ServiceProvider, app.Configuration);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
