using Microsoft.AspNetCore.Mvc;
using Online_Furniture.Tools;

namespace Online_Furniture.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
           
            return View();
        }

        public IActionResult Categories()
        {
            EncryptStringSample ecs = new EncryptStringSample();
            ViewBag.passwd = ecs.Encrypt("123456");
            return View();
        }

        public IActionResult Furnitures()
        {
            return View();
        }

        public IActionResult UploadImages(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("Furnitures");
            }
            else
            {
                ViewBag.FurnitureId = id;
                return View();
            }
        }
        public IActionResult Vend()
        {
            return View();
        }
        public IActionResult Purchase()
        {
            ViewBag.currentDate = System.DateTime.Today.Date.ToString("yyyy-MM-dd");
            return View();
        }
        public IActionResult Admin()
        {
            return View();
        }
        public IActionResult StockEntry(int? id)
        {
            if(id ==null)
            {
                return RedirectToAction("Purchase");
            }
            else
            {
                ViewBag.PurchaseMasterId = id;
                return View();
            }
        }
        public IActionResult InwardList()
        {
            return View();
        }
        public IActionResult DeliveryBoy()
        {
            ViewBag.currentDate = System.DateTime.Today.Date.ToString("yyyy-MM-dd");
            return View();
        }

        public IActionResult NewOrders()
        {
            return View();
        }
        public IActionResult NewOrdersDetails(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("NewOrders");
            }
            else
            {
                ViewBag.OrderMasterId = id;
                return View();
            }
        }
        public IActionResult Authentication()
        {
            return View();
        }

        public IActionResult printReceipt(int? id)
        {
            try
            {
                if (id == null)
                {
                    return BadRequest();
                }
                else
                {
                    ViewBag.OrderMasterId = id;
                    return View();
                }
            }
            catch (Exception exp)
            {
                return BadRequest(exp.Message);
            }
        }
        public IActionResult Delivery()
        {
            return View();
        }

        public IActionResult DeliveryDetail(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }
            else
            {
                ViewBag.Id = id;
                return View();
            }
        }

        public IActionResult DeliveredDetails()
        {
            return View();
        }

        public IActionResult PurchaseReport()
        {
            return View();
        }

        public IActionResult PurchasePaymentReport()
        {
            return View();
        }
        public IActionResult ProductSaleReport()
        {
            return View();
        }
        public IActionResult OrderReport()
        {
            return View();
        }

        public IActionResult InwardStockReport()
        {
            return View();
        }

        public IActionResult RemainingStock()
        {
            return View();
        }

    }
}
