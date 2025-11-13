using Microsoft.EntityFrameworkCore;
using TrainingUTS.Backend.Data;
using TrainingUTS.Shared.Services;
using TrainingUTS.Web.Components;
using TrainingUTS.Web.Services;
using TrainingUTS.Shared;
using TrainingUTS.Web.Client;

var builder = WebApplication.CreateBuilder(args);

// --- 1. SERVICE CONTROLLERS, DATABASE, DAN RAZOR COMPONENTS ---
builder.Services.AddControllers(); // WAJIB: Untuk API Controllers
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

// Tambahkan DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Data Source=TrainingUTS.db"));

builder.Services.AddScoped<ITrainerService, TrainerService>();
builder.Services.AddScoped<ICourseService, CourseService>();

builder.Services.AddSingleton<IFormFactor, FormFactor>();


var app = builder.Build();

app.UseRouting(); 
app.MapControllers(); 

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(
        typeof(TrainingUTS.Shared._Imports).Assembly,
        typeof(TrainingUTS.Web.Client._Imports).Assembly
    );

app.Run();
