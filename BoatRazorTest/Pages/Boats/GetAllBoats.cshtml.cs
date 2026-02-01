using BoatRazorTest.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BoatRazorTest.Pages.Boats
{
    public class GetAllBoatsModel : PageModel
    {
        public List<Boat>? _boats;
        public void OnGet()
        {
            _boats = BoatRepo._boats;
        }
    }
}
