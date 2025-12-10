namespace HOUR_Zadanie.Services
{
    public interface ITravelOrderService
    {
        public Task<List<Models.TravelOrderModelView>> GetAllTravelOrdersAsync();
        public Task<Models.TravelOrderModelView?> GetTravelOrderByIdAsync(int id);
        public Task<int> CreateTravelOrderAsync(Models.TravelOrderModelView travelOrder);
        public Task UpdateTravelOrderAsync(Models.TravelOrderModelView travelOrder);
        public Task DeleteTravelOrderByIdAsync(int id);

        // helpers
        public Task<List<Models.City>> GetAllCitiesAsync();

        public Task<List<Models.Employee>> GetAllEmployeesAsync();
    }
}
