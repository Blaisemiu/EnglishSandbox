

namespace EnglishSandbox.Models
{
    public class Exercise
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public int CompetencyId { get; set; }
        public ExerciseType Type { get; set; }
        public string? CorrectAnswer { get; private set; }
        public int? AuthorId { get; set; }
        public bool IsPublished { get; set; }

        public List<Pair> Pairs { get; set; } = new List<Pair>();



        public Exercise(int id, string text, int competencyId, ExerciseType type)
        {
            Id = id;
            Text = text;
            CompetencyId = competencyId;
            Type = type;
        }

        public void SetCorrectAnswer(string ans)
        {
            if (string.IsNullOrWhiteSpace(ans)){
                throw new ArgumentException("Правивльный ответ не должен быть пустым");
            }
            CorrectAnswer = ans.Trim();

        }



        public bool CheckGapFillAnswer(string answer) {

            if (Type != ExerciseType.GapFill || string.IsNullOrWhiteSpace(answer))
            {
                return false;
            }
            answer = answer.Trim();

            return string.Equals(CorrectAnswer, answer, StringComparison.OrdinalIgnoreCase);
        }

        public void AddMatchingPair(string term, string definition)
        {
            AddMatchingPair(Pairs, term, definition);
        }

        public void ReplaceMatchingPairs(IEnumerable<(string Term, string Definition)> pairs)
        {
            var replacement = new List<Pair>();
            foreach (var (term, definition) in pairs)
            {
                AddMatchingPair(replacement, term, definition);
            }

            Pairs = replacement;
        }

        private static void AddMatchingPair(List<Pair> pairs, string term, string definition)
        {
            if (string.IsNullOrWhiteSpace(term) || string.IsNullOrWhiteSpace(definition))
            {
                throw new ArgumentException("Термин и определение не должны быть пустыми");
            }

            term = term.Trim();
            definition = definition.Trim();

            if (pairs.Any(pair => MatchesPair(pair, term, definition)))
            {
                throw new ArgumentException("Такая пара уже есть в упражнении.");
            }
            Pair newPair = new Pair
            {
                Term = term,
                Definition = definition
            };

            pairs.Add(newPair);

        }

        public bool CheckMatchingPair(string term, string definition)
        {

            if (Type != ExerciseType.Matching || string.IsNullOrWhiteSpace(term) || string.IsNullOrWhiteSpace(definition))
            {
                return false;
            }
            term = term.Trim();
            definition = definition.Trim();

            return Pairs.Any(pair => MatchesPair(pair, term, definition));
        }

        private static bool MatchesPair(Pair pair, string term, string definition)
        {
            return string.Equals(pair.Term, term, StringComparison.OrdinalIgnoreCase)
                && string.Equals(pair.Definition, definition, StringComparison.OrdinalIgnoreCase);
            
        }

        public int ScoreMatchingExercise(Dictionary<string, string> submittedPairs)
        {
            var matchedTerms = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var pair in submittedPairs)
            {
                if (CheckMatchingPair(pair.Key, pair.Value)){
                    matchedTerms.Add(pair.Key.Trim());
                }
                
            }
            return matchedTerms.Count;
        }





        public string[] GetMatchingTerms()
        {
            return Pairs.Select(pair => pair.Term).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        }

        public string[] GetMatchingDefinitions()
        {
            var definitions =  Pairs.Select(pair => pair.Definition).Distinct(StringComparer.OrdinalIgnoreCase).ToArray(); 
            Random.Shared.Shuffle(definitions);
            return definitions;
        }


    }
}

