using Microsoft.AspNetCore.Mvc;

namespace Online_Furniture.Controllers
{
	public class UserController : Controller
	{
		public IActionResult Index()
		{
			return View();
		}
		public IActionResult SignUp()
		{
			return View();
		}
		public IActionResult Products()
		{
			return View();
		}

        public IActionResult Details(int? Id)
        {
			if (Id == null)
			{
				return RedirectToAction("Products");
            }
			else
			{
				ViewBag.FurnitureId = Id;
                return View();
            }
        }

		public IActionResult Cart()
		{
			return View();
		}

        public IActionResult orders()
        {
            return View();
        }
        public IActionResult OrderDetails(int? Id)
        {
            if (Id == null)
            {
                return RedirectToAction("Products");
            }
            else
            {
                ViewBag.OrderMasterId = Id;
                return View();
            }
        }
        public IActionResult EditUserProfile()
        {
            return View();
        }

        public IActionResult printReceipt(int? Id)
        {
            if (Id == null)
            {
                return RedirectToAction("OrderDetails");
            }
            else
            {
                ViewBag.OrderMasterId = Id;
                return View();
            }
        }

		public IActionResult AboutUs()
		{
			return View();
		}
		public IActionResult ContactUs()
		{
			return View();
		}
	}
}
