namespace HMS.Rates.API.Repositories.Interfaces
{
    public interface IRatesRepository
    {
        Task<decimal?> GetNightlyRateAsync(string roomType);
    }
}






