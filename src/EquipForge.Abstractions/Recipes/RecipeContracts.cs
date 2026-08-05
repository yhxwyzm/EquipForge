namespace EquipForge.Abstractions.Recipes;

/// <summary>Describes one immutable revision of a named recipe.</summary>
/// <param name="Name">The stable recipe name.</param>
/// <param name="Revision">The monotonically increasing revision number.</param>
/// <param name="CreatedAt">The time at which the revision was created.</param>
/// <param name="CreatedBy">The identity that created the revision.</param>
/// <param name="Description">An optional description of the revision.</param>
public sealed record RecipeMetadata(
    string Name,
    int Revision,
    DateTimeOffset CreatedAt,
    string CreatedBy,
    string? Description = null);

/// <summary>Represents a versioned recipe envelope whose payload belongs to an equipment application.</summary>
/// <typeparam name="TRecipe">The equipment-specific recipe payload type.</typeparam>
/// <param name="Metadata">The immutable revision metadata.</param>
/// <param name="Payload">The equipment-specific recipe payload.</param>
public sealed record Recipe<TRecipe>(RecipeMetadata Metadata, TRecipe Payload)
    where TRecipe : class;

/// <summary>Defines recipe storage independently of files, databases, and remote services.</summary>
/// <typeparam name="TRecipe">The equipment-specific recipe payload type.</typeparam>
public interface IRecipeRepository<TRecipe>
    where TRecipe : class
{
    /// <summary>Lists metadata for the latest revision of every stored recipe.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The latest recipe metadata ordered by name.</returns>
    Task<IReadOnlyList<RecipeMetadata>> ListAsync(CancellationToken cancellationToken = default);

    /// <summary>Gets the latest revision of a named recipe.</summary>
    /// <param name="name">The recipe name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The latest revision, or <see langword="null"/> when the recipe does not exist.</returns>
    Task<Recipe<TRecipe>?> GetLatestAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>Validates and stores a new revision of a named recipe.</summary>
    /// <param name="name">The recipe name.</param>
    /// <param name="payload">The equipment-specific recipe payload.</param>
    /// <param name="createdBy">The identity creating the revision.</param>
    /// <param name="description">An optional revision description.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The newly stored recipe revision.</returns>
    Task<Recipe<TRecipe>> SaveAsync(
        string name,
        TRecipe payload,
        string createdBy,
        string? description = null,
        CancellationToken cancellationToken = default);
}

/// <summary>Describes one invalid recipe member.</summary>
/// <param name="Member">The member name or logical path.</param>
/// <param name="Message">The validation message.</param>
public sealed record RecipeValidationError(string Member, string Message);

/// <summary>Represents the result of equipment-specific recipe validation.</summary>
/// <param name="Errors">The validation errors. An empty collection indicates success.</param>
public sealed record RecipeValidationResult(IReadOnlyList<RecipeValidationError> Errors)
{
    /// <summary>Gets a value indicating whether the recipe passed validation.</summary>
    public bool IsValid => Errors.Count == 0;

    /// <summary>Gets a shared successful validation result.</summary>
    public static RecipeValidationResult Success { get; } = new([]);
}

/// <summary>Defines equipment-specific validation for a recipe payload.</summary>
/// <typeparam name="TRecipe">The equipment-specific recipe payload type.</typeparam>
public interface IRecipeValidator<in TRecipe>
    where TRecipe : class
{
    /// <summary>Validates a recipe payload.</summary>
    /// <param name="recipe">The recipe payload to validate.</param>
    /// <returns>The validation result.</returns>
    RecipeValidationResult Validate(TRecipe recipe);
}
