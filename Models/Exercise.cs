using System.Text.Json;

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

        private Dictionary<string, string> correctPair { get; set; } = new(StringComparer.OrdinalIgnoreCase);
        private Dictionary<int, string> scenarioOptions { get; set; } = new();
        internal int? CorrectScenarioOptionId { get; private set; }
        internal string MatchingPairsJson
        {
            get => JsonSerializer.Serialize(correctPair);
            private set
            {
                var pairs = JsonSerializer.Deserialize<Dictionary<string, string>>(value)
                    ?? new Dictionary<string, string>();

                correctPair = new Dictionary<string, string>(pairs, StringComparer.OrdinalIgnoreCase);
            }
        }
        internal string ScenarioOptionsJson
        {
            get => JsonSerializer.Serialize(scenarioOptions);
            private set
            {
                var options = JsonSerializer.Deserialize<Dictionary<int, string>>(value)
                    ?? new Dictionary<int, string>();
                scenarioOptions = options;
            }
        }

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
            if (string.IsNullOrWhiteSpace(term) || string.IsNullOrWhiteSpace(definition))
            {
                throw new ArgumentException("Термин и определение не должны быть пустыми");
            }

            term = term.Trim();
            definition = definition.Trim();

            if (!correctPair.TryAdd(term, definition))
            {
                throw new ArgumentException("Этот термин уже есть в упражнении.");
            }
        }

        public bool CheckMatchingPair(string term, string definition)
        {

            if (Type != ExerciseType.Matching || string.IsNullOrWhiteSpace(term) || string.IsNullOrWhiteSpace(definition))
            {
                return false;
            }
            term = term.Trim();
            if (!correctPair.TryGetValue(term, out var expectedDefinition)){
                return false;
            }
            definition = definition.Trim();
            
            return string.Equals(expectedDefinition, definition, StringComparison.OrdinalIgnoreCase);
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

        public void AddScenarioOption(int optionId, string reply)
        {
            if (Type != ExerciseType.Scenario)
            {
                throw new InvalidOperationException("Этот метод предназначен для сценария.");
            }
            if (string.IsNullOrWhiteSpace(reply))
            {
                throw new ArgumentException("Ответ не должен быть пустым.");
            }
            reply = reply.Trim();
            if (!scenarioOptions.TryAdd(optionId, reply))
            {
                throw new ArgumentException("Такой номер уже существует."); 
            }
        }

        public void SetCorrectScenarioOption(int optionId)
        {
            if (Type != ExerciseType.Scenario)
            {
                throw new InvalidOperationException("Этот метод предназначен для сценария.");
            }
            if (!scenarioOptions.ContainsKey(optionId)){
                throw new ArgumentException("Реплики с таким номером нет.");
            }
            CorrectScenarioOptionId = optionId;
        }

        public bool CheckScenarioAnswer(int selectedOptionId)
        {
            if (Type != ExerciseType.Scenario)
            {
                return false;
            }
            if (selectedOptionId == CorrectScenarioOptionId)
            {
                return true;
            }
            return false;
        } 

        public string[] GetMatchingTerms()
        {
            return correctPair.Keys.ToArray();
        }

        public string[] GetMatchingDefinitions()
        {
            var definitions = correctPair.Values.ToArray();
            Random.Shared.Shuffle(definitions);
            return definitions;
        }

        public KeyValuePair<int, string>[] GetScenarioOptions()
        {
            return scenarioOptions.ToArray();
        }
    }

    public enum ExerciseType
    {
        GapFill,
        Matching,
        Scenario,
    }
}

