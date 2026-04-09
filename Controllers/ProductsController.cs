using Aleck.Data;
using Aleck.Models;
using Microsoft.AspNetCore.Mvc;

namespace Aleck.Controllers
{
    public class ProductsController : Controller
    {
        private AppDbContext _context;
        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        
    }
}
