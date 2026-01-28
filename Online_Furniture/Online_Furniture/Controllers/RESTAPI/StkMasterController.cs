using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Online_Furniture.ApplicationContext;
using Online_Furniture.Models;

namespace Online_Furniture.Controllers.RESTAPI
{
    [Route("RESTAPI/[controller]")]
    [ApiController]
    public class StkMasterController : ControllerBase
    {
        ApplicationDBContext _DbContext;
        public StkMasterController(ApplicationDBContext DbContext)
        {
            _DbContext = DbContext;
        }

        [HttpPost]
        [Route("NewStock")]
        public async Task<IActionResult> NewStock(StockMaster Model)
        {
            try
            {
                if (Model != null)
                {
                    _DbContext.StockMaster.Add(Model);
                    await _DbContext.SaveChangesAsync();
                    return Ok("Saved");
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
        [Route("EditStock")]
        public async Task<IActionResult> EditStock(StockMaster Model)
        {
            try
            {
                var data = await _DbContext.StockMaster.FindAsync(Model.Id);

                data.FurnitureId = Model.FurnitureId;
                data.Qty = Model.Qty;
                data.CostPrice = Model.CostPrice;
                data.SalePrice = Model.SalePrice;
                data.InwardDate = Model.InwardDate;
                _DbContext.StockMaster.Update(data);
                await _DbContext.SaveChangesAsync();
                return Ok("Saved");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        [Route("DeleteStock/{id}")]
        public async Task<IActionResult> DeleteStock(int? id)
        {
            try
            {
                if (id != null)
                {
                    var data = _DbContext.StockMaster.Find(id);
                    if (data != null)
                    {
                        _DbContext.StockMaster.Remove(data);
                        await _DbContext.SaveChangesAsync();
                        return Ok("Deleted successfully!");
                    }
                    else
                    {
                        return Ok("No such data");
                    }
                }
                else
                {
                    return Ok("id is missing");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet]
        [Route("GetRetainStock")]
        public async Task<IActionResult> GetRetainStock()
        {
            try
            {
                var data = await (from A in _DbContext.Furnitures
                                  join B in _DbContext.Categories on A.CategoryId equals B.Id
                                  select new
                                  {
                                      A.Name,
                                      CategoryName = B.Name,
                                      inward = _DbContext.StockMaster.Where(o=> o.FurnitureId == A.Id).DefaultIfEmpty().Sum(o=> (o != null ? o.Qty : 0)),
                                      sale = _DbContext.OrderDetail.Where(o => o.FurnitureId == A.Id).DefaultIfEmpty().Sum(o => (o != null ? o.Qty : 0)),
                                      A.Material,
                                      A.Price,
                                      A.Discount,
                                      A.Dimension,
                                      A.GST,
                                      A.Color,
                                      A.HSNCode
                                  })
                                  .Select(o=> new
                                  {
                                      o.Name,
                                      o.CategoryName,
                                      o.inward,
                                      o.sale,
                                      remain = (o.inward - o.sale),
                                      o.Material,
                                      o.Price,
                                      o.Discount,
                                      o.Dimension,
                                      o.GST,
                                      o.Color,
                                      o.HSNCode
                                  }).ToListAsync();

                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet]
        [Route("GetStock/{Id}")]
        public async Task<IActionResult> GetStock(int Id)
        {
            try
            {
                var data = await (from A in _DbContext.StockMaster
                                  join B in _DbContext.Furnitures on A.FurnitureId equals B.Id
                                  select new
                                  {
                                      A.Id,
                                      A.FurnitureId,
                                      B.Name,
                                      A.Qty,
                                      A.CostPrice,
                                      A.SalePrice,
                                      A.InwardDate,
                                      B.Material,
                                      B.HSNCode,
                                      B.Color,
                                      B.Dimension,
                                      A.PurchaseMasterId,
                                      StockValue = (A.Qty * A.CostPrice)
                                  }).Where(o => o.PurchaseMasterId == Id).ToListAsync();

                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("DetailStock/{id}")]
        public async Task<IActionResult> DetailStock(int? id)
        {
            try
            {
                if (id != null)
                {
                    var data = _DbContext.StockMaster.Find(id);
                    if (data != null)
                    {
                        return Ok(data);
                    }
                    else
                    {
                        return Ok("No such data");
                    }
                }
                else
                {
                    return Ok("id is missing");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("InwardList")]
        public async Task<IActionResult> InwardList()
        {
            try
            {
                var data = await (from A in _DbContext.StockMaster
                                  join B in _DbContext.PurchaseMaster on A.PurchaseMasterId equals B.Id
                                  join C in _DbContext.Vendor on B.VendorId equals C.Id
                                  join D in _DbContext.Furnitures on A.FurnitureId equals D.Id
                                  select new
                                  {
                                      A.Id,
                                      A.PurchaseMasterId,
                                      A.Qty,
                                      B.BillNo,
                                      B.VendorId,
                                      C.BusinessName,
                                      C.Salesman,
                                      Furniture = D.Name,
                                      D.Material,
                                      A.CostPrice,
                                      A.SalePrice,
                                      StockValue = (A.Qty * A.CostPrice),
                                      A.InwardDate
                                  }).ToListAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPost]
        [Route("InwardStockReport")]
        public async Task<IActionResult> InwardStockReport(Param model)
        {
            try
            {
                var data = await (from A in _DbContext.StockMaster
                                  join B in _DbContext.PurchaseMaster on A.PurchaseMasterId equals B.Id
                                  join C in _DbContext.Vendor on B.VendorId equals C.Id
                                  join D in _DbContext.Furnitures on A.FurnitureId equals D.Id
                                  select new
                                  {
                                      A.Id,
                                      A.PurchaseMasterId,
                                      A.Qty,
                                      B.BillNo,
                                      B.VendorId,
                                      C.BusinessName,
                                      C.Salesman,
                                      Furniture = D.Name,
                                      D.Material,
                                      A.CostPrice,
                                      A.SalePrice,
                                      StockValue = (A.Qty * A.CostPrice),
                                      A.InwardDate
                                  }).Where(o => o.InwardDate.Date >= model.dtFrom.Date && o.InwardDate.Date <= model.dtTo.Date).ToListAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}



