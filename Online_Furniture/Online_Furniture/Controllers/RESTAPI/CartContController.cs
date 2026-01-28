using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Online_Furniture.ApplicationContext;
using Online_Furniture.Models;

namespace Online_Furniture.Controllers.RESTAPI
{
	[Route("RESTAPI/[controller]")]
	[ApiController]
	public class CartContController : ControllerBase
	{
		ApplicationDBContext _DbContext;
		public CartContController(ApplicationDBContext DbContext)
		{
			_DbContext = DbContext;
		}

		[HttpPost]
		[Route("NewCart")]
		public async Task<IActionResult> NewCart(Cart Model)
		{
			try
			{
				var data = _DbContext.Cart.Where(o => o.FurnitureId == Model.FurnitureId && o.CustomerMasterId == Model.CustomerMasterId).FirstOrDefault();

				if (data == null)
				{
                    _DbContext.Cart.Add(Model);
                    await _DbContext.SaveChangesAsync();
                }
				else
				{
					data.Qty = (data.Qty + Model.Qty);
					_DbContext.Cart.Update(data);
                    await _DbContext.SaveChangesAsync();
                }
				
				return Ok("Saved");
			}
			catch(Exception ex)
			{
				return BadRequest(ex.Message);
			}
		}

        [HttpPost]
        [Route("updateCart")]
        public async Task<IActionResult> updateCart(Cart Model)
        {
            try
            {
                var data = _DbContext.Cart.Find(Model.Id);
                if (data != null)
                {
                    data.Qty = Model.Qty;
					_DbContext.Cart.Update(data);
                    await _DbContext.SaveChangesAsync();
                }

                return Ok("Saved");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        [Route("deleteCart/{id}")]
        public async Task<IActionResult> deleteCart(int? id)
        {
            try
            {
                if (id != null)
                {
                    var data = _DbContext.Cart.Find(id);
                    if (data != null)
                    {
                        _DbContext.Cart.Remove(data);
                        await _DbContext.SaveChangesAsync();
                        return Ok("Deleted");
                    }
                    else
                    {
                        return NotFound("No such data");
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
		[Route("cartList/{Id}")]
		public async Task<IActionResult> cartList(int Id)
		{
			try
			{
				var Data = await (from A in _DbContext.Cart
							join B in _DbContext.Furnitures on A.FurnitureId equals B.Id
							select new
							{
								A.Id,
								B.Name,
								A.Qty,
								B.Price,
								B.Discount,
								A.CustomerMasterId,
								B.GST,
								Photo = (_DbContext.FurnitureImages.Where(o=> o.FurnitureId == B.Id)
																	.DefaultIfEmpty()
																    .Select(o=> (o != null ? o.FurPhoto : "No-Image-Placeholder.png")))
																    .FirstOrDefault()
							}).Where(o=> o.CustomerMasterId == Id).ToListAsync();

				return Ok(Data);
			}
			catch (Exception ex)
			{
				return BadRequest(ex.Message);
			}
		}
	}
}
