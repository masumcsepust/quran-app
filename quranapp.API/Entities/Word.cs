namespace quranapp.API.Entities;
    public sealed class Word
    {
        public int Id { get; set; }
        public int VerseId { get; set; }
        public int WordOrdered { get; set; }
        public string TextAr { get; set; }  = string.Empty;
        public string TextBn { get; set; }  = string.Empty;
        public string TextEn { get; set; }  = string.Empty;
    }
