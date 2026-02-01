namespace BoatRazorTest.Models
{
    public class Boat
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        public int Year { get; set; }

        public Boat()
        {
            
        }

        public Boat(int id, string type, string name, int year)
        {
            Id = id;
            Type = type;
            Name = name;
            Year = year;
        }
    }
}
