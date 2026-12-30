using OnlineShop.Domain.Models.Products;
using OnlineShop.Domain.ViewModels.Product;
using OnlineShop.Domain.ViewModels.Product.Ratings;
using System;
using System.Collections.Generic;
using System.Text;

namespace OnlineShop.Application.Services.Interfaces
{
    public interface IProductService
    {
        Task<AdminFilterProductViewModel> FilterProductsAsync(AdminFilterProductViewModel filter);
        Task CreateProductAsync(AdminCreateProductViewModel model);
        Task<AdminEditProductViewModel> GetProductForEditAsync(int productId);

        Task DeleteImageGallery(int galleryId);
        Task<IEnumerable<ProductTag>> GetTagsAsync(string query);

        Task EditProductAsync(AdminEditProductViewModel model);
        Task<string> GetSlugProduct(int productId);
        Task<string?> GetProductTitleAsync(int productId);

        Task<IEnumerable<Product>> GetTopProductsForShowAsync();
        Task<IEnumerable<Product>> GetProductsByCategorySlug(string slug);
        Task<IEnumerable<Product>> GetProductsByGroupId(int groupId);
        Task<Product> GetProductForShortDescById(int productId);
        Task SoftDeleteProduct(int productId);
        Task<Product> GetProductForProductPage(int productId);
        Task<Product>GetProductBySlug(string slug);
        Task<bool> IsExistSlugAsync(string slug);

        Task CreateProductCommentAsync(int Quality, int Innovation, int EaseOfUse, int Design, int Features, int BuyValue, CreateCommentViewModel comment, int currentUserId,string? advantages,string? disadvantages);
        Task<IEnumerable<ProductComment>> GetProductComments(int productId);

        Task CommentVote(int commentId, int userId, bool vote);

        
        Task<IEnumerable<CommentVote>> GetCommentVotesById(int commentId);
        Task<ProductRatingViewModel> GetProductRatingAsync(int productId);
        Task SaveChanges();
    }
}
