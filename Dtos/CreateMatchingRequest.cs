namespace EnglishSandbox.Dtos
{
    public class CreateMatchingRequest
    {
        public string Text { get; set; } = string.Empty;
        public int CompetencyId { get; set; }
        public List<MatchingPairRequest> Pairs { get; set; } = new();
    }

    public class MatchingPairRequest
    {
        public string Term { get; set; } = string.Empty;
        public string Definition { get; set; } = string.Empty;
    }
}
