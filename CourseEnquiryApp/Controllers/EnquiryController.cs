using CourseEnquiryApp.Data;
using CourseEnquiryApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace CourseEnquiryApp.Controllers
{
    public class EnquiryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EnquiryController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Enquiry enquiry)
        {
            if (ModelState.IsValid)
            {
                _context.Enquiries.Add(enquiry);
                _context.SaveChanges();
                return RedirectToAction("Success");
            }
            return View(enquiry);
        }

        public IActionResult Success()
        {
            return View();
        }
    }
}