namespace EnglishSandbox.Dtos
{
    public class CreateGapFillRequest
    {
        public string Text { get; set; } = string.Empty;
        public int CompetencyId { get; set; }
        public string CorrectAnswer { get; set; } = string.Empty;
    }
}
