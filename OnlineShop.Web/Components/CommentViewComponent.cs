using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Services.Interfaces;
using OnlineShop.Infra.Data.Context;

namespace OnlineShop.Web.Components
{
    public class CommentViewComponent : ViewComponent
    {
        private readonly EshopDbContext _context;
        private readonly IProductService _productService;

        public CommentViewComponent(EshopDbContext context,IProductService productService)
        {
            _context = context;
            _productService = productService;
        }
        public async Task<IViewComponentResult> InvokeAsync(int productId)
        {
            var data = await _productService.GetProductComments(productId);
            return View(data);
        }
    }
}
