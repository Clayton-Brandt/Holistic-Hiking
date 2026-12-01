using Holistic_Hiking.Controllers;
using Holistic_Hiking.Models.Entities;
using Holistic_Hiking.Services;
using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;

namespace Holistic_Hiking.Tests.Controllers;

// Unit tests for TrailsController
[TestFixture]
public class TrailsControllerTests
{
    /* ----------------------------------
                TEST DATA
    ------------------------------------- */

    // Create sample trail data without using the database.
    private static List<Trail> SampleTrails() =>
    [
        new Trail
        {
            TrailId = 1,
            Name = "Laurel Falls",
            Difficulty = "Easy",
            Length = 4.9,
            Ratings = new List<Rating>
            {
                new Rating { Value = 5 },
                new Rating { Value = 5 }
            }
        },

        new Trail
        {
            TrailId = 2,
            Name = "Rainbow Falls",
            Difficulty = "Moderate",
            Length = 5.0,
            Ratings = new List<Rating>
            {
                new Rating { Value = 3 },
                new Rating { Value = 5 }
            }
        },

        new Trail
        {
            TrailId = 3,
            Name = "Mount LeConte",
            Difficulty = "Hard",
            Length = 10.0,
            Ratings = new List<Rating>
            {
                new Rating { Value = 4 },
                new Rating { Value = 4 }
            }
        },

        new Trail
        {
            TrailId = 4,
            Name = "Alum Cave",
            Difficulty = "Moderate",
            Length = 10.1,
            Ratings = new List<Rating>()
        }
    ];

    /* ----------------------------------
              HELPER METHODS
    ------------------------------------- */

    // Create a controller using the fake repository.
    private static TrailsController MakeController()
    {
        var repository = new FakeTrailRepository(
            SampleTrails());

        return new TrailsController(repository);
    }

    // Execute the Index method and retrieve the trail list.
    private static async Task<List<Trail>> Search(
        TrailsController controller,
        string? name = null,
        string? difficulty = null,
        string? length = null,
        int? rating = null)
    {
        var result = await controller.Index(
            name, difficulty, length, rating);

        Assert.That(result, Is.InstanceOf<ViewResult>());

        var model = ((ViewResult)result).Model;

        Assert.That(
            model,
            Is.InstanceOf<IEnumerable<Trail>>());

        return ((IEnumerable<Trail>)model!).ToList();
    }

    /* ----------------------------------
              TRAIL DETAILS
    ------------------------------------- */

    // Test No. 1 - Happy Case
    // Verify that an existing trail is returned.
    [Test]
    public async Task Details_ExistingTrail_ReturnsView()
    {
        // Arrange
        var controller = MakeController();

        // Act
        var result = await controller.Details(2);

        // Assert
        Assert.That(result, Is.InstanceOf<ViewResult>());

        var trail = (Trail)((ViewResult)result).Model!;

        Assert.That(trail.TrailId, Is.EqualTo(2));
    }

    // Test No. 2 - Sad Case
    // Verify that a nonexistent trail returns NotFound.
    [Test]
    public async Task Details_NonexistentTrail_ReturnsNotFound()
    {
        // Arrange
        var controller = MakeController();

        // Act
        var result = await controller.Details(999);

        // Assert
        Assert.That(result, Is.InstanceOf<NotFoundResult>());
    }

    /* ----------------------------------
                TRAIL SEARCH
    ------------------------------------- */

    // Test No. 3 - Happy Case
    // Verify that partial searches ignore capitalization.
    [Test]
    public async Task Index_PartialName_ReturnsMatchingTrails()
    {
        // Arrange
        var controller = MakeController();

        // Act
        var trails = await Search(
            controller, name: "fALLs");

        // Assert
        Assert.That(
            trails.Select(t => t.TrailId),
            Is.EquivalentTo(new[] { 1, 2 }));
    }

    // Test No. 4 - Sad Case
    // Verify that an unmatched search returns no trails.
    [Test]
    public async Task Index_NoMatchingName_ReturnsEmptyList()
    {
        // Arrange
        var controller = MakeController();

        // Act
        var trails = await Search(
            controller, name: "Nonexistent Trail");

        // Assert
        Assert.That(trails, Is.Empty);
    }

    /* ----------------------------------
              DIFFICULTY FILTER
    ------------------------------------- */

    // Test No. 5 - Happy Case
    // Verify that the difficulty filter works correctly.
    [Test]
    public async Task Index_DifficultyFilter_ReturnsMatchingTrails()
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

    /* ----------------------------------
                LENGTH FILTER
    ------------------------------------- */

    // Test No. 6 - Happy Case
    // Verify that trails under 5 miles are returned.
    [Test]
    public async Task Index_UnderFiveMiles_ReturnsMatchingTrails()
    {
        // Arrange
        var controller = MakeController();

        // Act
        var trails = await Search(
            controller, length: "under5");

        // Assert
        Assert.That(
            trails.Select(t => t.TrailId),
            Is.EquivalentTo(new[] { 1 }));
    }

    // Test No. 7 - Happy Case
    // Verify that the 5-10 mile filter includes both boundaries.
    [Test]
    public async Task Index_FiveToTenMiles_IncludesBoundaries()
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

    // Test No. 8 - Happy Case
    // Verify that trails over 10 miles are returned.
    [Test]
    public async Task Index_OverTenMiles_ReturnsMatchingTrails()
    {
        // Arrange
        var controller = MakeController();

        // Act
        var trails = await Search(
            controller, length: "over10");

        // Assert
        Assert.That(
            trails.Select(t => t.TrailId),
            Is.EquivalentTo(new[] { 4 }));
    }

    /* ----------------------------------
                RATING FILTER
    ------------------------------------- */

    // Test No. 9 - Happy Case
    // Verify that trails are filtered by average rating
    // and that unrated trails are excluded.
    [Test]
    public async Task Index_RatingFilter_ReturnsMatchingAverage()
    {
        // Arrange
        var controller = MakeController();

        // Act
        var trails = await Search(
            controller, rating: 4);

        // Assert
        Assert.That(
            trails.Select(t => t.TrailId),
            Is.EquivalentTo(new[] { 2, 3 }));
    }

    /* ----------------------------------
              FAKE REPOSITORY
    ------------------------------------- */

    // Simulates the trail repository without SQLite.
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
            return Task.FromResult<IEnumerable<Trail>>(
                _trails);
        }

        // Return an individual trail by ID.
        public Task<Trail?> ReadAsync(int id)
        {
            var trail = _trails.FirstOrDefault(
                t => t.TrailId == id);

            return Task.FromResult(trail);
        }

        // The following methods are not needed
        // for the controller actions being tested.
        public Task<Trail> CreateAsync(Trail trail)
            => throw new NotSupportedException();

        public Task<Trail?> UpdateAsync(int id, Trail trail)
            => throw new NotSupportedException();

        public Task<bool> DeleteAsync(int id)
            => throw new NotSupportedException();
    }
}
