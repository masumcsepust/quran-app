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

    public DbSet<ArabicLetter> ArabicLetters => Set<ArabicLetter>();

    public DbSet<ImamHiringPost> ImamHiringPosts => Set<ImamHiringPost>();
    public DbSet<ImamApplication> ImamApplications => Set<ImamApplication>();
    public DbSet<ImamPostComment> ImamPostComments => Set<ImamPostComment>();
    public DbSet<ImamPostReaction> ImamPostReactions => Set<ImamPostReaction>();
    public DbSet<ImamPostReview> ImamPostReviews => Set<ImamPostReview>();
    public DbSet<Word> Words => Set<Word>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(QuranAppDbContext).Assembly);
    }
}
