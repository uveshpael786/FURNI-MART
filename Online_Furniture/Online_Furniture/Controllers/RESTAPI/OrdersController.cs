using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Online_Furniture.ApplicationContext;
using Online_Furniture.Models;

namespace Online_Furniture.Controllers.RESTAPI
{
    [Route("RESTAPI/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        ApplicationDBContext _DbContext;
        public OrdersController(ApplicationDBContext DbContext)
        {
            _DbContext = DbContext;
        }


        [HttpPost]
        [Route("confirmOrder")]
        public async Task<IActionResult> confirmOrder(ConfirmOrder model)
        {
            try
            {
                OrderMaster OM = new OrderMaster()
                {
                    CustomerMasterId = model.CustomerMasterId,
                    Gst = Convert.ToDouble(model.GST),
                    NetTotal = Convert.ToDouble(model.NetTotal),
                    Total = Convert.ToDouble(model.Total),
                    PaymentMode = "RazorPay",
                    RefNo = model.PaymentId,
                    OrderDate = System.DateTime.Now,
                    Status = "Confirm"
                };

                _DbContext.OrderMaster.Add(OM);
                await _DbContext.SaveChangesAsync();

                var data = (from A in _DbContext.Cart
                            join B in _DbContext.Furnitures on A.FurnitureId equals B.Id
                            select new
                            {
                                A.CustomerMasterId,
                                A.FurnitureId,
                                B.Price,
                                B.GST,
                                B.Discount,
                                A.Qty
                            }).Where(o => o.CustomerMasterId == model.CustomerMasterId).ToList();

                foreach (var list in data)
                {
                    double discAmt = ((list.Price * list.Discount) / 100);
                    double total = ((list.Price - discAmt) * list.Qty);
                    double gst = ((total * list.GST) / 100);
                    double netAmt = (gst + total);

                    OrderDetail OD = new OrderDetail()
                    {
                        OrderMasterId = _DbContext.OrderMaster.Max(o => o.Id),
                        FurnitureId = list.FurnitureId,
                        Gst = gst,
                        NetAmount = netAmt,
                        Discount = (discAmt * list.Qty),
                        Price = list.Price,
                        Qty = list.Qty
                    };

                    _DbContext.OrderDetail.Add(OD);
                    await _DbContext.SaveChangesAsync();
                }

                await _DbContext.Database.ExecuteSqlRawAsync("Delete From Cart where CustomerMasterId=" + model.CustomerMasterId);

                return Ok("Saved");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }



        [HttpGet]
        [Route("customerOrders/{Id}")]
        public async Task<IActionResult> customerOrders(int Id)
        {
            try
            {
                var Data = await _DbContext.OrderMaster
                                            .Where(o => o.CustomerMasterId == Id)
                                            .Select(o => new
                                            {
                                                o.Status,
												o.Id,
                                                o.PaymentMode,
                                                o.RefNo,
                                                o.OrderDate,
                                                o.NetTotal,
                                                o.Total,
                                                o.Gst,
                                                Qty = _DbContext.OrderDetail.Where(od => od.OrderMasterId == o.Id).Sum(s => s.Qty)
                                            }).ToListAsync();
                return Ok(Data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("CustomerOrdersList")]
        public async Task<IActionResult> CustomerOrdersList()
        {
            try
            {
                var Data = await (from A in _DbContext.OrderMaster
                                  join B in _DbContext.CustomerMaster on A.CustomerMasterId equals B.Id
                                  select new
                                  {
                                      B.FullName,
                                      B.ContactNo,
                                      B.Email,
                                      A.Status,
									  A.Id,
                                      A.PaymentMode,
                                      A.RefNo,
                                      A.OrderDate,
                                      A.NetTotal,
                                      A.Total,
                                      A.Gst,
                                      Qty = _DbContext.OrderDetail.Where(od => od.OrderMasterId == A.Id).Sum(s => s.Qty)
                                  }).ToListAsync();
                return Ok(Data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("NotAllocatedOrderList")]
        public async Task<IActionResult> NotAllocatedOrderList()
        {
            try
            {
                var Data = await (from A in _DbContext.OrderMaster
                                  join B in _DbContext.CustomerMaster on A.CustomerMasterId equals B.Id
                                  select new
                                  {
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
                                  }).Where(o => !(_DbContext.OutForDelivery.Select(s => s.OrderMasterId).Contains(o.Id))).ToListAsync();
                return Ok(Data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("customerOrderDetails/{Id}")]
        public async Task<IActionResult> customerOrderDetails(int Id)
        {
            try
            {
                var Data = await (from A in _DbContext.OrderDetail
                                  join B in _DbContext.Furnitures on A.FurnitureId equals B.Id
                                  select new
                                  {
                                      A.OrderMasterId,
                                      B.Id,
                                      B.Name,
                                      B.Material,
                                      B.Dimension,
                                      A.Price,
                                      A.Discount,
                                      A.Gst,
                                      A.NetAmount,
                                      A.Qty
                                  }).Where(o => o.OrderMasterId == Id).ToListAsync();
                return Ok(Data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet]
        [Route("customerOrderMasterDetails/{Id}")]
        public async Task<IActionResult> customerOrderMasterDetails(int Id)
        {
            try
            {
                var Data = await (from A in _DbContext.OrderMaster
                                  join B in _DbContext.CustomerMaster on A.CustomerMasterId equals B.Id
                                  select new
                                  {
                                      A.Id,
                                      B.FullName,
                                      B.Address,
                                      B.Latitude,
                                      B.Longitude,
                                      B.ContactNo,
                                      B.Email,
                                      B.City,
                                      A.NetTotal,
                                      A.PaymentMode,
                                      A.RefNo,
                                      A.Gst,
                                      A.OrderDate
                                  }).Where(o => o.Id == Id).FirstOrDefaultAsync();
                return Ok(Data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("ProductSaleReport")]
        public async Task<IActionResult> ProductSaleReport(Param model)
        {
            try
            {
                var data = await (from A in _DbContext.OrderMaster
                                  join B in _DbContext.CustomerMaster on A.CustomerMasterId equals B.Id
                                  join C in _DbContext.OrderDetail on A.Id equals C.OrderMasterId
                                  join D in _DbContext.Furnitures on C.FurnitureId equals D.Id
                                  select new
                                  {
                                      B.FullName,
                                      B.ContactNo,
                                      B.Email,
                                      A.Status,
                                     OrderNo= A.Id,
                                      A.PaymentMode,
                                      A.RefNo,
                                      A.OrderDate,
                                      A.NetTotal,
                                      A.Total,
                                      A.Gst,
                                      Qty = _DbContext.OrderDetail.Where(od => od.OrderMasterId == A.Id).Sum(s => s.Qty),
                                      C.Id,
                                     furId= D.Id,
                                      D.Name,
                                      D.Material,
                                      D.Dimension,
                                      C.Price,
                                      C.Discount,
                                      SingleOrderDetailGST=C.Gst,
                                      C.NetAmount,
                                      SingleOrderDetailQty= C.Qty,
                                  }).Where(o => o.OrderDate.Date >= model.dtFrom.Date && o.OrderDate.Date <= model.dtTo.Date).ToListAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("OrderReport")]
        public async Task<IActionResult> OrderReport(Param model)
        {
            try
            {
                var data = await (from A in _DbContext.OrderMaster
                                  join B in _DbContext.CustomerMaster on A.CustomerMasterId equals B.Id
                                  select new
                                  {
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
                                  }).Where(o => o.OrderDate.Date >= model.dtFrom.Date && o.OrderDate.Date <= model.dtTo.Date).ToListAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
