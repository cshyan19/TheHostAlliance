namespace TheHostAllicance.Models;

// ===== API Response Wrapper (mirrors SEdgeOS ApiResponse<T>) =====
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }
}

// ===== Availability Search Response =====
public class MarketplaceAvailabilityResponse
{
    public int CompanyId { get; set; }
    public string CompanyName { get; set; } = "";
    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }
    public List<MarketplaceAvailableUnitDto> Units { get; set; } = new();
}

public class MarketplaceAvailableUnitDto
{
    public int UnitId { get; set; }
    public string UnitTitle { get; set; } = "";
    public string PropertyName { get; set; } = "";
    public string City { get; set; } = "";
    public int Nights { get; set; }
    public decimal NightlyRate { get; set; }
    public decimal TotalAmount { get; set; }
    public string PhotoUrl { get; set; } = "";
}

// ===== Checkout Request =====
public class MarketplaceCheckoutRequest
{
    public int UnitId { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public int Adults { get; set; } = 1;
    public string GuestName { get; set; } = "";
    public string Email { get; set; } = "";
    public string? Phone { get; set; }
    public string? Origin { get; set; }
}

// ===== Checkout Response =====
public class MarketplaceCheckoutResponse
{
    public int BookingId { get; set; }
    public string BookingNo { get; set; } = "";
    public decimal TotalAmount { get; set; }
    public string PaymentUrl { get; set; } = "";
    public string TransactionNumber { get; set; } = "";
}
