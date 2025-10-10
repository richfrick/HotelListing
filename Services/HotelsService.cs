using HotelListing.Api.Constants;
using HotelListing.Api.Data;
using HotelListing.Api.DTOs.Country;
using HotelListing.Api.DTOs.Hotel;
using HotelListing.Api.Results;
using Microsoft.EntityFrameworkCore;

namespace HotelListing.Api.Services;

public class HotelsService(HotelListingDbContext context) : IHotelsService
{
    public async Task<Result<IEnumerable<GetHotelsDto>>> GetHotelsAsync()
    {
        var hotels = await context.Hotels
            .Select(h => new GetHotelsDto(h.Id, h.Name, h.Address, h.Rating, h.CountryId))
            .ToListAsync();

        return Result<IEnumerable<GetHotelsDto>>.Success(hotels);
    }

    public async Task<Result<GetHotelDto>> GetHotelAsync(int id)
    {
        //SELECT * FROM Hotels
        //LEFT JOIN Countries ON Hotels.CountryId = Countries.CountryId
        //WHERE Hotels.Id = @ID
        var hotel = await context.Hotels
            .Where(h => h.Id == id)
            //.Include(q => q.CountryId)
            .Select(h => new GetHotelDto(
                h.Id,
                h.Name,
                h.Address,
                h.Rating,
                h.Country!.Name))
            .FirstOrDefaultAsync();

        if (hotel is null) Result<GetHotelDto>.Failure(new Error(ErrorCodes.NotFound, $"Hotel {id} was not found"));
        return Result<GetHotelDto>.Success(hotel);
    }

    public async Task<Result<GetHotelDto>> PostHotelAsync(CreateHotelDto hotelDto)
    {
        try
        {
            var exists = await HotelExistsAsync(hotelDto.Name);
            if (exists)
                return Result<GetHotelDto>
                    .Failure(new Error(ErrorCodes.Conflict, $"Hotel with name '{hotelDto.Name}' already exists"));

            var hotel = new Hotel
            {
                Name = hotelDto.Name,
                Address = hotelDto.Address,
                Rating = hotelDto.Rating,
                CountryId = hotelDto.CountryId
            };

            context.Hotels.Add(hotel);
            await context.SaveChangesAsync();

            var returnDto = new GetHotelDto(
                hotel.Id,
                hotel.Name,
                hotel.Address,
                hotel.Rating,
                string.Empty);

            return Result<GetHotelDto>.Success(returnDto);
        }
        catch (Exception)
        {
            return Result<GetHotelDto>.Failure(new Error(ErrorCodes.Failure, "Unexpected error while creating hotel."));
        }
    }

    public async Task<Result> UpdateHotelAsync(int id, UpdateHotelDto hotelDto)
    {
        try
        {
            if (id != hotelDto.Id)
                return Result.Failure(new Error(ErrorCodes.Validation, "Id route value does not match payload Id."));

            var hotel = await context.Hotels.FindAsync(id);
            if (hotel is null) return Result.Failure(new Error(ErrorCodes.NotFound, $"Hotel id '{id}' not found"));

            var duplicateName = await context.Hotels.AnyAsync(h => h.Id != id && h.Name == hotelDto.Name);
            if (duplicateName)
                return Result.Failure(new Error(ErrorCodes.Conflict,
                    $"Hotel with name '{hotelDto.Name}' already exists"));

            hotel.Name = hotelDto.Name;
            hotel.Address = hotelDto.Address;
            hotel.Rating = hotelDto.Rating;
            hotel.CountryId = hotelDto.CountryId;
            context.Hotels.Update(hotel);
            await context.SaveChangesAsync();

            return Result.Success();
        }
        catch (Exception)
        {
            return Result.Failure(new Error(ErrorCodes.Failure, "Unexpected error occurred while updating hotel."));
        }
    }

    public async Task<Result> DeleteHotelAsync(int id)
    {
        try
        {
            var hotel = await context.Countries.FindAsync(id);
            if (hotel is null) return Result.Failure(new Error(ErrorCodes.NotFound, $"Hotel id '{id}' not found"));

            await context.Hotels.Where(q => q.Id == id).ExecuteDeleteAsync();
            return Result.Success();
        }
        catch (Exception)
        {
            return Result.Failure(new Error(ErrorCodes.Failure, "Unexpected error while deleting hotel."));
        }
    }

    public bool HotelExists(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> HotelExistsAsync(int id)
    {
        return await context.Hotels
            .AnyAsync(h => h.Id == id);
    }

    public async Task<bool> HotelExistsAsync(string name)
    {
        return await context.Hotels
            .AnyAsync(h => h.Name.ToLower().Trim() == name.ToLower().Trim());
    }
}