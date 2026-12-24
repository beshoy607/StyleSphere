using Microsoft.AspNetCore.Mvc;
using StyleSphere.Data;
using StyleSphere.Services;

namespace StyleSphere.Pages.Admin.Users;

public class CreateModel(AppDbContext db, PasswordService passwords) : UserFormModel(db, passwords)
{
    private readonly AppDbContext _db = db;

    public void OnGet()
    {
    }

    public Task<IActionResult> OnPostAsync(UserForm form)
    {
        _db.Users.Add(Account);
        return SaveAsync(form);
    }
}
