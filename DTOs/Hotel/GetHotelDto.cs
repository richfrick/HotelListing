namespace HotelListing.Api.DTOs.Hotel;

public record GetHotelDto
(
    string Id,
    string Name,
    string Address,
    double Rating,
    int CountryId
);