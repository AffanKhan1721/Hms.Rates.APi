using HMS.Rates.API.Repositories.Interfaces;
using HMS.Rates.API.Services.Interfaces;

namespace HMS.Rates.API.Services
{
    public class RatesService : IRatesService
    {
        private readonly IRatesRepository _ratesRepository;

        public RatesService(IRatesRepository ratesRepository)
        {
            _ratesRepository = ratesRepository;
        }

        public async Task<decimal> GetPriceAsync(string roomType, int nights)
        {
            if (nights <= 0) nights = 1;
            var nightly = await _ratesRepository.GetNightlyRateAsync(roomType);
            if (nightly == null)
            {
                throw new KeyNotFoundException("Unknown roomType");
            }
            return nightly.Value * nights;
        }
    }
}


