using Microsoft.AspNetCore.Mvc;
using StyleSphere.Data;
using StyleSphere.Services;

namespace StyleSphere.Pages.Admin.Users;

public class EditModel(AppDbContext db, PasswordService passwords) : UserFormModel(db, passwords)
{
    private readonly AppDbContext _db = db;

    public async Task<IActionResult> OnGetAsync(int id) => await FindAsync(id) ? Page() : NotFound();

    public async Task<IActionResult> OnPostAsync(int id, UserForm form) =>
        await FindAsync(id) ? await SaveAsync(form) : NotFound();

    private async Task<bool> FindAsync(int id)
    {
        var user = await _db.Users.FindAsync(id);
        Account = user ?? Account;
        return user is not null;
    }
}
