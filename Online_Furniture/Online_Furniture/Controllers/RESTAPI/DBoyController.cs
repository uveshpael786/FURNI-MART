using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using Online_Furniture.ApplicationContext;
using Online_Furniture.Models;

namespace Online_Furniture.Controllers.RESTAPI
{
    [Route("RESTAPI/[controller]")]
    [ApiController]
    public class DBoyController : ControllerBase
    {
        ApplicationDBContext _DbContext;
        public DBoyController(ApplicationDBContext DbContext)
        {
            _DbContext= DbContext;
        }
        [HttpPost]
        [Route("NewDBoy")]
        public async Task<IActionResult> NewDBoy(DeliveryBoy Model)
        {
            try
            {
                var data = _DbContext.DeliveryBoy.Where(o => o.Id != Model.Id && o.FullName == Model.FullName).FirstOrDefault();
                if(data==null)
                {
                    _DbContext.DeliveryBoy.Add(Model);
                   await _DbContext.SaveChangesAsync();
                    return Ok("Saved");
                }
                else
                {
                    return Ok("Already Exists");
                }
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("EditDBoy")]
        public async Task<IActionResult> EditDBoy(DeliveryBoy Model)
        {
            try
            {
                var data = _DbContext.DeliveryBoy.Where(o => o.Id != Model.Id && o.FullName == Model.FullName).FirstOrDefault();
                if (data == null)
                {
                    data = _DbContext.DeliveryBoy.Find(Model.Id);
                    data.FullName = Model.FullName;
                    data.Address = Model.Address;
                    data.ContactNo = Model.ContactNo;
                    data.Email = Model.Email;
                    data.DrivingLiscenseNo = Model.DrivingLiscenseNo;
                    data.LiscenseExpiry = Model.LiscenseExpiry;
                    data.VehicleNo = Model.VehicleNo;
                    data.VehicleName = Model.VehicleName;
                    data.Status = Model.Status;
                    _DbContext.DeliveryBoy.Update(data);
                    await _DbContext.SaveChangesAsync();
                    return Ok("Saved");
                }
                else
                {
                    return Ok("Already Exists");
                }
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);  
            }
        }
        [HttpDelete]
        [Route("DeleteDBoy/{id}")]
        public async Task<IActionResult> DeleteDBoy(int? id)
        {
            try
            {
                if (id != null)
                {
                    var data = _DbContext.DeliveryBoy.Find(id);
                    if (data != null)
                    {
                        _DbContext.DeliveryBoy.Remove(data);
                        await _DbContext.SaveChangesAsync();
                        return Ok("Deleted Successfully!");
                    }
                    else
                    {
                        return Ok("No such Data");
                    }
                }
                else
                {
                    return Ok("Id is missing");
                }
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("GetDBoy")]
        public async Task<IActionResult> GetDBoy()
        {
            try
            {
                var data =await _DbContext.DeliveryBoy.ToListAsync();
                return Ok(data);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("DetailDBoy/{id}")]
        public async Task<IActionResult> DetailDBoy(int? id)
        {
            try
            {
                if (id != null)
                {
                    var data = _DbContext.DeliveryBoy.Find(id);
                    if(data!=null)
                    {
                        return Ok(data);
                    }
                    else
                    {
                        return Ok("No such Data");
                    }
                }
                else
                {
                    return Ok("Id is missing!");
                }
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
