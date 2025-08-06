using Microsoft.EntityFrameworkCore;
using BikeSharedLibrary;

namespace BikeAPI.Models
{
    public class Orders : IOrders
    {
        public readonly ApplicationDBContext applicationDBContext;
        public Orders (ApplicationDBContext applicableDBContext)
        {
            this.applicationDBContext = applicableDBContext;
        }

        public async Task<Orders> CreateOrder(Orders order, Order_items order_Items)
        {
            var Order = await applicationDBContext.Orders.AddAsync(order);
            var OrderItems = await applicationDBContext.Order_items.AddAsync(order_Items);
            await applicationDBContext.SaveChangesAsync();
            return Order.Entity;
        }

        public Task<Customers> DeleteCustomer(int id)
        {
            throw new NotImplementedException();
        }

        public Task<Orders> DeleteOrder(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Customers>> GetCustomers()
        {
            try
            {
                var Customer = await applicationDBContext.Customers.ToListAsync();
                return Customer;
            }
            catch (Exception ex)
            {
                var message = ex.Message;
                return null;
            }
        }

        public async Task<Customers> GetCustomersByID(int id)
        {
            try
            {
                var cusomerID = await applicationDBContext.Customers.FirstOrDefaultAsync(apt => apt.customer_id == id);
                if (cusomerID == null)
                {
                    throw new Exception("Data not Found");

                }
                else
                {
                    return cusomerID;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        public Task<IEnumerable<Orders>> GetOrders()
        {
            throw new NotImplementedException();
        }

        public Task<Orders> GetOrdersByID(int id)
        {
            throw new NotImplementedException();
        }

        public Task<Customers> InsertCustomer(Customers customer)
        {
            throw new NotImplementedException();
        }

        public Task<Customers> UpdateCustomer(Customers customer)
        {
            throw new NotImplementedException();
        }

        public Task<Orders> UpdateOrder(Orders order, Order_items order_Items)
        {
            throw new NotImplementedException();
        }
    }
}
