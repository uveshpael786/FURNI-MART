using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Online_Furniture.ApplicationContext;
using Online_Furniture.Models;
using System.Runtime.CompilerServices;

namespace Online_Furniture.Controllers.RESTAPI
{
    [Route("RESTAPI/[controller]")]
    [ApiController]
    public class VendorsController : ControllerBase
    {
        ApplicationDBContext _DbContext;
        public VendorsController(ApplicationDBContext DbContext)
        {
            _DbContext= DbContext;
        }

        [HttpPost]
        [Route("NewVendor")]
        public async Task<IActionResult> NewVendor(Vendor Model)
        {
            try
            {
                if (Model != null)
                {
                    //var data = _DbContext.Vendor.Where(o=> o.BusinessName == Model.BusinessName).FirstOrDefault();
                    //if(data== null)
                    //{
                        _DbContext.Vendor.Add(Model);
                        await _DbContext.SaveChangesAsync();
                        return Ok("Saved");
                    //}
                    //else
                    //{
                    //    return Ok("Already Exists!");
                    //}
                }
                else
                {
                    return BadRequest();
                }
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);  
            }
        }

        [HttpGet]
        [Route("GetVendor")]
        public async Task<IActionResult> GetVendor()
        {
            try
            {
                var data = await _DbContext.Vendor.ToListAsync();
                return Ok(data);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("EditVendor")]
        public async Task<IActionResult> EditVendor(Vendor Model)
        {
            try
            {
                var data=await _DbContext.Vendor.Where(o=> o.Id != Model.Id && o.BusinessName==Model.BusinessName ).FirstOrDefaultAsync();
                if(data ==null)
                {
                    data = _DbContext.Vendor.Find(Model.Id);
                    data.BusinessName = Model.BusinessName;
                    data.Salesman = Model.Salesman;
                    data.ContactNo = Model.ContactNo;
                    data.AltContactNo = Model.AltContactNo;
                    data.BankName = Model.BankName;
                    data.IFSCCode = Model.IFSCCode;
                    data.AccHolder = Model.AccHolder;
                    data.AccNo = Model.AccNo;
                    data.GSTIN = Model.GSTIN;
                    _DbContext.Vendor.Update(data);
                    await _DbContext.SaveChangesAsync();
                    return Ok("Saved");
                }
                else
                {
                    return Ok("Already Exists!");
                }
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);  
            }
        }

        [HttpDelete]
        [Route("DeleteVendor/{id}")]
        public async Task<IActionResult> DeleteVendor(int? id)
        {
            try
            {
                if(id!= null)
                {
                    var data = _DbContext.Vendor.Find(id);
                    if(data!= null)
                    {
                        _DbContext.Vendor.Remove(data);
                        await _DbContext.SaveChangesAsync();
                        return Ok("Deleted Successfully!");
                    }
                    else
                    {
                        return NotFound("No such data!");
                    }
                }
                else
                {
                    return BadRequest("Id is missing");
                }
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("DetailVendor/{id}")]
        public async Task<IActionResult> DetailVendor(int? id)
        {
            try
            {
                if (id != null)
                {
                    var data = _DbContext.Vendor.Find(id);
                    if (data != null)
                    {
                        return Ok(data);
                    }
                    else
                    {
                        return NotFound("No such data!");
                    }
                }
                else
                {
                    return BadRequest("Id is missing");
                }
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);  
            }
        }
    }
}
