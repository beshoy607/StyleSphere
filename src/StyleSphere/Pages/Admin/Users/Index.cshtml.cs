using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StyleSphere.Data;
using StyleSphere.Models;

namespace StyleSphere.Pages.Admin.Users;

public class IndexModel(AppDbContext db) : PageModel
{
    public IReadOnlyList<User> Users { get; private set; } = [];

    public async Task OnGetAsync() => Users = await db.Users.AsNoTracking().OrderBy(u => u.Name).ToListAsync();
}
