using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StyleSphere.Data;
using StyleSphere.Models;
using StyleSphere.Services;

namespace StyleSphere.Pages;

public class AddReviewModel(AppDbContext db) : PageModel
{
    public Product Product { get; private set; } = new();
    public int Rating { get; private set; } = 5;
    public string? Comment { get; private set; }

    public async Task<IActionResult> OnGetAsync(int productId)
    {
        var problem = await LoadAsync(productId);
        if (problem is not null) return problem;

        var existing = await ExistingAsync(productId);
        Rating = existing?.Rating ?? Rating;
        Comment = existing?.Comment;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int productId, int rating, string? comment)
    {
        var problem = await LoadAsync(productId);
        if (problem is not null) return problem;

        var review = await ExistingAsync(productId)
            ?? db.Reviews.Add(new Review { UserID = HttpContext.CurrentUserId(), ProductID = productId }).Entity;
        (review.Rating, review.Comment, review.ReviewDate) = (rating, comment?.Trim(), DateTime.Today);
        if (Checks.FirstError(review) is { } error)
        {
            (Rating, Comment) = (rating, comment);
            ViewData["ErrorMessage"] = error;
            return Page();
        }

        await db.SaveChangesAsync();
        TempData["SuccessMessage"] = "Your review was saved.";
        return RedirectToPage("/details", new { id = productId });
    }

    // Finds the product and makes sure this customer received it.
    private async Task<IActionResult?> LoadAsync(int productId)
    {
        var product = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.ProductID == productId);
        if (product is null) return NotFound();
        Product = product;
        if (await db.HasReceivedAsync(HttpContext.CurrentUserId(), productId)) return null;

        TempData["ErrorMessage"] = "You can review a product after you receive it.";
        return RedirectToPage("/details", new { id = productId });
    }

    private Task<Review?> ExistingAsync(int productId)
    {
        var userId = HttpContext.CurrentUserId();
        return db.Reviews.FirstOrDefaultAsync(r => r.UserID == userId && r.ProductID == productId);
    }
}
