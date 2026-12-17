namespace EnglishSandbox.Dtos
{
    public class CreateGapFillRequest
    {
        public string Text { get; set; } 
        public int CompetencyId { get; set; }
        public string CorrectAnswer { get; set; } 
    }
}
