using System.Net.Http.Json;
using TheHostAllicance.Models;

namespace TheHostAllicance.Services;

public class MarketplaceApiClient
{
    private readonly HttpClient _http;
    private string _publicId = "";

    public MarketplaceApiClient(HttpClient http)
    {
        _http = http;
    }

    public void SetPublicId(string publicId) => _publicId = publicId;

    public void SetApiKey(string apiKey)
    {
        _http.DefaultRequestHeaders.Remove("X-THA-Api-Key");
        if (!string.IsNullOrEmpty(apiKey))
            _http.DefaultRequestHeaders.Add("X-THA-Api-Key", apiKey);
    }

    /// <summary>
    /// Search available units by city and date range.
    /// </summary>
    public async Task<MarketplaceAvailabilityResponse?> SearchAvailabilityAsync(
        DateTime? from = null, DateTime? to = null, string? city = null, string? unitSearch = null)
    {
        try
        {
            var query = new List<string>();
            if (from.HasValue) query.Add($"from={from.Value:yyyy-MM-dd}");
            if (to.HasValue) query.Add($"to={to.Value:yyyy-MM-dd}");
            if (!string.IsNullOrWhiteSpace(city)) query.Add($"city={Uri.EscapeDataString(city)}");
            if (!string.IsNullOrWhiteSpace(unitSearch)) query.Add($"unitSearch={Uri.EscapeDataString(unitSearch)}");

            var qs = query.Count > 0 ? "?" + string.Join("&", query) : "";
            var url = $"/api/public/marketplace/{_publicId}/alliance-units{qs}";

            var response = await _http.GetFromJsonAsync<ApiResponse<MarketplaceAvailabilityResponse>>(url);
            return response?.Success == true ? response.Data : null;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Get list of cities for the dropdown filter.
    /// </summary>
    public async Task<List<string>> GetCitiesAsync()
    {
        try
        {
            var url = $"/api/public/marketplace/{_publicId}/cities";
            var response = await _http.GetFromJsonAsync<ApiResponse<List<string>>>(url);
            return response?.Success == true ? response.Data ?? [] : [];
        }
        catch
        {
            return [];
        }
    }

    /// <summary>
    /// Checkout — creates booking + gets payment URL.
    /// </summary>
    public async Task<MarketplaceCheckoutResponse?> CheckoutAsync(MarketplaceCheckoutRequest request)
    {
        try
        {
            var url = $"/api/public/marketplace/{_publicId}/checkout";
            var response = await _http.PostAsJsonAsync(url, request);
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<ApiResponse<MarketplaceCheckoutResponse>>();
                return result?.Success == true ? result.Data : null;
            }
            return null;
        }
        catch
        {
            return null;
        }
    }
}
