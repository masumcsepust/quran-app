using Microsoft.EntityFrameworkCore;
using quranapp.API.Entities;

namespace quranapp.API.Data;

public sealed class QuranAppDbContext : DbContext
{
    public QuranAppDbContext(DbContextOptions<QuranAppDbContext> options)
        : base(options)
    {
    }

    public DbSet<UserProgress> UserProgressItems => Set<UserProgress>();

    public DbSet<User> Users => Set<User>();

    public DbSet<LearningContent> LearningContents => Set<LearningContent>();

    public DbSet<ProgressTrack> ProgressTracks => Set<ProgressTrack>();

    public DbSet<LessonCompletion> LessonCompletions => Set<LessonCompletion>();

    public DbSet<Surah> Surahs => Set<Surah>();

    public DbSet<Ayah> Ayahs => Set<Ayah>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(QuranAppDbContext).Assembly);
    }
}
