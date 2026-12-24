using System.ComponentModel.DataAnnotations;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace StyleSphere.Services;

public static class Checks
{
    private const int DuplicateKey = 2627;
    private const int DuplicateIndex = 2601;
    private const int ForeignKey = 547;

    // The first rule on the model that the object breaks, or null.
    public static string? FirstError(object model)
    {
        var errors = new List<ValidationResult>();
        return Validator.TryValidateObject(model, new ValidationContext(model), errors, validateAllProperties: true)
            ? null
            : errors[0].ErrorMessage;
    }

    public static bool IsDuplicate(this DbUpdateException error) =>
        error.InnerException is SqlException { Number: DuplicateKey or DuplicateIndex };

    // SQL Server refuses to delete a row that other rows still point to.
    public static bool IsStillInUse(this SqlException error) => error.Number == ForeignKey;
}
