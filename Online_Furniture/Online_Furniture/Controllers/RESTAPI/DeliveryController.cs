using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Online_Furniture.ApplicationContext;
using Online_Furniture.Models;

namespace Online_Furniture.Controllers.RESTAPI
{
    [Route("RESTAPI/[controller]")]
    [ApiController]
    public class DeliveryController : ControllerBase
    {
        ApplicationDBContext _DbContext;
        public DeliveryController(ApplicationDBContext DbContext)
        {
            _DbContext = DbContext;
        }

        [HttpPost]
        [Route("NewDelivery")]
        public async Task<IActionResult> NewDelivery(LoadDeliveryStock Model)
        {
            try
            {
                _DbContext.LoadDeliveryStock.Add(Model);
                await _DbContext.SaveChangesAsync();
                return Ok("Saved");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("UpdateTrip/{id}")]
        public async Task<IActionResult> UpdateTrip(int? id)
        {
            try
            {
                if(id!=null)
                {
                    var data= _DbContext.LoadDeliveryStock.Find(id);
                    data.EndTrip = System.DateTime.Now;
                    _DbContext.LoadDeliveryStock.Update(data);
                    await _DbContext.SaveChangesAsync();
                    return Ok("Saved");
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

        [HttpPost]
        [Route("OutforDelivery")]
        public async Task<IActionResult> OutforDelivery(ICollection<OutForDelivery> models)
        {
            try
            {
                foreach (var model in models)
                {
                    _DbContext.OutForDelivery.Add(model);
                    await _DbContext.SaveChangesAsync();
                }

                return Ok("Saved");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("GetDelivery")]
        public async Task<IActionResult> GetDelivery()
        {
            try
            {
                var data = await (from A in _DbContext.LoadDeliveryStock
                                  join B in _DbContext.DeliveryBoy on A.DeliveryBoyId equals B.Id
                                  select new
                                  {
                                      A.StartTrip,
                                      B.FullName,
                                      B.VehicleName,
                                      A.Id
                                  }).Where(o=> o.StartTrip.Value.Date == System.DateTime.Today.Date).ToListAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("loadOrderList/{Id}")]
        public async Task<IActionResult> loadOrderList(int Id)
        {
            try
            {
                var Data = await (from A in _DbContext.OrderMaster
                                  join B in _DbContext.CustomerMaster on A.CustomerMasterId equals B.Id
                                  join C in _DbContext.OutForDelivery on A.Id equals C.OrderMasterId
                                  select new
                                  {
                                      loadStockId = C.Id,
                                      C.LoadDeliveryStockId,
                                      B.FullName,
                                      B.ContactNo,
                                      B.Email,
                                      A.Status,
                                      A.Id,
                                      A.PaymentMode,
                                      A.RefNo,
                                      A.OrderDate,
                                      A.NetTotal,
                                      Qty = _DbContext.OrderDetail.Where(od => od.OrderMasterId == A.Id).Sum(s => s.Qty)
                                  }).Where(o => o.LoadDeliveryStockId == Id).ToListAsync();
                return Ok(Data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        [Route("DeleteOrdered/{id}")]
        public async Task<IActionResult> DeleteOrdered(int? id)
        {
            try
            {
                var data =await _DbContext.OutForDelivery.FindAsync(id);
                _DbContext.OutForDelivery.Remove(data);
                await _DbContext.SaveChangesAsync();
                return Ok("Deleted");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("GetDeliveryDetails/{Id}")]
        public async Task<IActionResult> GetDeliveryDetails(int Id)
        {
            try
            {
                var data = await (from A in _DbContext.LoadDeliveryStock
                                  join B in _DbContext.DeliveryBoy on A.DeliveryBoyId equals B.Id
                                  select new
                                  {
                                      A.StartTrip,
                                      B.FullName,
                                      B.VehicleName,
                                      A.Id,
                                      B.VehicleNo,
                                      B.DrivingLiscenseNo
                                  }).Where(o => o.Id == Id).FirstOrDefaultAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("NewDelivered")]
        public async Task<IActionResult> NewDelivered(Delivered Model)
        {
            try
            {
                byte[] imgBase64 = Convert.FromBase64String(Model.Photo);
                var Stream = new MemoryStream(imgBase64);
                var FileName = "IMG" + System.DateTime.Now.ToString("yyyyMMddhhmmss");
                IFormFile IFile = new FormFile(Stream, 0, Stream.Length, FileName, FileName + ".png");

                var ContentRoot = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "DeliveredOrders")).Root + $@"\{FileName + ".png"}";

                using (var strm = new FileStream(ContentRoot, FileMode.Create))
                {
                    await IFile.CopyToAsync(strm);
                }
                Model.Photo = FileName + ".png";

                _DbContext.Delivered.Add(Model);
                await _DbContext.SaveChangesAsync();

                var Data = _DbContext.OrderMaster.Find(Model.OrderMasterId);

                if (Data != null)
                {
                    Data.Status = "Delivered";
					_DbContext.OrderMaster.Update(Data);
					_DbContext.SaveChanges();
				}
                return Ok("Saved");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("DeliveredDetails")]
        public async Task<IActionResult> DeliveredDetails()
        {
            try
            {
                var Data = await (from A in _DbContext.OrderMaster
                                  join B in _DbContext.CustomerMaster on A.CustomerMasterId equals B.Id
                                  join C in _DbContext.OutForDelivery on A.Id equals C.OrderMasterId
                                  join D in _DbContext.Delivered on C.LoadDeliveryStockId equals D.LoadDeliveryStockId
                                  join E in _DbContext.LoadDeliveryStock on C.LoadDeliveryStockId equals E.Id
                                  select new
                                  {
                                      D.Photo,
                                      D.DeliveryDate,
                                      loadStockId = C.Id,
                                      C.LoadDeliveryStockId,
                                      B.FullName,
                                      B.ContactNo,
                                      B.Email,
                                      A.Status,
                                      A.Id,
                                      A.PaymentMode,
                                      A.RefNo,
                                      A.OrderDate,
                                      A.NetTotal,
                                      E.DeliveryBoyId,
                                      Dboyname= _DbContext.DeliveryBoy.Where(o=> o.Id == E.DeliveryBoyId).Select(o => o.FullName).FirstOrDefault(),
                                      Qty = _DbContext.OrderDetail.Where(od => od.OrderMasterId == A.Id).Sum(s => s.Qty)
                                  }).ToListAsync();
                return Ok(Data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
