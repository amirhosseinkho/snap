namespace RideShare.Api.Domain.Entities;

public class Rating
{
    public Guid RatingId { get; set; }
    public Guid TripId { get; set; }
    public Guid FromUserId { get; set; }
    public Guid ToUserId { get; set; }
    public int Score { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }

    public Trip Trip { get; set; } = default!;
}

