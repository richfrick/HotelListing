using System.ComponentModel.DataAnnotations;

namespace HotelListing.Api.DTOs.Country;

public class UpdateCountry :CreateCountryDto
{
    [Required]
    public int CountryId { get; set; }
    
}