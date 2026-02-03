using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PROEL3_MIDTERM_ACTIVITY_.Data;
using PROEL3_MIDTERM_ACTIVITY_.Services;

namespace PROEL3_MIDTERM_ACTIVITY_.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly IAuthService _authService;

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }

        public IndexModel(ILogger<IndexModel> logger, IAuthService authService)
        {
            _logger = logger;
            _authService = authService;
        }

        public void OnGet()
        {
            // Check if user is already logged in
            var userEmail = HttpContext.Session.GetString("UserEmail");
            if (!string.IsNullOrEmpty(userEmail))
            {
                Response.Redirect("/LandingPage");
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Check if fields are empty
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                ErrorMessage = "Please enter both email and password.";
                return Page();
            }

            // Validate credentials using database
            var user = await _authService.AuthenticateAsync(Email, Password);

            if (user != null)
            {
                // Login successful - store user info in session
                HttpContext.Session.SetString("UserEmail", user.Email);
                HttpContext.Session.SetString("UserName", $"{user.FirstName} {user.LastName}".Trim());
                HttpContext.Session.SetInt32("UserId", user.Id);

                _logger.LogInformation("User {Email} logged in successfully", user.Email);

                // Redirect to landing page
                return RedirectToPage("/LandingPage");
            }
            else
            {
                // Login failed
                ErrorMessage = "Invalid email or password. Please try again.";
                _logger.LogWarning("Failed login attempt for email: {Email}", Email);
                return Page();
            }
        }
    }
}