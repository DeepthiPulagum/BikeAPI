using BikeSharedLibrary;
using Microsoft.EntityFrameworkCore;

namespace BikeAPI.Models
{
    public class StaffRepo : IStaff
    {
        public readonly ApplicationDBContext applicationDBContext;
        public StaffRepo(ApplicationDBContext applicationDBContext)
        {
            this.applicationDBContext = applicationDBContext;
        }
        public async Task<Staffs> AddStaff(Staffs staff)
        {
           var results = await applicationDBContext.Staffs.AddAsync(staff);
            await applicationDBContext.SaveChangesAsync();
            return results.Entity;
        }

        public async Task DeleteStaff(int id)
        {
            var person = await applicationDBContext.Staffs.FirstOrDefaultAsync(opt =>opt.staff_id == id);
            if (person != null)
            {
                applicationDBContext.Staffs.Remove(person);
                await applicationDBContext.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Staffs>> GetStaffs()
        {
            try
            {
                var allStaff = await applicationDBContext.Staffs.ToListAsync();
                return allStaff;
            }
            catch (Exception ex)
            {
                var message = ex.Message;
                return null;
            }
        }

        public async Task<Staffs> GetStaffsByEmail(string email)
        {
            try
            {
                return await applicationDBContext.Staffs.FirstOrDefaultAsync(opt => opt.email.Contains(email));
            }
            catch (Exception ex)
            {
                return null;
            }
            
        }

        public async Task<Staffs> GetStaffsById(int id)
        {
            try
            {
                return await applicationDBContext.Staffs.FirstOrDefaultAsync(opt => opt.staff_id == id);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<Staffs> UpdateStaff(Staffs staff)
        {
            var person = await applicationDBContext.Staffs.FirstOrDefaultAsync(opt => opt.staff_id == staff.staff_id);
            if(person != null)
            {
                person.first_name = staff.first_name;
                person.last_name = staff.last_name;
                person.manager_id = staff.manager_id;
                person.active = staff.active;
                person.email = staff.email;
                person.phone = staff.phone;
                person.store_id = staff.store_id;
                await applicationDBContext.SaveChangesAsync();

            }
            return person; 
        }
    }
}
