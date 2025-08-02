using BikeAPI.Models;
using Microsoft.AspNetCore.Mvc;
using BikeSharedLibrary;

namespace BikeAPI.Controllers
{
    [Route("api/v1/[Controller]")]
    [ApiController]
    public class StaffController : ControllerBase
    {
        public readonly IStaff _staffRepo;
        public StaffController(IStaff staffRepo)
        {
            this._staffRepo = staffRepo;
        }
        [HttpGet]
        public async Task<IActionResult> EmployeeList()
        {
            try
            {
                return Ok(await _staffRepo.GetStaffs());

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Staffs>> GetEmployee(int id)
        {
            try
            {
                var person = await _staffRepo.GetStaffsById(id);
                if (person == null)
                {
                    return NotFound("Staff not found");
                }
                else
                {
                    return Ok(person);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }

        }

        //[HttpGet("{email:Guid}")]
        //public async Task<ActionResult<Staffs>> EmployeeByEmail(string email)
        //{
        //    try
        //    {
        //        if (email == null)
        //        {
        //            return NotFound("Email not Found");
        //        }
        //        else
        //        {
        //            return Ok(await _staffRepo.GetStaffsByEmail(email));
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        //    }
        //}
        [HttpPost]
        public async Task<ActionResult> AddStaff(Staffs staff)
        {
            try
            {
                if(staff == null)
                {
                    return BadRequest();
                }
                else
                {
                    var employee = await _staffRepo.AddStaff(staff);
                    return Created("",employee);
                }
            }
            catch (Exception ex)
            {

                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpPut]
        public async Task<ActionResult> UpdateStaff(Staffs staff)
        {
            try
            {
                if (staff == null)
                {
                    return BadRequest();
                }
                else
                {
                    var employee = await _staffRepo.UpdateStaff(staff);
                    return Ok(employee);
                }
            }
            catch (Exception ex)
            {

                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpDelete]
        public async Task<ActionResult> DeleteStaff(int id)
        {
            try
            {
                if (id == null)
                {
                    return BadRequest();
                }
                else
                {
                    await _staffRepo.DeleteStaff(id);
                    return Ok();
                }
            }
            catch (Exception ex)
            {

                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
