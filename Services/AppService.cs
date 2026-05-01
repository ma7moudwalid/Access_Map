using AccessibilityPlacesApp.Models;

namespace AccessibilityPlacesApp.Services;

public sealed class AppService
{
    private readonly JsonDataService _dataService;
    private readonly AppData _data;

    public AppService(JsonDataService dataService)
    {
        _dataService = dataService;
        _data = _dataService.Load();
    }

    public IEnumerable<PlaceOwner> GetAllPlaceOwners() => _data.PlaceOwners;

    public void RegisterUser(DisabilityUser user)
    {
        EnsureUsernameIsUnique(user.Username);
        _data.DisabilityUsers.Add(user);
        SaveChanges();
    }

    public void RegisterPlaceOwner(PlaceOwner owner)
    {
        EnsureUsernameIsUnique(owner.Username);
        _data.PlaceOwners.Add(owner);
        SaveChanges();
    }

    public UserAccount? Login(string username, string password)
    {
        var user = _data.DisabilityUsers.FirstOrDefault(x =>
            x.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
            x.Password == password);

        if (user is not null)
        {
            return user;
        }

        return _data.PlaceOwners.FirstOrDefault(x =>
            x.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
            x.Password == password);
    }

    public void UpdateUser(DisabilityUser updatedUser)
    {
        var existing = _data.DisabilityUsers.First(x => x.Id == updatedUser.Id);
        existing.FullName = updatedUser.FullName;
        existing.Age = updatedUser.Age;
        existing.Address = updatedUser.Address;
        existing.DisabilityType = updatedUser.DisabilityType;
        existing.Gender = updatedUser.Gender;
        existing.Username = updatedUser.Username;
        existing.Password = updatedUser.Password;
        existing.FavoritePlaceOwnerIds = [.. updatedUser.FavoritePlaceOwnerIds];
        SaveChanges();
    }

    public void UpdatePlaceOwner(PlaceOwner updatedOwner)
    {
        var existing = _data.PlaceOwners.First(x => x.Id == updatedOwner.Id);
        existing.OwnerName = updatedOwner.OwnerName;
        existing.Username = updatedOwner.Username;
        existing.Password = updatedOwner.Password;
        existing.Place.PlaceName = updatedOwner.Place.PlaceName;
        existing.Place.Address = updatedOwner.Place.Address;
        existing.Place.Category = updatedOwner.Place.Category;
        existing.Place.Description = updatedOwner.Place.Description;
        existing.Place.Features = [.. updatedOwner.Place.Features];
        SaveChanges();
    }

    public IEnumerable<PlaceOwner> SearchPlaces(
        string nameKeyword,
        string addressKeyword,
        PlaceCategory? category,
        AccessibilityFeature? selectedFeature,
        DisabilityType? recommendedFor)
    {
        IEnumerable<PlaceOwner> query = _data.PlaceOwners;

        if (!string.IsNullOrWhiteSpace(nameKeyword))
        {
            query = query.Where(x => x.Place.PlaceName.Contains(nameKeyword, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(addressKeyword))
        {
            query = query.Where(x => x.Place.Address.Contains(addressKeyword, StringComparison.OrdinalIgnoreCase));
        }

        if (category.HasValue)
        {
            query = query.Where(x => x.Place.Category == category.Value);
        }

        if (selectedFeature.HasValue)
        {
            query = query.Where(x => x.Place.Features.Contains(selectedFeature.Value));
        }

        if (recommendedFor.HasValue)
        {
            var recommendedFeatures = AccessibilityRules.GetRecommendedFeatures(recommendedFor.Value);
            query = query.Where(x => x.Place.Features.Any(recommendedFeatures.Contains));
        }

        return query.OrderBy(x => x.Place.PlaceName).ToList();
    }

    public IReadOnlyList<PlaceOwner> GetFavoritePlaces(Guid userId)
    {
        var user = _data.DisabilityUsers.First(x => x.Id == userId);
        return _data.PlaceOwners
            .Where(x => user.FavoritePlaceOwnerIds.Contains(x.Id))
            .OrderBy(x => x.Place.PlaceName)
            .ToList();
    }

    public bool IsFavorite(Guid userId, Guid placeOwnerId)
    {
        var user = _data.DisabilityUsers.First(x => x.Id == userId);
        return user.FavoritePlaceOwnerIds.Contains(placeOwnerId);
    }

    public void ToggleFavorite(Guid userId, Guid placeOwnerId)
    {
        var user = _data.DisabilityUsers.First(x => x.Id == userId);

        if (user.FavoritePlaceOwnerIds.Contains(placeOwnerId))
        {
            user.FavoritePlaceOwnerIds.Remove(placeOwnerId);
        }
        else
        {
            user.FavoritePlaceOwnerIds.Add(placeOwnerId);
        }

        SaveChanges();
    }

    public void RemoveFavorite(Guid userId, Guid placeOwnerId)
    {
        var user = _data.DisabilityUsers.First(x => x.Id == userId);
        if (user.FavoritePlaceOwnerIds.Remove(placeOwnerId))
        {
            SaveChanges();
        }
    }

    public void SaveReview(Guid userId, Guid placeOwnerId, int rating, string comment)
    {
        var existingReview = _data.Reviews.FirstOrDefault(x => x.UserId == userId && x.PlaceOwnerId == placeOwnerId);

        if (existingReview is null)
        {
            _data.Reviews.Add(new PlaceReview
            {
                UserId = userId,
                PlaceOwnerId = placeOwnerId,
                Rating = rating,
                Comment = comment.Trim(),
                CreatedAt = DateTime.UtcNow
            });
        }
        else
        {
            existingReview.Rating = rating;
            existingReview.Comment = comment.Trim();
            existingReview.CreatedAt = DateTime.UtcNow;
        }

        SaveChanges();
    }

    public IReadOnlyList<PlaceReview> GetReviewsForPlace(Guid placeOwnerId) =>
        _data.Reviews
            .Where(x => x.PlaceOwnerId == placeOwnerId)
            .OrderByDescending(x => x.CreatedAt)
            .ToList();

    public PlaceReview? GetReviewByUser(Guid userId, Guid placeOwnerId) =>
        _data.Reviews.FirstOrDefault(x => x.UserId == userId && x.PlaceOwnerId == placeOwnerId);

    public double GetAverageRating(Guid placeOwnerId)
    {
        var placeReviews = _data.Reviews.Where(x => x.PlaceOwnerId == placeOwnerId).ToList();
        return placeReviews.Count == 0 ? 0 : placeReviews.Average(x => x.Rating);
    }

    private void EnsureUsernameIsUnique(string username)
    {
        var exists = _data.DisabilityUsers.Any(x => x.Username.Equals(username, StringComparison.OrdinalIgnoreCase)) ||
                     _data.PlaceOwners.Any(x => x.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

        if (exists)
        {
            throw new InvalidOperationException("Username already exists. Please choose another one.");
        }
    }

    private void SaveChanges() => _dataService.Save(_data);
}
