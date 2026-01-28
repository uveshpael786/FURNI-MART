using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Online_Furniture.ApplicationContext;
using Online_Furniture.Models;

namespace Online_Furniture.Controllers.RESTAPI
{
    [Route("RESTAPI/[controller]")]
    [ApiController]
    public class ReviewContController : ControllerBase
    {
        ApplicationDBContext _DbContext;
        public ReviewContController(ApplicationDBContext DbContext)
        {
            _DbContext = DbContext;
        }

        [HttpPost]
        [Route("NewReview")]
        public async Task<IActionResult> NewReview(Review Model)
        {
            try
            {
                _DbContext.Review.Add(Model);
                await _DbContext.SaveChangesAsync();
                return Ok("Saved");
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet]
        [Route("GetReview/{Id}")]
        public async Task<IActionResult> GetReview(int Id)
        {
            try
            {
                var data = await (from A in _DbContext.Review
                                  join B in _DbContext.CustomerMaster on A.CustomerMasterId equals B.Id
                                  select new
                                  {
                                      A.Ratings,
                                      A.Comments,
                                      B.FullName,
                                      A.FurnitureId,
                                      A.EntryDate
                                      
                                  }).Where(o => o.FurnitureId == Id).ToListAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
