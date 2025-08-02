using BikeAPI.Models;
using BikeSharedLibrary;
using Microsoft.AspNetCore.Mvc;

namespace BikeAPI.Controllers
{
    [Route("api/v1/[Controller]")]
    [ApiController]
    public class StoreController : ControllerBase
    {

        public readonly IStores _Stores;
        public StoreController(IStores stores)
        {
            _Stores = stores;
        }

        [HttpGet]
        public async Task<ActionResult> GetStores()
        {
            try
            {
                var store = await _Stores.GetStores();
                if (store == null)
                {
                    return NotFound("Stores not found");
                }
                else
                {
                    return Ok(store);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }

        }

        [HttpDelete]
        public async Task<ActionResult> DeleteStore(int id)
        {
            try
            {
                if (id == null)
                {
                    return BadRequest();
                }
                else
                {
                    await _Stores.DeleteStore(id);
                    return Ok();
                }
            }
            catch (Exception ex)
            {

                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }

        }

        [HttpPost]
        public async Task<ActionResult> AddStore(Stores stores)
        {
            try
            {
                if(stores == null)
                {
                    return BadRequest();
                }
                else
                {
                    var storeopen = await _Stores.OpenStore(stores);
                    return Created("", storeopen);
                }
            }
            catch (Exception ex)
            {

                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet ("{int id}")]
        public async Task<ActionResult> GetStoreById( int id)
        {
            try
            {
                if (id == null)
                { return BadRequest(); }
                else
                {
                    var StoreById = await _Stores.GetStoreById(id);
                    if (StoreById == null)
                    {
                        return NotFound("Store not found");
                    }
                    else
                    {
                        return Ok(StoreById);
                    }
                }
            }
            catch (Exception ex) 
            { 
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpPut("{int id}")]
        public async Task<ActionResult> updateStore(Stores stores)
        {
            try
            {
                if (stores.store_id == null)
                {
                    return BadRequest();
                }
                else
                {
                    var storeUpdate = await _Stores.UpdateStoreById(stores);
                    return Ok(storeUpdate);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet ("searchBySname")]
        public async Task<ActionResult> searchBySname(string name)
        {
            try
            {
                if (name == null)
                {
                    return BadRequest();
                }
                else
                {
                    var searchname = await _Stores.GetStoreByName(name);
                    return Ok(searchname);
                }
            }
            catch(Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        //[HttpGet("{name string}")]
        //public async Task<ActionResult> searchByCity(string name)
        //{
        //    try
        //    {
        //        if (name == null)
        //        {
        //            return BadRequest();
        //        }
        //        else
        //        {
        //            var searchname = await _Stores.GetStoreByCity(name);
        //            return Ok(searchname);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        //    }
        //}
    }
}
