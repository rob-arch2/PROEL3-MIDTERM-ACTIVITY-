using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PROEL3_MIDTERM_ACTIVITY_.Pages
{
    public class LandingPageModel : PageModel
    {
        public string? UserEmail { get; set; }
        public string? UserName { get; set; }

        public IActionResult OnGet()
        {
            // Check if user is logged in
            UserEmail = HttpContext.Session.GetString("UserEmail");
            UserName = HttpContext.Session.GetString("UserName");

            if (string.IsNullOrEmpty(UserEmail))
            {
                // Redirect to login if not authenticated
                return RedirectToPage("/Index");
            }

            return Page();
        }

        public IActionResult OnPostLogout()
        {
            // Clear session
            HttpContext.Session.Clear();
            
            // Redirect to login page
            return RedirectToPage("/Index");
        }
    }
}