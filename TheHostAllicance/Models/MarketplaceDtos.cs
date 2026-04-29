namespace TheHostAllicance.Models;

public record UnitSummaryDto(
    Guid Id,
    string Title,
    string? City,
    string? Country,
    decimal BasePrice,
    string? CoverPhotoUrl,
    int Bedrooms,
    int Bathrooms,
    string? RoomKind,
    List<string> Facilities);

public record UnitDetailDto(
    Guid Id,
    string Title,
    string? Description,
    string? Address,
    string? City,
    string? Country,
    decimal MinPrice,
    decimal BasePrice,
    decimal MaxPrice,
    int Bedrooms,
    int Bathrooms,
    int OccAdults,
    int OccChildren,
    int OccInfants,
    string? RoomKind,
    List<PhotoDto> Photos,
    List<string> Facilities);

public record PhotoDto(string Url, int Position, string? Description);

public record AvailabilityDayDto(DateTime Date, int Available);

public record CreateBookingRequest(
    Guid UnitId,
    string GuestName,
    string GuestEmail,
    string? GuestPhone,
    DateTime CheckIn,
    DateTime CheckOut);

public record BookingConfirmationDto(
    Guid BookingId,
    string UnitTitle,
    DateTime CheckIn,
    DateTime CheckOut,
    int Nights,
    decimal PricePerNight,
    decimal TotalAmount,
    string Status);
