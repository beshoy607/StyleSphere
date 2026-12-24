using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace StyleSphere.Pages;

[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
[IgnoreAntiforgeryToken]
public class ErrorModel : PageModel
{
    [BindProperty(SupportsGet = true)] public int Code { get; set; }

    public string Heading => Code switch
    {
        StatusCodes.Status403Forbidden => "This page is for admins",
        StatusCodes.Status404NotFound => "Page not found",
        StatusCodes.Status429TooManyRequests => "Too many attempts",
        StatusCodes.Status400BadRequest => "The form has expired",
        _ => "Something went wrong",
    };

    public string Advice => Code switch
    {
        StatusCodes.Status403Forbidden => "Log in with an admin account to open it.",
        StatusCodes.Status404NotFound => "The address may be wrong, or the product is no longer sold.",
        StatusCodes.Status429TooManyRequests => "Wait a minute and try again.",
        StatusCodes.Status400BadRequest => "Go back, reload the page and send it again.",
        _ => "The problem is on our side. Try again in a moment.",
    };
}
