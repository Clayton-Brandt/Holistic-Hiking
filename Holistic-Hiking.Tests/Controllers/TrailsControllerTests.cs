using Holistic_Hiking.Controllers;
using Holistic_Hiking.Models.Entities;
using Holistic_Hiking.Services;
using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;

namespace Holistic_Hiking.Tests.Controllers;

// Unit tests for the TrailsController
[TestFixture]
public class TrailsControllerTests
{
    // -----------------------------------------
    // TEST DATA
    // -----------------------------------------

    // Create sample trails for our tests.
    // These are NOT stored in the actual database.
    private static List<Trail> SampleTrails() =>
    [
        new Trail
        {
            TrailId = 1,
            Name = "Laurel Falls",
            Difficulty = "Easy",
            Length = 4.9,
            Rating = 5
        },

        new Trail
        {
            TrailId = 2,
            Name = "Rainbow Falls",
            Difficulty = "Moderate",
            Length = 5.0,
            Rating = 4
        },

        new Trail
        {
            TrailId = 3,
            Name = "Mount LeConte",
            Difficulty = "Hard",
            Length = 10.0,
            Rating = 5
        },

        new Trail
        {
            TrailId = 4,
            Name = "Alum Cave",
            Difficulty = "Moderate",
            Length = 10.1,
            Rating = 3
        }
    ];

    // Create a controller using our fake repository.
    private static TrailsController MakeController(
        List<Trail>? trails = null)
    {
        var repository = new FakeTrailRepository(
            trails ?? SampleTrails());

        return new TrailsController(repository);
    }

    // Helper method for testing trail search/filter.
    private static async Task<List<Trail>> Search(
        TrailsController controller,
        string? name = null,
        string? difficulty = null,
        string? length = null,
        int? rating = null)
    {
        // Call the real TrailsController Index method.
        var result = await controller.Index(
            name, difficulty, length, rating);

        // Verify that the controller returns a View.
        Assert.That(result, Is.InstanceOf<ViewResult>());

        // Retrieve the data sent to the View.
        var model = ((ViewResult)result).Model;

        Assert.That(
            model,
            Is.InstanceOf<IEnumerable<Trail>>());

        return ((IEnumerable<Trail>)model!).ToList();
    }

    // -----------------------------------------
    // TRAIL DETAILS TESTS
    // -----------------------------------------

    // TEST 1
    [Test]
    public async Task Details_ExistingTrail_ReturnsTrailInView()
    {
        // Arrange
        var controller = MakeController();

        // Act
        var result = await controller.Details(2);

        // Assert
        Assert.That(result, Is.InstanceOf<ViewResult>());

        var view = (ViewResult)result;

        Assert.That(view.Model, Is.InstanceOf<Trail>());

        var trail = (Trail)view.Model!;

        Assert.That(trail.TrailId, Is.EqualTo(2));
    }

    // TEST 2
    [Test]
    public async Task Details_UnknownTrail_ReturnsNotFound()
    {
        // Arrange
        var controller = MakeController();

        // Act
        var result = await controller.Details(999);

        // Assert
        Assert.That(result, Is.InstanceOf<NotFoundResult>());
    }

    // -----------------------------------------
    // TRAIL BROWSING TESTS
    // -----------------------------------------

    // TEST 3
    [Test]
    public async Task Index_NoFilters_ReturnsAllTrails()
    {
        // Arrange
        var controller = MakeController();

        // Act
        var trails = await Search(controller);

        // Assert
        Assert.That(trails.Count, Is.EqualTo(4));
    }

    // -----------------------------------------
    // SEARCH TESTS
    // -----------------------------------------

    // TEST 4
    [Test]
    public async Task Index_ExactName_FindsTrail()
    {
        // Arrange
        var controller = MakeController();

        // Act
        var trails = await Search(
            controller, name: "Laurel Falls");

        // Assert
        Assert.That(trails.Count, Is.EqualTo(1));
        Assert.That(trails[0].TrailId, Is.EqualTo(1));
    }

    // TEST 5
    [Test]
    public async Task Index_PartialName_FindsAllMatches()
    {
        // Arrange
        var controller = MakeController();

        // Act
        var trails = await Search(
            controller, name: "Falls");

        // Assert
        Assert.That(
            trails.Select(t => t.TrailId),
            Is.EquivalentTo(new[] { 1, 2 }));
    }

    // TEST 6
    [Test]
    public async Task Index_NameSearch_IgnoresCase()
    {
        // Arrange
        var controller = MakeController();

        // Act
        var trails = await Search(
            controller, name: "lAuReL");

        // Assert
        Assert.That(trails.Count, Is.EqualTo(1));
        Assert.That(trails[0].TrailId, Is.EqualTo(1));
    }

    // TEST 7
    [Test]
    public async Task Index_NoMatchingName_ReturnsEmptyList()
    {
        // Arrange
        var controller = MakeController();

        // Act
        var trails = await Search(
            controller, name: "Unlisted Trail");

        // Assert
        Assert.That(trails, Is.Empty);
    }

