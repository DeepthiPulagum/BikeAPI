using BikeSharedLibrary;

namespace BikeAPI.Models
{
    public interface IStores
    {
        Task<IEnumerable<Stores>> GetStores();
        Task<Stores> GetStoreById(int id);
        Task<IEnumerable<Stores>> GetStoreByName(string name);
        Task<IEnumerable<Stores>> GetStoreByCity(string cityname);
        Task<Stores> OpenStore(Stores store);
        Task DeleteStore(int id);
        Task<Stores> UpdateStoreById(Stores store);

    }
    public interface IStaff
    {
        Task<IEnumerable<Staffs>> GetStaffs();
        Task<Staffs> GetStaffsById(int id);
        Task<Staffs> GetStaffsByEmail(string email);
        Task<Staffs> AddStaff(Staffs staff);
        Task<Staffs> UpdateStaff(Staffs staff);
        Task DeleteStaff(int id);
    }
}
