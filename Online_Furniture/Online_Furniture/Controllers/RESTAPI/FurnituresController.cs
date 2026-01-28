using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Online_Furniture.ApplicationContext;
using Online_Furniture.Models;

namespace Online_Furniture.Controllers.RESTAPI
{ 
    [Route("RESTAPI/[controller]")]
    [ApiController]
    public class FurnituresController : ControllerBase
    {
        ApplicationDBContext _DBContext;
        public FurnituresController(ApplicationDBContext DBContext)
        {
            _DBContext = DBContext;
        }

        [HttpPost]
        [Route("NewFurniture")]
        public async Task<IActionResult> NewFurniture(Furniture Model)
        {
            try
            {
                if (Model != null)
                {
                    var Data = _DBContext.Furnitures.Where(o => o.Name == Model.Name).FirstOrDefault();
                    if (Data == null)
                    {
                        _DBContext.Furnitures.Add(Model);
                        await _DBContext.SaveChangesAsync();
                        return Ok("Saved");
                    }
                    else
                    {
                        return Ok("Already Exists");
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
        [Route("GetFurniture")]
        public async Task<IActionResult> GetFurniture()
        {
            try
            {
                var data = await (from A in _DBContext.Furnitures 
                                  join B in _DBContext.Categories on A.CategoryId equals B.Id
                                  select new
                                  {
                                      A.Id,
                                      A.CategoryId,
                                      CategoryName = B.Name,
                                      A.Material,
                                      A.Color,
                                      A.Dimension,
                                      A.Price,
                                      A.GST,
                                      A.HSNCode,
                                      A.Discount,
                                      A.Name,
                                      A.Description,
                                      images = _DBContext.FurnitureImages.Where(o=> o.FurnitureId == A.Id).Select(o=> o.FurPhoto).ToList()
                                  }).ToListAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("detailFurniture/{id}")]
        public async Task<IActionResult> detailFurniture(int? id)
        {
            try
            {
                if (id != null)
                {
                    var data = await _DBContext.Furnitures.FindAsync(id);
                    if (data != null)
                    {
                        return Ok(data);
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
		[Route("UserFurnitureDetail/{id}")]
		public async Task<IActionResult> UserFurnitureDetail(int? id)
		{
			try
			{
				if (id != null)
				{
                    var data = await _DBContext.Furnitures
                                                .Select(o=> new
                                                {
                                                    o.Id,
                                                    o.Material,
                                                    o.Name,
                                                    o.Price,
                                                    o.GST,
                                                    o.Description,
                                                    o.HSNCode,
                                                    o.Discount,
                                                    o.Dimension,
                                                    o.Color,
                                                    availStock = ((_DBContext.StockMaster.Where(F=> F.FurnitureId == o.Id).DefaultIfEmpty().Sum(S=> (S != null ? S.Qty : 0))) - (_DBContext.OrderDetail.Where(F => F.FurnitureId == o.Id).DefaultIfEmpty().Sum(S => (S != null ? S.Qty : 0))))
                                                }).Where(o => o.Id == id).FirstOrDefaultAsync();
					if (data != null)
					{
						return Ok(data);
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


		[HttpDelete]
        [Route("deleteFurniture/{id}")]
        public async Task<IActionResult> deleteFurniture(int? id)
        {
            try
            {
                if (id != null)
                {
                    var data = _DBContext.Furnitures.Find(id);
                    if (data != null)
                    {
                        _DBContext.Furnitures.Remove(data);
                        await _DBContext.SaveChangesAsync();
                        return Ok("Deleted successfully!");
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

        [HttpPost]
        [Route("editFurniture")]
        public async Task<IActionResult> editFurniture(Furniture Model)
        {
            try
            {
                var data = await _DBContext.Furnitures.Where(o => o.Name == Model.Name && o.Id != Model.Id).FirstOrDefaultAsync();
                if (data == null)
                {
                    data = _DBContext.Furnitures.Find(Model.Id);
                    data.Name = Model.Name;
                    data.CategoryId = Model.CategoryId;
                    data.Color = Model.Color;
                    data.Discount = Model.Discount;
                    data.Dimension = Model.Dimension;
                    data.Material = Model.Material;
                    data.GST = Model.GST;
                    data.HSNCode = Model.HSNCode;
                    data.Price = Model.Price;
                    data.Description = Model.Description;
                    _DBContext.Furnitures.Update(data);
                    await _DBContext.SaveChangesAsync();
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
        [Route("CategoriesFurnitures/{cat}")]
        public async Task<IActionResult> CategoriesFurnitures(string cat)
        {
            try
            {
                var data = await (from A in _DBContext.Furnitures
                                  join B in _DBContext.Categories on A.CategoryId equals B.Id
                                  select new
                                  {
                                      A.Id,
                                      A.CategoryId,
                                      CategoryName = B.Name,
                                      A.Material,
                                      A.Color,
                                      A.Dimension,
                                      A.Price,
                                      A.GST,
                                      A.HSNCode,
                                      A.Discount,
                                      A.Name,
                                      images = _DBContext.FurnitureImages.Where(o => o.FurnitureId == A.Id).Select(o => o.FurPhoto).ToList()
                                  }).Where(o=>o.CategoryName == cat).ToListAsync();
                return Ok(data);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);  
            }
        }
    }
}
