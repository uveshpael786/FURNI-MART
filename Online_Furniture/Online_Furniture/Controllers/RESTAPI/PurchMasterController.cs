using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Online_Furniture.ApplicationContext;
using Online_Furniture.Models;

namespace Online_Furniture.Controllers.RESTAPI
{
    [Route("RESTAPI/[controller]")]
    [ApiController]
    public class PurchMasterController : ControllerBase
    {
        ApplicationDBContext _DbContext;
        public PurchMasterController(ApplicationDBContext DbContext)
        {
            _DbContext = DbContext;
        }

        [HttpPost]
        [Route("NewPurchase")]
        public async Task<IActionResult> NewPurchase(PurchaseMaster Model)
        {
            try
            {
                if (Model != null)
                {
                    var data = await _DbContext.PurchaseMaster.Where(o => o.BillNo == Model.BillNo).FirstOrDefaultAsync();
                    if(data == null)
                    {
                        _DbContext.PurchaseMaster.Add(Model);
                        await _DbContext.SaveChangesAsync();
                        return Ok("Saved");
                    }
                    else
                    {
                        return Ok("Already Exists!");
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
        [Route("GetPurchase")]
        public async Task<IActionResult> GetPurchase()
        {
            try
            {
                var data = await (from A in _DbContext.PurchaseMaster
                                  join B in _DbContext.Vendor on A.VendorId equals B.Id
                                  select new
                                  {
                                      A.Id,
                                      A.VendorId,
                                      B.BusinessName,
                                      A.BillNo,
                                      A.GrossAmt,
                                      A.GstAmt,
                                      A.BillDate,
                                      A.Remarks,
                                      A.GstType,
                                      Total = (A.GrossAmt + A.GstAmt),
                                      Dues = ((A.GrossAmt + A.GstAmt) - (_DbContext.PurchasePayment.DefaultIfEmpty().Where(o=> o.PurchaseMasterId == A.Id)).Sum(o=> (o != null ? o.Amount : 0)))
                                  }).ToListAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        
        [HttpDelete]
        [Route("DeletePurchase/{id}")]
        public async Task<IActionResult> DeletePurchase(int? id)
        {
            try
            {
                if (id != null)
                {
                    var data = _DbContext.PurchaseMaster.Find(id);
                    if (data != null)
                    {
                        _DbContext.PurchaseMaster.Remove(data);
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
        [Route("EditPurchase")]
        public async Task<IActionResult> EditPurchase(PurchaseMaster Model)
        {
            try
            {
                var data = await _DbContext.PurchaseMaster.Where(o => o.BillNo == Model.BillNo && o.Id != Model.Id).FirstOrDefaultAsync();
                if (data == null)
                {
                    data = _DbContext.PurchaseMaster.Find(Model.Id);
                    data.VendorId = Model.VendorId;
                    data.BillNo = Model.BillNo;
                    data.GrossAmt = Model.GrossAmt;
                    data.GstAmt = Model.GstAmt;
                    data.BillDate = Model.BillDate;
                    data.Remarks = Model.Remarks;
                    data.GstType = Model.GstType;
                    _DbContext.PurchaseMaster.Update(data);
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

        [HttpGet]
        [Route("DetailPurchase/{id}")]
        public async Task<IActionResult> DetailPurchase(int? id)
        {
            try
            {
                if (id != null)
                {
                    var data = await _DbContext.PurchaseMaster.FindAsync(id);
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
        [Route("GetPurchaseReport")]
        public async Task<IActionResult> GetPurchaseReport(Param model)
        {
            try
            {
                var data = await (from A in _DbContext.PurchaseMaster
                                  join B in _DbContext.Vendor on A.VendorId equals B.Id
                                  select new
                                  {
                                      A.Id,
                                      A.VendorId,
                                      B.BusinessName,
                                      A.BillNo,
                                      A.GrossAmt,
                                      A.GstAmt,
                                      A.BillDate,
                                      A.Remarks,
                                      A.GstType,
                                      Total = (A.GrossAmt + A.GstAmt),
                                      Dues = ((A.GrossAmt + A.GstAmt) - (_DbContext.PurchasePayment.DefaultIfEmpty().Where(o => o.PurchaseMasterId == A.Id)).Sum(o => (o != null ? o.Amount : 0)))
                                  }).Where(o=> o.BillDate.Date >= model.dtFrom.Date && o.BillDate.Date <= model.dtTo.Date).ToListAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
