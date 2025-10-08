namespace HotelListing.Api.DTOs.Hotel;

public record GetHotelsDto
    (
    string Id,
    string Name,
    string Address,
    double Rating,
    int Country
    );
    
