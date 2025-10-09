using HotelListing.Api.DTOs.Country;

namespace HotelListing.Api.Contracts;

public interface ICountriesService
{
    Task<IEnumerable<GetCountriesDto>> GetCountriesAsync();
    Task<GetCountryDto?> GetCountryAsync(int id);
    Task UpdateCountryAsync(int id, UpdateCountryDto countryDto);
    Task<GetCountryDto> PostCountryAsync(CreateCountryDto countryDto);
    Task DeleteCountryAsync(int id);
    Task<bool> CountryExistsAsync(int id);
}