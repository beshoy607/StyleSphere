using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StyleSphere.Data;
using StyleSphere.Models;
using StyleSphere.Services;

namespace StyleSphere.Pages.Admin.Users;

public record UserForm(string? Name, string? Email, string? Phone, string? Password, string? Role);

// What adding and editing a user have in common.
public abstract class UserFormModel(AppDbContext db, PasswordService passwords) : PageModel
{
    public User Account { get; protected set; } = new();

    protected async Task<IActionResult> SaveAsync(UserForm form)
    {
        var isNew = Account.UserID == 0;
        Account.Name = form.Name?.Trim() ?? "";
        Account.Email = form.Email?.Trim() ?? "";
        Account.Phone = form.Phone?.Trim();
        Account.Role = form.Role ?? "";
        var changesPassword = isNew || !string.IsNullOrEmpty(form.Password);

        var error = Checks.FirstError(Account) ?? (changesPassword ? PasswordService.Check(form.Password) : null);
        if (error is null && Account.UserID == HttpContext.CurrentUserId() && Account.Role != Roles.Admin)
            error = "You cannot take the admin role away from yourself.";
        if (error is null)
        {
            if (changesPassword) Account.Password = passwords.Hash(form.Password!);
            try
            {
                await db.SaveChangesAsync();
                TempData["SuccessMessage"] = $"{Account.Name} was saved.";
                return RedirectToPage("Index");
            }
            catch (DbUpdateException duplicate) when (duplicate.IsDuplicate())
            {
                error = "Email already exists. Please use a different email.";
            }
        }

        ViewData["ErrorMessage"] = error;
        return Page();
    }
}
