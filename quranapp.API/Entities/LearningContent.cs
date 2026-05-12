namespace quranapp.API.Entities;

public sealed class LearningContent
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;
    public string TitleBn { get; set; } = string.Empty;
    public string TitleAr { get; set; } = string.Empty;

    public string ArabicText { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
    public string DescriptionBn { get; set; } = string.Empty;
    public string DescriptionAr { get; set; } = string.Empty;

    public int RewardXp { get; set; }

    public bool IsPremium { get; set; }
}
