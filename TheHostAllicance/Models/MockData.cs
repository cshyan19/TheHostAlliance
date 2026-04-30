namespace TheHostAllicance.Models;

public static class MockData
{
    // UnitIds match real DB IDs in SEdgeOS (Company 4 - Rentradise)
    public static List<MarketplaceAvailableUnitDto> GetMockUnits() => new()
    {
        new() { UnitId = 4, UnitTitle = "Optimus. Passion Suite @6Pax", PropertyName = "M - Optimus", City = "Johor Bahru", NightlyRate = 287.50m, TotalAmount = 287.50m, Nights = 1, PhotoUrl = "https://sedgeosstorage.blob.core.windows.net/uploads/units/64504322-95ef-46a9-9594-dc45b43585c0.jpg" },
        new() { UnitId = 18, UnitTitle = "D'Pristine. Warm Nest Suite @4Pax", PropertyName = "M - D'Pristine", City = "Johor Bahru", NightlyRate = 253.00m, TotalAmount = 253.00m, Nights = 1, PhotoUrl = "https://sedgeosstorage.blob.core.windows.net/uploads/units/1c559528-e526-4ba7-9c3f-6c9d6e6a5675.jpg" },
        new() { UnitId = 5, UnitTitle = "Afiniti Executive Suite", PropertyName = "M - Afiniti", City = "Johor Bahru", NightlyRate = 220.00m, TotalAmount = 220.00m, Nights = 1, PhotoUrl = "https://sedgeosstorage.blob.core.windows.net/uploads/units/e3c3db6c-ebb2-438c-93d3-18e9691ad0d0.jpg" },
        new() { UnitId = 17, UnitTitle = "D'Pristine. Myles Suite @2Pax", PropertyName = "M - D'Pristine", City = "Johor Bahru", NightlyRate = 168.00m, TotalAmount = 168.00m, Nights = 1, PhotoUrl = "https://sedgeosstorage.blob.core.windows.net/uploads/units/58b01398-d384-4aaa-bca5-ac6613c1959b.jpg" },
        new() { UnitId = 2, UnitTitle = "1 Medini Urban Loft", PropertyName = "M - 1 Medini", City = "Johor Bahru", NightlyRate = 201.60m, TotalAmount = 201.60m, Nights = 1, PhotoUrl = "https://sedgeosstorage.blob.core.windows.net/uploads/units/d4bb5ffc-f7b2-4160-bf88-79f793f8eddc.jpg" },
        new() { UnitId = 3, UnitTitle = "Grand Medini Heritage Room", PropertyName = "M - Grand Medini", City = "Johor Bahru", NightlyRate = 176.00m, TotalAmount = 176.00m, Nights = 1, PhotoUrl = "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?auto=format&fit=crop&q=80&w=1000" },
    };
}
