using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.AudioToText;
using quranapp.API.Data;
using quranapp.API.Repositories;
using quranapp.API.Services;
using Scalar.AspNetCore;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

builder.Services.AddSingleton<IRhubarbService, RhubarbService>();

// ── Semantic Kernel — Azure Cognitive Services Speech audio-to-text ────────
builder.Services.AddSingleton<IAudioToTextService, AzureCognitiveSpeechAudioToTextService>();
builder.Services.AddSingleton(sp =>
    Kernel.CreateBuilder()
          .Build());

builder.Services.AddSingleton<ITranscriptionService, AzureSpeechTranscriptionService>();
builder.Services.AddSingleton<IStreamingTranscriptionService, AzureStreamingTranscriptionService>();
builder.Services.AddSingleton<IAzureTtsService, AzureTtsService>();
builder.Services.AddSingleton<IAzurePronunciationAssessmentService, AzurePronunciationAssessmentService>();
builder.Services.AddSingleton<IWordMatchingService, WordMatchingService>();

// ── Redis ─────────────────────────────────────────────────────────────────
var redisConn = builder.Configuration["Redis:ConnectionString"] ?? "localhost:6379";
builder.Services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(redisConn));
builder.Services.AddSingleton<IReadingSessionService, ReadingSessionService>();
builder.Services.AddSingleton<ISurahCacheService, SurahCacheService>();

builder.Services.AddDbContext<QuranAppDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("Postgres")
        ?? "Host=localhost;Port=5432;Database=quranapp;Username=postgres;Password=postgres";

    options.UseNpgsql(connectionString);
});

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT key is not configured.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            RoleClaimType = "role"
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("ImamOrAdmin", policy => policy.RequireRole("Imam", "Admin"));
});

builder.Services.AddScoped<IUserProgressRepository, UserProgressRepository>();
builder.Services.AddScoped<IUserProgressService, UserProgressService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ILearningContentRepository, LearningContentRepository>();
builder.Services.AddScoped<IProgressTrackRepository, ProgressTrackRepository>();
builder.Services.AddScoped<ILearningProgressService, LearningProgressService>();
builder.Services.AddScoped<ILessonCompletionRepository, LessonCompletionRepository>();
builder.Services.AddScoped<ISurahRepository, SurahRepository>();
builder.Services.AddScoped<IQuranService, QuranService>();
builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<IImamHiringRepository, ImamHiringRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference("/scalar", options =>
    {
        options.Title = "Quran Learning API";
        options.Theme = ScalarTheme.Mars;
        options.DefaultHttpClient = new(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
}

if (!app.Environment.IsDevelopment()) app.UseHttpsRedirection();
app.UseWebSockets(); // must be before MapControllers so the WS upgrade is intercepted
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
