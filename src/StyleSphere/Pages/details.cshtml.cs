using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StyleSphere.Data;
using StyleSphere.Models;
using StyleSphere.Services;

namespace StyleSphere.Pages;

public class detailsModel(AppDbContext db) : PageModel
{
    public Product Product { get; private set; } = new();
    public IReadOnlyList<Review> Reviews { get; private set; } = [];
    public double? AverageRating { get; private set; }
    public bool CanReview { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var product = await db.Products.AsNoTracking().Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.ProductID == id);
        if (product is null) return NotFound();

        Product = product;
        Reviews = await db.Reviews.AsNoTracking().Include(r => r.User)
            .Where(r => r.ProductID == id)
            .OrderByDescending(r => r.ReviewDate).ThenByDescending(r => r.ReviewID)
            .ToListAsync();
        AverageRating = Reviews.Count == 0 ? null : Reviews.Average(r => r.Rating);
        CanReview = HttpContext.SignedInUserId() is { } userId && await db.HasReceivedAsync(userId, id);
        return Page();
    }
}
