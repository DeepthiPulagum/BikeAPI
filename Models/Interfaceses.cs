using BikeSharedLibrary;

namespace BikeAPI.Models
{
    public interface IOrders
    {
        Task<IEnumerable<Orders>> GetOrders();
        Task<Orders> GetOrdersByID(int id);
        Task<Orders> CreateOrder(Orders order, Order_items order_Items);
        Task<Orders> UpdateOrder(Orders order, Order_items order_Items);
        Task<Orders> DeleteOrder(int id);
        Task<IEnumerable<Customers>> GetCustomers();
        Task<Customers> GetCustomersByID(int id);
        Task<Customers> InsertCustomer(Customers customer);
        Task<Customers> UpdateCustomer(Customers customer);
        Task<Customers> DeleteCustomer(int id);

    }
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
