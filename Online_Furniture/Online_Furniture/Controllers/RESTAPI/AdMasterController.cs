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
    public class AdMasterController : ControllerBase
    {
        ApplicationDBContext _DbContext;
        public AdMasterController(ApplicationDBContext DbContext)
        {
            _DbContext = DbContext;
        }

        [HttpPost]
        [Route("NewAdmin")]
        public async Task<IActionResult> NewAdmin(AdminMaster Model)
        {
            EncryptStringSample ecs = new EncryptStringSample();
            try
            {
                if (Model != null)
                {
                    var data = await _DbContext.AdminMaster.Where(o => o.UserName == Model.UserName).FirstOrDefaultAsync();
                    if (data == null)
                    {
                        Model.Password = "abcd@123";
                        var pd = Model.Password;
                        Model.Password= ecs.Encrypt(pd);
                        _DbContext.AdminMaster.Add(Model);
                        await _DbContext.SaveChangesAsync();
                        return Ok("Saved");
                    }
                    else
                    {
                        return BadRequest("Already Exists!");
                    }
                }
                else
                {
                    return BadRequest();
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("GetAdmin")]
        public async Task<IActionResult> GetAdmin()
        {
            try
            {
                var data = await _DbContext.AdminMaster.ToListAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet]
        [Route("Dashboard/{Id}")]
        public async Task<IActionResult> Dashboard(int Id)
        {
            try
            {
                var data = await _DbContext.AdminMaster.Where(o => o.Id == Id)
                                            .Select(o => new
                                            {
                                                o.Id,
                                                Purchases = _DbContext.PurchaseMaster.DefaultIfEmpty().Sum(s => (s != null ? (s.GrossAmt + s.GstAmt) : 0)),
                                                customer = _DbContext.CustomerMaster.Count(),
                                                orders = _DbContext.OrderMaster.Count(),
                                                sales = _DbContext.OrderDetail.DefaultIfEmpty().Sum(s => (s != null ? (s.NetAmount) : 0)),
                                                inwardStock = _DbContext.StockMaster.DefaultIfEmpty().Sum(s => (s != null ? (s.Qty) : 0)),
                                                stockValue = _DbContext.StockMaster.DefaultIfEmpty().Sum(s => (s != null ? (s.Qty * s.CostPrice) : 0)),
                                                DeliveryBoys= _DbContext.DeliveryBoy.Where(o=> o.Status== "Active").Count(),
                                                DeliveredProducts = _DbContext.Delivered.Count()
                                            }).FirstOrDefaultAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpDelete]
        [Route("DeleteAdmin/{id}")]
        public async Task<IActionResult> DeleteAdmin(int? id)
        {
            try
            {
                if (id != null)
                {
                    var data = _DbContext.AdminMaster.Find(id);
                    if (data != null)
                    {
                        _DbContext.AdminMaster.Remove(data);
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
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("EditAdmin")]
        public async Task<IActionResult> EditAdmin(AdminMaster Model)
        {
            try
            {
                var data = await _DbContext.AdminMaster.Where(o => o.UserName == Model.UserName && o.Id != Model.Id).FirstOrDefaultAsync();
                if (data == null)
                {
                    data = _DbContext.AdminMaster.Find(Model.Id);
                    data.UserName = Model.UserName;
                    data.FullName = Model.FullName;
                    data.ContactNo = Model.ContactNo;
                    data.Email = Model.Email;
                    data.Password = Model.Password;
                    data.Type = Model.Type;
                    _DbContext.AdminMaster.Update(data);
                    await _DbContext.SaveChangesAsync();
                    return Ok("Saved");
                }
                else
                {
                    return Ok("Already Exists");
                }

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("DetailAdmin/{id}")]
        public async Task<IActionResult> DetailAdmin(int? id)
        {
            try
            {
                if (id != null)
                {
                    var data = await _DbContext.AdminMaster.FindAsync(id);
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
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPost]
        [Route("chnagePassword")]
        public async Task<IActionResult> chnagePassword(AdminMaster Model)
        {
            EncryptStringSample ecs = new EncryptStringSample();
            try
            {
                var passwd = ecs.Encrypt(Model.oldPassword);
                var data = await _DbContext.AdminMaster.Where(o => o.Id == Model.Id && o.Password == passwd).FirstOrDefaultAsync();
                if (data != null)
                {
                    data.Password = ecs.Encrypt(Model.Password);
                    _DbContext.AdminMaster.Update(data);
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


        [HttpPost]
        [Route("Authentication")]
        public async Task<IActionResult> Authentication(AdminMaster Model)
        {
            EncryptStringSample ecs = new EncryptStringSample();
            try
            {
                var passwd = ecs.Encrypt(Model.Password);
                var data = await _DbContext.AdminMaster.Where(o => o.UserName == Model.UserName &&
                    o.Password ==   passwd ).Select(o => new
                    {
                        o.Id,
                        o.FullName,
                        o.UserName,
                        o.ContactNo,
                        o.Type
                    }).FirstOrDefaultAsync();
                if (data != null)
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
        [Route("AdminEditProfile/{id}")]
        public async Task<IActionResult> AdminEditProfile(int id, AdminMaster Model)
        {
            try
            {
                
                var Exists = await _DbContext.AdminMaster.Where(o => o.Id != id).ToListAsync();
                if (!Exists.Any(o=> o.UserName== Model.UserName))
                {
                    var data = _DbContext.AdminMaster.Find(id);
                    data.UserName = Model.UserName;
                    data.FullName = Model.FullName;
                    data.ContactNo = Model.ContactNo;
                    data.Email = Model.Email;
                    _DbContext.AdminMaster.Update(data);
                    await _DbContext.SaveChangesAsync();
                    return Ok("Saved");
                }
                else
                {
                    return Ok("Already Exists");
                }

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
