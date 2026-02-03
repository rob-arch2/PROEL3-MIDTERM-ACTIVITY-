using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PROEL3_MIDTERM_ACTIVITY_.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string ErrorMessage { get; set; }
        public string SuccessMessage { get; set; }

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
            // Page loads
        }

        public IActionResult OnPost()
        {
            // Simple hardcoded credentials (for demonstration only)
            string validEmail = "admin@example.com";
            string validPassword = "password123";

            // Check if fields are empty
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                ErrorMessage = "Please enter both email and password.";
                return Page();
            }

            // Validate credentials
            if (Email == validEmail && Password == validPassword)
            {
                // Login successful
                SuccessMessage = "Login successful! Welcome back.";

                // Optional: Store user session or redirect
                // HttpContext.Session.SetString("UserEmail", Email);
                // return RedirectToPage("/Privacy"); // Redirect to another page

                return Page();
            }
            else
            {
                // Login failed
                ErrorMessage = "Invalid email or password. Please try again.";
                return Page();
            }
        }
    }
}