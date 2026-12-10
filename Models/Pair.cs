namespace EnglishSandbox.Models
{
    public class Pair
    {
        public int Id { get; set; }
        public int ExerciseId { get; set; }
        public string Term { get; set; } = string.Empty;
        public string Definition { get; set; } = string.Empty;
    }
}
