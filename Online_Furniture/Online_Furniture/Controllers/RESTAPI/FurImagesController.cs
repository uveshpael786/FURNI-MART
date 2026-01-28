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
    public class FurImagesController : ControllerBase
    {
        ApplicationDBContext _DbContext;
        public FurImagesController(ApplicationDBContext DbContext)
        {
            _DbContext = DbContext;
        }

        [HttpPost]
        [Route("UploadImages")]
        public async Task<IActionResult> UploadImages(FurnitureImages Model)
        {
            byte[] imgBase64 = Convert.FromBase64String(Model.FurPhoto);
            var Stream = new MemoryStream(imgBase64);
            var FileName = "IMG" + System.DateTime.Now.ToString("yyyyMMddhhmmss");
            IFormFile IFile = new FormFile(Stream, 0, Stream.Length, FileName, FileName + ".png");

            var ContentRoot = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Furniture")).Root + $@"\{FileName + ".png"}";

            using (var strm = new FileStream(ContentRoot, FileMode.Create))
            {
                await IFile.CopyToAsync(strm);
            }
            Model.FurPhoto = FileName;

            _DbContext.FurnitureImages.Add(Model);
            await _DbContext.SaveChangesAsync();
            return Ok("Save");
        }

        [HttpGet]
        [Route("GetImages/{Id}")]
        public async Task<IActionResult> GetImages(int Id)
        {
            try
            {
                var data = await _DbContext.FurnitureImages.Where(o=> o.FurnitureId == Id).ToListAsync();
                if(data!= null)
                {
                    return Ok(data);
                }
                else
                {
                    return NotFound("No images found");
                }
            }
            catch(Exception ex) 
            {
                return BadRequest(ex.Message);
            }
            
        }

        [HttpDelete]
        [Route("DeleteImages/{id}")]
        public async Task<IActionResult> DeleteImages(int? id)
        {
            try 
            {
                if(id != null)
                {
                    var data = _DbContext.FurnitureImages.Find(id);
                    if(data!=null)
                    {
                        _DbContext.FurnitureImages.Remove(data);
                        await _DbContext.SaveChangesAsync();
                        return Ok("Deleted successfully!");
                    }
                    else
                    {
                        return NotFound("No such image");
                    }
                }
                else
                {
                    return NotFound("id is missing!");
                }
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
