using EquipForge.Abstractions.Recipes;
using EquipForge.Runtime.Recipes;

namespace EquipForge.Runtime.Tests;

public sealed class InMemoryRecipeRepositoryTests
{
    [Fact]
    public async Task SaveAsyncCreatesSequentialRevisions()
    {
        var repository = new InMemoryRecipeRepository<DemoRecipe>();

        var first = await repository.SaveAsync("Production", new DemoRecipe(100), "engineer-a");
        var second = await repository.SaveAsync("Production", new DemoRecipe(120), "engineer-b");

        Assert.Equal(1, first.Metadata.Revision);
        Assert.Equal(2, second.Metadata.Revision);
        Assert.Equal(120, (await repository.GetLatestAsync("Production"))!.Payload.ProcessSeconds);
    }

    [Fact]
    public async Task SaveAsyncRejectsInvalidRecipe()
    {
        var repository = new InMemoryRecipeRepository<DemoRecipe>(new DemoRecipeValidator());

        var exception = await Assert.ThrowsAsync<RecipeValidationException>(
            () => repository.SaveAsync("Invalid", new DemoRecipe(0), "engineer-a"));

        Assert.Single(exception.Errors);
    }

    private sealed record DemoRecipe(int ProcessSeconds);

    private sealed class DemoRecipeValidator : IRecipeValidator<DemoRecipe>
    {
        public RecipeValidationResult Validate(DemoRecipe recipe) => recipe.ProcessSeconds > 0
            ? RecipeValidationResult.Success
            : new RecipeValidationResult(
                [new RecipeValidationError(nameof(recipe.ProcessSeconds), "Must be greater than zero.")]);
    }
}
