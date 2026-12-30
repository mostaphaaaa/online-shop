using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Application.Encoders;
using OnlineShop.Application.Services.Interfaces;
using OnlineShop.Domain.Models.Products;
using OnlineShop.Domain.ViewModels.Product;
using OnlineShop.Infra.Data.Context;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
namespace OnlineShop.Web.Controllers
{
    public class ProductController : Controller
    {
        IProductService _productService;
        private readonly EshopDbContext context;

        public ProductController(IProductService productService, EshopDbContext context)
        {
            _productService = productService;
            this.context = context;
        }
        public async Task<PartialViewResult> ShortDescProduct(int id)
        {
            var product = await _productService.GetProductForShortDescById(id);
            return PartialView(product);
        }

        [Route("Product/{slug}")]
        public async Task<IActionResult> ShowProduct(string slug)
        {
            var product = await _productService.GetProductBySlug(slug);
            if (product == null)
                return NotFound();

            ViewBag.ProductRatings = await _productService.GetProductRatingAsync(product.Id);


            return View(product);
        }

        [Route("p/{id}")]
        public async Task<IActionResult> ShortLinkRedirect(int id)
        {
            var slug = await _productService.GetSlugProduct(id);
            var encodeSlug = UrlEncoder.Encode(slug);
            return RedirectPermanent($"/Product/{encodeSlug}");
        }
        public IActionResult Index()
        {
            return View();
        }

        [Authorize]
        [Route("AddComment/{id}")]
        public async Task<IActionResult> AddComment(int id)
        {
            var product = await _productService.GetProductForProductPage(id);
            if (product == null)
            {
                return NotFound();
            }
            ViewBag.Product = product;
            ViewBag.Criteria = context.Comment_Criterias
                .Where(c => c.IsActive)
                .OrderBy(c => c.DisplayOrder)
                .ToList();

            var model = new CreateCommentViewModel()
            {
                ProductId = product.Id
            };

            return View(model);
        }


        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        [Route("AddComment/{id}")]
        public async Task<IActionResult> AddComment([Bind(Prefix = "")] CreateCommentViewModel comment
            , int Quality, int Innovation, int EaseOfUse, int Design, int Features, int BuyValue)
        {
            //var keys = Request.Form.Keys;
            //foreach(var key in keys)
            //{
            //    var value = Request.Form[key];
            //}

            if (!ModelState.IsValid)
            {
                var product = await _productService.GetProductForProductPage(comment.ProductId);
                ViewBag.Product = product;
                return View(comment);
            }


            int currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString());

            string advantages = Request.Form["comment[advantages][]"];
            string disadvantages = Request.Form["comment[disadvantages][]"];



            await _productService.CreateProductCommentAsync(Quality, Innovation, EaseOfUse, Design, Features, BuyValue
                , comment, currentUserId, advantages, disadvantages);


            return RedirectToAction(nameof(ShortLinkRedirect), new { id = comment.ProductId });
        }

        [Authorize]
        public async Task<IActionResult> VoteComment(int id, bool vote)
        {
            int currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString());


            await _productService.CommentVote(id, currentUserId, vote);

            var data = await _productService.GetCommentVotesById(id);

            ViewBag.Vote = vote;
            return PartialView("_AddVoteComment", data);
        }
    }
}
