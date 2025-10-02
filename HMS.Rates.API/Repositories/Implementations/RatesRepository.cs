using HMS.Rates.API.Repositories.Interfaces;

namespace HMS.Rates.API.Repositories.Implementations
{
    public class RatesRepository : IRatesRepository
    {
        private static readonly Dictionary<string, decimal> RoomTypeNightlyRates = new(StringComparer.OrdinalIgnoreCase)
        {
            { "single", 50m },
            { "double", 80m },
            { "deluxe", 120m },
            { "suite", 200m }
        };

        public Task<decimal?> GetNightlyRateAsync(string roomType)
        {
            if (string.IsNullOrWhiteSpace(roomType))
            {
                return Task.FromResult<decimal?>(null);
            }
            if (RoomTypeNightlyRates.TryGetValue(roomType, out var nightly))
            {
                return Task.FromResult<decimal?>(nightly);
            }
            return Task.FromResult<decimal?>(null);
        }
    }
}

