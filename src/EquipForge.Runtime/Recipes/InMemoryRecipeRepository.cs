using EquipForge.Abstractions.Recipes;

namespace EquipForge.Runtime.Recipes;

/// <summary>Provides an in-memory versioned repository for tests, samples, and early prototyping.</summary>
/// <typeparam name="TRecipe">The equipment-specific recipe payload type.</typeparam>
public sealed class InMemoryRecipeRepository<TRecipe> : IRecipeRepository<TRecipe>
    where TRecipe : class
{
    private readonly object _gate = new();
    private readonly Dictionary<string, List<Recipe<TRecipe>>> _recipes =
        new(StringComparer.OrdinalIgnoreCase);
    private readonly IRecipeValidator<TRecipe>? _validator;
    private readonly TimeProvider _timeProvider;

    /// <summary>Initializes a new instance of the <see cref="InMemoryRecipeRepository{TRecipe}"/> class.</summary>
    /// <param name="validator">The optional equipment-specific recipe validator.</param>
    /// <param name="timeProvider">
    /// The time provider used to timestamp revisions, or <see langword="null"/> to use system time.
    /// </param>
    public InMemoryRecipeRepository(
        IRecipeValidator<TRecipe>? validator = null,
        TimeProvider? timeProvider = null)
    {
        _validator = validator;
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    /// <summary>Lists metadata for the latest revision of every stored recipe.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The latest recipe metadata ordered by name.</returns>
    public Task<IReadOnlyList<RecipeMetadata>> ListAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_gate)
        {
            IReadOnlyList<RecipeMetadata> result = _recipes.Values
                .Select(versions => versions[^1].Metadata)
                .OrderBy(metadata => metadata.Name, StringComparer.OrdinalIgnoreCase)
                .ToArray();
            return Task.FromResult(result);
        }
    }

    /// <summary>Gets the latest revision of a named recipe.</summary>
    /// <param name="name">The recipe name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The latest revision, or <see langword="null"/> when the recipe does not exist.</returns>
    public Task<Recipe<TRecipe>?> GetLatestAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        cancellationToken.ThrowIfCancellationRequested();

        lock (_gate)
        {
            var result = _recipes.TryGetValue(name, out var versions)
                ? versions[^1]
                : null;
            return Task.FromResult(result);
        }
    }

    /// <summary>Validates and stores a new revision of a named recipe.</summary>
    /// <param name="name">The recipe name.</param>
    /// <param name="payload">The equipment-specific recipe payload.</param>
    /// <param name="createdBy">The identity creating the revision.</param>
    /// <param name="description">An optional revision description.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The newly stored recipe revision.</returns>
    /// <exception cref="RecipeValidationException">The payload does not pass equipment-specific validation.</exception>
    public Task<Recipe<TRecipe>> SaveAsync(
        string name,
        TRecipe payload,
        string createdBy,
        string? description = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(payload);
        ArgumentException.ThrowIfNullOrWhiteSpace(createdBy);
        cancellationToken.ThrowIfCancellationRequested();

        var validation = _validator?.Validate(payload) ?? RecipeValidationResult.Success;
        if (!validation.IsValid)
        {
            throw new RecipeValidationException(validation.Errors);
        }

        lock (_gate)
        {
            if (!_recipes.TryGetValue(name, out var versions))
            {
                versions = [];
                _recipes.Add(name, versions);
            }

            var metadata = new RecipeMetadata(
                name,
                versions.Count + 1,
                _timeProvider.GetUtcNow(),
                createdBy,
                description);
            var recipe = new Recipe<TRecipe>(metadata, payload);
            versions.Add(recipe);
            return Task.FromResult(recipe);
        }
    }
}

/// <summary>Represents a recipe payload that failed equipment-specific validation.</summary>
public sealed class RecipeValidationException : InvalidOperationException
{
    /// <summary>Initializes a new instance of the <see cref="RecipeValidationException"/> class.</summary>
    /// <param name="errors">The validation errors that prevented the recipe from being stored.</param>
    public RecipeValidationException(IReadOnlyList<RecipeValidationError> errors)
        : base("Recipe validation failed.")
    {
        ArgumentNullException.ThrowIfNull(errors);
        Errors = errors;
    }

    /// <summary>Gets the validation errors that prevented the recipe from being stored.</summary>
    public IReadOnlyList<RecipeValidationError> Errors { get; }
}
