using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Online_Furniture.ApplicationContext;
using Online_Furniture.Models;

namespace Online_Furniture.Controllers.RESTAPI
{
    [Route("RESTAPI/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        ApplicationDBContext _DBContext;
        public CategoriesController(ApplicationDBContext DBContext)
        {
            _DBContext = DBContext;
        }

        [HttpPost]
        [Route("NewCategory")]
        public async Task<IActionResult> NewCategory(Category Model)
        {
            try
            {
                if (Model != null)
                {
                    var Data = _DBContext.Categories.Where(o => o.Name == Model.Name).FirstOrDefault();
                    if (Data == null)
                    {
                        _DBContext.Categories.Add(Model);
                        await _DBContext.SaveChangesAsync();
                        return Ok("Save");
                    }
                    else
                    {
                        return Ok("Exists");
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
        [Route("GetCategory")]
        public async Task<IActionResult> GetCategory()
        {
            try
            {
                var data = await _DBContext.Categories.ToListAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("detailCategory/{id}")]
        public async Task<IActionResult> detailCategory(int? id)
        {
            try
            {
                if (id != null)
                {
                    var data = await _DBContext.Categories.FindAsync(id);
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
        [Route("deleteCategory/{id}")]
        public async Task<IActionResult> deleteCategory(int? id)
        {
            try
            {
                if (id != null)
                {
                    var data = _DBContext.Categories.Find(id);
                    if (data != null)
                    {
                        _DBContext.Categories.Remove(data);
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
        [Route("editCategory")]
        public async Task<IActionResult> editCategory(Category Model)
        {
            try
            {
                var data = await _DBContext.Categories.Where(o => o.Name == Model.Name && o.Id != Model.Id).FirstOrDefaultAsync();
                if (data == null)
                {
                    data = _DBContext.Categories.Find(Model.Id);
                    data.Name = Model.Name;
                    _DBContext.Categories.Update(data);
                    await _DBContext.SaveChangesAsync();
                    return Ok("Updated Successfully!");
                }
                else
                {
                    return BadRequest("Already Exists");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}

