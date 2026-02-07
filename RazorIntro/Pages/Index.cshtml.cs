using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorIntro.Pages
{
    public class IndexModel : PageModel
    {
        public int DayOfYear { get; set; }
        public char RandomLetter { get; set; }

        public void OnGet()
        {
            DayOfYear = DateTime.Now.DayOfYear;

            Random random = new Random();
            RandomLetter = (char)random.Next('A', 'Z' + 1);
        }
    }
}


