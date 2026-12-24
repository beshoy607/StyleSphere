using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using StyleSphere.Data;
using StyleSphere.Models;

namespace StyleSphere.Services;

public static class SessionUser
{
    private const string UserId = "UserId";
    private const string UserName = "UserName";
    private const string UserRole = "UserRole";

    public static void SignIn(this HttpContext context, User user)
    {
        context.Session.Clear();
        context.Session.SetInt32(UserId, user.UserID);
        context.Session.SetString(UserName, user.Name);
        context.Session.SetString(UserRole, user.Role);
    }

    // Only for pages behind RequireLogin, which makes sure there is one.
    public static int CurrentUserId(this HttpContext context) =>
        context.SignedInUserId() ?? throw new InvalidOperationException("Nobody is logged in.");

    public static int? SignedInUserId(this HttpContext context) => context.Session.GetInt32(UserId);

    // These two only decide what the menu shows. RequireLogin decides what is allowed.
    public static string? DisplayName(this HttpContext context) => context.Session.GetString(UserName);
    public static bool ShowsAdminMenu(this HttpContext context) => context.Session.GetString(UserRole) == Roles.Admin;
}

// Runs before the page. It reads the account from the database on every request,
// so deleting a user or taking away the admin role works immediately.
public class RequireLogin(string? role = null) : IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var http = context.HttpContext;
        var db = http.RequestServices.GetRequiredService<AppDbContext>();
        var userId = http.SignedInUserId();
        var currentRole = await db.Users.Where(u => u.UserID == userId).Select(u => u.Role).FirstOrDefaultAsync();

        if (currentRole is null)
        {
            http.Session.Clear();
            var returnUrl = HttpMethods.IsGet(http.Request.Method)
                ? http.Request.Path + http.Request.QueryString.Value
                : "/Products";
            context.Result = new RedirectToPageResult("/login", new { returnUrl });
        }
        else if (role is not null && currentRole != role)
        {
            context.Result = new StatusCodeResult(StatusCodes.Status403Forbidden);
        }
    }
}
