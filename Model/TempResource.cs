namespace BlazorApp.Model
{
    public class TempResource
    {
        public int Id { get; set; }
        public int Resourcesid { get; set; }
        public int Measureid { get; set; }
        public int Countresources { get; set; }
        public Resource? Resources { get; set; }
        public Measure? Measure { get; set; }
    }
}
