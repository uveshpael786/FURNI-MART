using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Online_Furniture.ApplicationContext;
using Online_Furniture.Models;

namespace Online_Furniture.Controllers.RESTAPI
{
    [Route("RESTAPI/[controller]")]
    [ApiController]
    public class PurchPaymentController : ControllerBase
    {
        ApplicationDBContext _DbContext;
        public PurchPaymentController(ApplicationDBContext DbContext)
        {
            _DbContext = DbContext;
        }

        [HttpPost]
        [Route("NewPurchPayment")]
        public async Task<IActionResult> NewPurchPayment(PurchasePayment Model)
        {
            try
            {
                if (Model != null)
                {
                    _DbContext.PurchasePayment.Add(Model);
                    await _DbContext.SaveChangesAsync();
                    return Ok("Saved successfully!");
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

        [HttpPost]
        [Route("EditPurchPayment")]
        public async Task<IActionResult> EditPurchPayment(PurchasePayment Model)
        {
            try
            {
                var data = _DbContext.PurchasePayment.Find(Model.Id);
                data.PurchaseMasterId = Model.PurchaseMasterId;
                data.Amount = Model.Amount;
                data.PaymentMode = Model.PaymentMode;
                data.RefNo = Model.RefNo;
                data.PaymentDate = Model.PaymentDate;
                _DbContext.PurchasePayment.Update(data);
                await _DbContext.SaveChangesAsync();
                return Ok("Updated successfully!");

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        [Route("DeletePurchPayment/{id}")]
        public async Task<IActionResult> DeletePurchPayment(int? id)
        {
            try
            {
                if (id != null)
                {
                    var data = _DbContext.PurchasePayment.Find(id);
                    if (data != null)
                    {
                        _DbContext.PurchasePayment.Remove(data);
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

        [HttpGet]
        [Route("GetPurchPayment")]
        public async Task<IActionResult> GetPurchPayment()
        {
            try
            {
                var data = await (from A in _DbContext.PurchasePayment
                                  join B in _DbContext.PurchaseMaster on A.PurchaseMasterId equals B.Id
                                  join C in _DbContext.Vendor on B.VendorId equals C.Id
                                  select new
                                  {
                                      A.Id,
                                      A.PurchaseMasterId,
                                      B.VendorId,
                                      C.BusinessName,
                                      A.Amount,
                                      A.PaymentMode,
                                      A.RefNo,
                                      A.PaymentDate
                                  }
                    ).ToListAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("DetailPurchPayment/{id}")]
        public async Task<IActionResult> DetailPurchPayment(int? id)
        {
            try
            {
                if (id != null)
                {
                    var data = _DbContext.PurchasePayment.Find(id);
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
        [Route("GetPurchasePaymentReport")]
        public async Task<IActionResult> GetPurchasePaymentReport(Param model)
        {
            try
            {
                var data = await (from A in _DbContext.PurchaseMaster
                                  join B in _DbContext.Vendor on A.VendorId equals B.Id
                                  join C in _DbContext.PurchasePayment on A.Id equals C.PurchaseMasterId
                                  select new
                                  {
                                      PaymentId=C.Id,
                                      C.Amount,
                                      C.PaymentMode,
                                      C.RefNo,
                                      C.PaymentDate,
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
                                  }).Where(o => o.PaymentDate.Date >= model.dtFrom.Date && o.PaymentDate.Date <= model.dtTo.Date).ToListAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
