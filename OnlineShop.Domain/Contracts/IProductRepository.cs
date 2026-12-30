using OnlineShop.Domain.Models.Products;
using OnlineShop.Domain.ViewModels.Product;
using OnlineShop.Domain.ViewModels.Product.Ratings;
using System;
using System.Collections.Generic;
using System.Text;

namespace OnlineShop.Domain.Contracts
{
    public interface IProductRepository:IGenericRepository<Product>
    {
        Task<IQueryable<Product>> FilterAsync();
        Task<bool> IsExistAsync(int productId);
        Task<string> GetSlugProduct(int productId);
        Task AddProductGalleryAsync(ProductGallery productGallery);

        Task AddProductTagsAsync(int productId, List<ProductTagViewModel> list);
        Task<Product> GetProductForEditInAdminAsync(int productId);
        Task<Product> GetProductForShortDescByIdAsync(int productId);
        Task<Product> GetProductForProductPage(int productId);
        Task<Product> GetProductBySlugAsync(string slug);
        Task<IEnumerable<Product>> GetProductsByCategoryId(int categoryId);
        Task<IEnumerable<ProductTag>> GetAllTagsAsync(string query);

        Task<IEnumerable<ProductGallery>> GetProductGalleriesAsync(int productId);

        Task DeleteProductGalleryAsync(ProductGallery gallery);
        Task<ProductGallery> GetProductGalleryById(int galleryId);

        Task AddProductGalleryAsync(int productId,string imageName);

        Task DeleteAllProductTagsAsunc(int productId);

        Task <IQueryable<Product>> GetTopProductsForShowAsync();
        Task<bool> IsExistSlugAsync(string slug);

        Task AddProductCommentAsync(ProductComment productComment);
        Task AddCommentEvaluationAsync(Comment_Evaluation comment_Evaluation);
        Task<IEnumerable<ProductComment>> GetProductCommentsAsync(int productId);
        Task CommentVoteAsync(int id, int userId, bool vote,int currentUserId);

        Task <IEnumerable<CommentVote>> GetCommentVotesByIdAsync(int id);
        Task AddCommentCriteriaAsync(Comment_Criteria_Rating rating1,
            Comment_Criteria_Rating rating2,
            Comment_Criteria_Rating rating3,
            Comment_Criteria_Rating rating4,
            Comment_Criteria_Rating rating5,
            Comment_Criteria_Rating rating6
            );

        Task<int> CommentsCountAsync(int productId);
        Task <List<CriteriaViewModel>> GetCriteriaRatingsAsync(int productId);
    }
}
