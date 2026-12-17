namespace EnglishSandbox.Models
{
    public class Competency
    {
        public int Id { get; set; }
        public string Name { get; private set; } = string.Empty;
        public string Description { get; set; } = string.Empty;


        public void Rename(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName)){
                throw new ArgumentException("Название компетенции не может быть пустым");
            }
            Name = newName.Trim();
        }

        public Competency(string name)
        {
            Rename(name);
        }

    }
}
