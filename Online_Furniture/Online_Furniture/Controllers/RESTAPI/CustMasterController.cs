using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Online_Furniture.ApplicationContext;
using Online_Furniture.Models;
using Online_Furniture.Tools;

namespace Online_Furniture.Controllers.RESTAPI
{
    [Route("RESTAPI/[controller]")]
    [ApiController]
    public class CustMasterController : ControllerBase
    {
        ApplicationDBContext _DbContext;
        public CustMasterController(ApplicationDBContext DbContext)
        {
            _DbContext = DbContext;
        }
        [HttpPost]
        [Route("NewCustomer")]
        public async Task<IActionResult> NewCustomer(CustomerMaster Model)
        {
            EncryptStringSample ecs = new EncryptStringSample();
            try
            {
                List<string> erros = new List<string>();
                var existsData = _DbContext.CustomerMaster.ToList();

                if (existsData.Any(o => o.Email == Model.Email))
                {
                    erros.Add("Email is already Exists");
                }

                if (existsData.Any(o => o.ContactNo == Model.ContactNo))
                {
                    erros.Add("Contact No. is already Exists");
                }

                if (existsData.Any(o => o.UserName == Model.UserName))
                {
                    erros.Add("Username is already Exists");
                }

                if (erros.Count == 0)
                {
                    var pd = Model.Password;
                    Model.Password = ecs.Encrypt(pd);
                    _DbContext.CustomerMaster.Add(Model);
                    await _DbContext.SaveChangesAsync();
                    return Ok("Saved");
                }
                else
                {
                    return Ok(erros);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("EditCustomer")]
        public async Task<IActionResult> EditCustomer(CustomerMaster Model)
        {
            try
            {
                var data = _DbContext.CustomerMaster.Where(o => o.Id != Model.Id &&
                (o.Email == Model.Email || o.UserName == Model.UserName || o.ContactNo == Model.ContactNo)).FirstOrDefault();
                if (data == null)
                {
                    data = _DbContext.CustomerMaster.Find(Model.Id);
                    data.FullName = Model.FullName;
                    data.ContactNo = Model.ContactNo;
                    data.Email = Model.Email;
                    data.AltContactNo = Model.AltContactNo;
                    data.Address = Model.Address;
                    data.Latitude = Model.Latitude;
                    data.Longitude = Model.Longitude;
                    data.City = Model.City;
                    data.UserName = Model.UserName;
                    data.Area = Model.Area;
                    _DbContext.CustomerMaster.Update(data);
                    await _DbContext.SaveChangesAsync();
                    return Ok("Saved");
                }
                else
                {
                    return Ok("Already exists");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("Authentication")]
        public async Task<IActionResult> Authentication(CustomerMaster Model)
        {
            EncryptStringSample ecs = new EncryptStringSample();
            try
            {
                var passwd = ecs.Encrypt(Model.Password);
                var data = await _DbContext.CustomerMaster.Where(o=> o.UserName == Model.UserName &&
                     o.Password == passwd).Select(o=> new
                    {
                        o.Id,
                        o.FullName,
                        o.Email,
                        o.ContactNo,
                        o.City
                    }).FirstOrDefaultAsync();
                if (data!= null)
                {
                    return Ok(data);
                }
                else
                {
                    return Ok("Invalid");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("chnagePassword")]
        public async Task<IActionResult> chnagePassword(CustomerMaster Model)
        {
            EncryptStringSample ecs = new EncryptStringSample();
            try
            {
                var passwd = ecs.Encrypt(Model.oldPassword);
                var data = await _DbContext.CustomerMaster.Where(o => o.Id == Model.Id && o.Password == passwd).FirstOrDefaultAsync();
                if (data != null)
                {
                    data.Password = ecs.Encrypt(Model.Password);
                    _DbContext.CustomerMaster.Update(data);
                    await _DbContext.SaveChangesAsync();
                    return Ok("Saved");
                }
                else
                {
                    return Ok("Incorrect Old Password");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("DetailCustomer/{id}")]
        public async Task<IActionResult> DetailCustomer(int id)
        {
            try
            {
                var data = _DbContext.CustomerMaster.Find(id);
                return Ok(data);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
