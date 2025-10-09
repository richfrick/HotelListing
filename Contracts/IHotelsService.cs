using HotelListing.Api.DTOs.Hotel;

namespace HotelListing.Api.Services;

public interface IHotelsService
{
    Task<IEnumerable<GetHotelsDto>> GetHotelsAsync();
    Task<GetHotelDto?> GetHotelAsync(int id);
    Task UpdateHotelAsync(int id, UpdateHotelDto hotelDto);
    Task<GetHotelDto> PostHotelAsync(CreateHotelDto hotelDto);
    Task DeleteHotelAsync(int id);
    bool HotelExists(int id);
}