    // TEST 8
    [Test]
    public async Task Index_WhitespaceSearch_DoesNotFilter()
    {
        // Arrange
        var controller = MakeController();

        // Act
        var trails = await Search(
            controller, name: "   ");

        // Assert
        Assert.That(trails.Count, Is.EqualTo(4));
    }

    // -----------------------------------------
    // DIFFICULTY FILTER TESTS
    // -----------------------------------------

    // TEST 9
    [Test]
    public async Task Index_DifficultyFilter_ReturnsOnlyMatchingTrails()
    {
        // Arrange
        var controller = MakeController();

        // Act
        var trails = await Search(
            controller, difficulty: "Moderate");

        // Assert
        Assert.That(
            trails.Select(t => t.TrailId),
            Is.EquivalentTo(new[] { 2, 4 }));
    }

    // TEST 10
    [Test]
    public async Task Index_DifficultyWithoutMatches_ReturnsEmptyList()
    {
        // Arrange
        var controller = MakeController();

        // Act
        var trails = await Search(
            controller, difficulty: "Extreme");

        // Assert
        Assert.That(trails, Is.Empty);
    }

    // -----------------------------------------
    // LENGTH FILTER TESTS
    // -----------------------------------------

    // TEST 11
    [Test]
    public async Task Index_UnderFiveMiles_ExcludesFiveMileBoundary()
    {
        // Arrange
        var controller = MakeController();

        // Act
        var trails = await Search(
            controller, length: "under5");

        // Assert
        Assert.That(trails.Count, Is.EqualTo(1));
        Assert.That(trails[0].TrailId, Is.EqualTo(1));
    }

    // TEST 12
    [Test]
    public async Task Index_FiveToTenMiles_IncludesBothBoundaries()
    {
        // Arrange
        var controller = MakeController();

        // Act
        var trails = await Search(
            controller, length: "5to10");

        // Assert
        Assert.That(
            trails.Select(t => t.TrailId),
            Is.EquivalentTo(new[] { 2, 3 }));
    }

    // TEST 13
    [Test]
    public async Task Index_OverTenMiles_ExcludesTenMileBoundary()
    {
        // Arrange
        var controller = MakeController();

        // Act
        var trails = await Search(
            controller, length: "over10");

        // Assert
        Assert.That(trails.Count, Is.EqualTo(1));
        Assert.That(trails[0].TrailId, Is.EqualTo(4));
    }

    // TEST 14
    [Test]
    public async Task Index_UnrecognizedLengthRange_DoesNotFilter()
    {
        // Arrange
        var controller = MakeController();

        // Act
        var trails = await Search(
            controller, length: "other");

        // Assert
        Assert.That(trails.Count, Is.EqualTo(4));
    }

    // -----------------------------------------
    // RATING FILTER TESTS
    // -----------------------------------------

    // TEST 15
    [Test]
    public async Task Index_RatingFilter_ReturnsOnlyExactRating()
    {
        // Arrange
        var controller = MakeController();

        // Act
        var trails = await Search(
            controller, rating: 5);

        // Assert
        Assert.That(
            trails.Select(t => t.TrailId),
            Is.EquivalentTo(new[] { 1, 3 }));
    }

    // -----------------------------------------
    // COMBINED FILTER TEST
    // -----------------------------------------

    // TEST 16
    [Test]
    public async Task Index_MultipleFilters_AppliesAllConditions()
    {
        // Arrange
        var controller = MakeController();

        // Act
        var trails = await Search(
            controller,
            name: "Falls",
            difficulty: "Moderate",
            length: "5to10",
            rating: 4);

        // Assert
        Assert.That(trails.Count, Is.EqualTo(1));
        Assert.That(trails[0].TrailId, Is.EqualTo(2));
    }

    // -----------------------------------------
    // FAKE REPOSITORY
    // -----------------------------------------

    // Replaces the real database repository
    // with sample data stored in memory.
    private sealed class FakeTrailRepository : ITrailRepository
    {
        private readonly List<Trail> _trails;

        public FakeTrailRepository(List<Trail> trails)
        {
            _trails = trails;
        }

        // Return all sample trails.
        public Task<IEnumerable<Trail>> ReadAllAsync()
        {
            return Task.FromResult<IEnumerable<Trail>>(_trails);
        }

        // Return one sample trail by ID.
        public Task<Trail?> ReadAsync(int id)
        {
            var trail = _trails.FirstOrDefault(
                t => t.TrailId == id);

            return Task.FromResult(trail);
        }

        // These methods are not needed for
        // the controller actions being tested.
        public Task<Trail> CreateAsync(Trail trail)
            => throw new NotSupportedException();

        public Task<Trail?> UpdateAsync(int id, Trail trail)
            => throw new NotSupportedException();

        public Task<bool> DeleteAsync(int id)
            => throw new NotSupportedException();
    }
}
