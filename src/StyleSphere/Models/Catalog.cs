using System.ComponentModel.DataAnnotations;

namespace StyleSphere.Models;

public class Category
{
    public int CategoryID { get; set; }

    [Required(ErrorMessage = "Category name is required.")]
    [StringLength(100, ErrorMessage = "Category name can be 100 characters at most.")]
    public string Name { get; set; } = "";

    [StringLength(500, ErrorMessage = "Description can be 500 characters at most.")]
    public string? Description { get; set; }

    public ICollection<Product> Products { get; set; } = [];
}

public class Product
{
    public int ProductID { get; set; }

    [Required(ErrorMessage = "Product name is required.")]
    [StringLength(100, ErrorMessage = "Product name can be 100 characters at most.")]
    public string Name { get; set; } = "";

    [StringLength(1000, ErrorMessage = "Description can be 1000 characters at most.")]
    public string? Description { get; set; }

    [Range(typeof(decimal), "0.01", "99999999.99", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "Price must be between 0.01 and 99,999,999.99.")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Stock cannot be negative.")]
    public int Stock { get; set; }

    public string? ImageName { get; set; }
    public int CategoryID { get; set; }
    public Category? Category { get; set; }
}

public class Review
{
    public int ReviewID { get; set; }
    public DateTime ReviewDate { get; set; }

    [StringLength(1000, ErrorMessage = "Comment can be 1000 characters at most.")]
    public string? Comment { get; set; }

    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
    public int Rating { get; set; }

    public int UserID { get; set; }
    public User? User { get; set; }
    public int ProductID { get; set; }
    public Product? Product { get; set; }
}
