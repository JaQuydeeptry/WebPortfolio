namespace WebPortfolio.Models
{
    public class Skill
    {
        public int Id;
        public string Name;
        public int Proficiency;
        public string Category;

        public Skill(int id, string name, int proficiency, string category)
        {
            Id = id;
            Name = name;
            Proficiency = proficiency;
            Category = category;
        }
    }
}
