using BoatRazorTest.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BoatRazorTest.Pages.Boats
{
    public class CreateBoatModel : PageModel
    {

        [BindProperty]      
        public Boat Boat { get; set; } = new Boat();

        public void OnGet()
        {
        }

        public void OnPost()
        {
            BoatRepo.AddBoat(Boat);
        }
    }
}
