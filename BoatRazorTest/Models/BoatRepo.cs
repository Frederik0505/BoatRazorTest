namespace BoatRazorTest.Models
{
    public class BoatRepo
    {
        public static List<Boat> _boats = new List<Boat>()
        {
            new Boat(1, "Sailboat", "Sea Breeze", 2010),
            new Boat(2, "Motorboat", "Wave Rider", 2015),
            new Boat(3, "Yacht", "Ocean Dream", 2020),
            new Boat(4, "Kayak", "River Explorer", 2018)
        };

        public static void AddBoat(Boat boat)
        {
            _boats.Add(boat);
        }
    }
}
