using BasicStudyPet.DAL;
using BasicStudyPet.DAL.Repositories;
using BasicStudyPet.Models;
using BasicStudyPet.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.ReferenceHandler =  // Prevents circular reference exceptions
        System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);   

builder.Services.AddOpenApi();  // 2. Native .NET OpenAPI Support

builder.Services.AddDbContext<StudyPetDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("StudyPetDbContextConnection")));

builder.Services.AddIdentityCore<User>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<StudyPetDbContext>();

builder.Services.AddScoped<QuestService>();
builder.Services.AddScoped<AchievementService>();
builder.Services.AddScoped<StreakService>();
builder.Services.AddScoped<IPetRepository, PetRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IModuleRepository, ModuleRepository>();
builder.Services.AddScoped<ILeaderboardRepository, LeaderboardRepository>();
builder.Services.AddScoped<IModuleTaskRepository, ModuleTaskRepository>();
builder.Services.AddScoped<ITaskAttemptLogRepository, TaskAttemptLogRepository>();
builder.Services.AddScoped<IAchievementRepository, AchievementRepository>();

var app = builder.Build();

// Apply migrations and seed
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await services.GetRequiredService<StudyPetDbContext>().Database.MigrateAsync();
    await DbSeeder.SeedAsync(services.GetRequiredService<StudyPetDbContext>());
    await IdentitySeeder.SeedAsync(
        services.GetRequiredService<UserManager<User>>(),
        services.GetRequiredService<RoleManager<IdentityRole>>());
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // Serve modern OpenAPI document endpoint (/openapi/v1.json)
}

app.MapGet("/health", async (StudyPetDbContext db) =>
    await db.Database.CanConnectAsync() ? Results.Ok("healthy") : Results.StatusCode(503));

app.MapControllers();

app.Run();
