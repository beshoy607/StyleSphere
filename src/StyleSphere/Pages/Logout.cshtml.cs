using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace StyleSphere.Pages;

public class LogoutModel : PageModel
{
    // Only a POST logs out, so an image or link on another site cannot do it.
    public IActionResult OnGet() => RedirectToPage("/Index");

    public IActionResult OnPost()
    {
        HttpContext.Session.Clear();
        return RedirectToPage("/Index");
    }
}
