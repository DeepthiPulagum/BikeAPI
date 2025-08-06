using BikeSharedLibrary;
using Microsoft.EntityFrameworkCore;

namespace BikeAPI.Models
{
    public class StoresInfo : IStores
    {
        public readonly ApplicationDBContext applicationDBContext;
        public StoresInfo(ApplicationDBContext applicationDBContext)
        {
            this.applicationDBContext = applicationDBContext;
        }

        public async Task DeleteStore(int id)
        {
            var store = await applicationDBContext.Stores.FirstOrDefaultAsync(opt => opt.store_id == id);
            if (store != null)
            {
                applicationDBContext.Stores.Remove(store);
                await applicationDBContext.SaveChangesAsync();
            }

        }

        public async Task<IEnumerable<Stores>> GetStoreByCity(string cityname)
        {
            try
            {
                var storesInCity = await applicationDBContext.Stores.Where(opt => opt.city.Contains(cityname)).ToListAsync();
                return (IEnumerable<Stores>)storesInCity;
            }
            catch (Exception ex)
            {
                var message = ex.Message;
                return null;
            }

        }

        public async Task<IEnumerable<Stores>> GetStores()
        {
            try
            {
                var Stores = await applicationDBContext.Stores.ToListAsync();
                return Stores;
            }
            catch (Exception ex)
            {
                var message = ex.Message;
                return null;
            }
        }

        public async Task<IEnumerable<Stores>> GetStoreByName(string name)
        {
            try
            {
                var store = await applicationDBContext.Stores.Where(opt => opt.store_name.Contains(name)).ToListAsync();
                return (IEnumerable<Stores>)store;
            }
            catch (Exception ex)
            {
                var message = ex.Message;
                return null;
            }
        }

        public async Task<Stores> GetStoreById(int id)
        {
            var storeById = await applicationDBContext.Stores.FirstOrDefaultAsync(opt => opt.store_id == id);
            if (storeById == null)
            {
                throw new Exception("Data not found");
            }
            else
            {  return storeById; }
            
        }

        public async Task<Stores> OpenStore(Stores store)
        {
            var results = await applicationDBContext.Stores.AddAsync(store);
            await applicationDBContext.SaveChangesAsync();
            return results.Entity;
        }

        public async Task<Stores> UpdateStoreById(Stores storeDetails)
        {
            var store = await applicationDBContext.Stores.FirstOrDefaultAsync(opt => opt.store_id == storeDetails.store_id);
            if (store != null)
            {
                store.store_id = store.store_id;
                store.store_name = store.store_name;
                store.city = store.city;
                store.email = store.email;
                store.phone = store.phone;
                store.zip_code = store.zip_code;
                await applicationDBContext.SaveChangesAsync();
                return store;
            }
            else
            {
                throw new Exception();
            }
        }
    }
}