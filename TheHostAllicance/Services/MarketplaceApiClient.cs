using System.Net.Http.Json;
using TheHostAllicance.Models;

namespace TheHostAllicance.Services;

public class MarketplaceApiClient
{
    private readonly HttpClient _http;

    public MarketplaceApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<UnitSummaryDto>> GetUnitsAsync()
    {
        try
        {
            return await _http.GetFromJsonAsync<List<UnitSummaryDto>>(
                "/api/marketplace/units") ?? [];
        }
        catch
        {
            return [];
        }
    }

    public async Task<UnitDetailDto?> GetUnitAsync(Guid id)
    {
        try
        {
            return await _http.GetFromJsonAsync<UnitDetailDto>(
                $"/api/marketplace/units/{id}");
        }
        catch
        {
            return null;
        }
    }

    public async Task<List<AvailabilityDayDto>> GetAvailabilityAsync(
        Guid unitId, DateTime from, DateTime to)
    {
        try
        {
            var url = $"/api/marketplace/units/{unitId}/availability?from={from:yyyy-MM-dd}&to={to:yyyy-MM-dd}";
            return await _http.GetFromJsonAsync<List<AvailabilityDayDto>>(url) ?? [];
        }
        catch
        {
            return [];
        }
    }

    public async Task<BookingConfirmationDto?> CreateBookingAsync(CreateBookingRequest request)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("/api/marketplace/bookings", request);
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<BookingConfirmationDto>();
            return null;
        }
        catch
        {
            return null;
        }
    }
}
