using Microsoft.EntityFrameworkCore;
using OnlineShop.Domain.Contracts;
using OnlineShop.Domain.Models.Products;
using OnlineShop.Domain.ViewModels.Product;
using OnlineShop.Domain.ViewModels.Product.Ratings;
using OnlineShop.Infra.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace OnlineShop.Infra.Data.Repositories
{
    public class ProductRepository(EshopDbContext _context) : IProductRepository, IGenericRepository<Product>
    {
        public void Add(Product sender)
        {
            _context.Products.Add(sender);
        }

        public async Task AddProductGalleryAsync(ProductGallery productGallery)
        {
            await _context.ProductGalleries.AddAsync(productGallery);
        }

        public async Task AddProductTagsAsync(int productId, List<ProductTagViewModel> list)
        {
            foreach (var item in list)
            {
                await _context.ProductTags.AddAsync(new ProductTag
                {
                    ProductId = productId,
                    TagTitle = item.value
                });
            }
        }

        public async Task<IQueryable<Product>> FilterAsync()
        {
            return _context.Products.AsQueryable();
        }

        public IEnumerable<Product> GetAll()
        {
            return _context.Products;
        }

        public Task<List<Product>> GetAllAsync()
        {
            return _context.Products.ToListAsync();
        }

        public Product GetById(object id)
        {
            return _context.Products.Find(id);
        }

        public Task<Product> GetByIdAsync(int id)
        {
            return _context.Products.SingleOrDefaultAsync(p => p.Id == id);
        }

        public Product GetByIdWithInclude(int id)
        {
            return _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductColors)
                .Include(p => p.ProductFeatures)
                .Include(p => p.ProductGalleries)
                .FirstOrDefault(p => p.Id == id);
        }

        public Task<Product> GetByIdWithIncludeAsync(int id)
        {
            return _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductColors)
                .Include(p => p.ProductFeatures)
                .Include(p => p.ProductGalleries)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<ProductTag>> GetAllTagsAsync(string query)
        {
            return await _context.ProductTags.Where(t => EF.Functions.Like(t.TagTitle, $"%{query}%")).ToListAsync();
        }

        public Task<bool> IsExistAsync(int productId)
        {
            return _context.Products.AnyAsync(p => p.Id == productId);
        }

        public bool Remove(int id)
        {
            var product = GetById(id);
            Remove(product);
            return true;
        }

        public bool Remove(Product sender)
        {
            _context.Products.Remove(sender);
            return true;
        }

        public int Save()
        {
            return _context.SaveChanges();
        }

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public Product Select(Expression<Func<Product, bool>> where)
        {
            return _context.Products.FirstOrDefault(where);
        }

        public Task<Product> SelectAsync(Expression<Func<Product, bool>> where)
        {
            return _context.Products.FirstOrDefaultAsync(where);
        }

        public void Update(Product sender)
        {
            _context.Products.Update(sender);
        }

        public async Task<Product> GetProductForEditInAdminAsync(int productId)
        {
            return await _context.Products.Where(p => p.Id == productId)
                .Include(p => p.ProductGalleries)
                .Include(p => p.ProductTags)
                .Include(p => p.Category)
                .ThenInclude(p => p.Parent)
                .ThenInclude(p => p.Parent)
                .SingleOrDefaultAsync();
        }

        public async Task<IEnumerable<ProductGallery>> GetProductGalleriesAsync(int productId)
        {
            return await _context.ProductGalleries.Where(g => g.ProductId == productId).ToListAsync();
        }

        public async Task DeleteProductGalleryAsync(ProductGallery gallery)
        {
            _context.ProductGalleries.Remove(gallery);
        }

        public async Task AddProductGalleryAsync(int productId, string imageName)
        {
            await _context.ProductGalleries.AddAsync(new ProductGallery
            {
                ProductId = productId,
                ImageName = imageName
            });
        }

        public async Task DeleteAllProductTagsAsunc(int productId)
        {
            var tags= await _context.ProductTags.Where(t => t.ProductId == productId).ToListAsync();
            foreach (var tag in tags)
            {
                _context.ProductTags.Remove(tag);
            }
        }

        public async Task<ProductGallery> GetProductGalleryById(int galleryId)
        {
            return await _context.ProductGalleries.AsNoTracking().SingleOrDefaultAsync(g => g.Id == galleryId);
        }

        public async Task<IQueryable<Product>> GetTopProductsForShowAsync()
        {
            return  _context.Products
                .Include(p=>p.ProductColors)
                .OrderByDescending(p=>p.CreateDate)
                .Take(12)
                .AsQueryable();
        }

        public async Task<Product> GetProductForShortDescByIdAsync(int productId)
        {
            return await _context.Products.Where(p=>p.Id == productId)
                .Include(p=>p.ProductGalleries)
                .Include(p=>p.ProductFeatures)
                .Include(p => p.ProductColors)
                .Include(p => p.Category)
                .ThenInclude(p=>p.Parent)
                .SingleOrDefaultAsync();
        }

        public async Task<Product> GetProductForProductPage(int productId)
        {
            return await _context.Products
                .Include (p=>p.ProductColors)
                .Include(p=>p.ProductFeatures)
                .Include(p=>p.ProductGalleries)
                .Include(p=>p.ProductTags)
                .Include(p=>p.Category)
                .ThenInclude(c=>c.Parent)
                .ThenInclude(c=>c.Parent)
                .FirstOrDefaultAsync(p=>p.Id == productId);
        }
        public Task<bool> IsExistSlugAsync(string slug)
        {
            return _context.Products.AnyAsync(p => p.Slug == slug);
        }

        public async Task<Product> GetProductBySlugAsync(string slug)
        {
            return await _context.Products
                .Include(p => p.ProductColors)
                .Include(p => p.ProductFeatures)
                .Include(p => p.ProductGalleries)
                .Include(p => p.ProductTags)
                .Include(p => p.Category)
                .ThenInclude(c => c.Parent)
                .ThenInclude(c => c.Parent)
                .FirstOrDefaultAsync(p => p.Slug == slug);
        }

        public async Task<string> GetSlugProduct(int productId)
        {
            return await _context.Products.Where(p=>p.Id==productId)
                .Select(p=>p.Slug).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Product>> GetProductsByCategoryId(int categoryId)
        {
            return await _context.Products.Where(p => p.CategoryId == categoryId)
                .ToListAsync();
        }

        public async Task AddProductCommentAsync(ProductComment productComment)
        {
            await _context.ProductComments.AddAsync(productComment);
            await _context.SaveChangesAsync();
        }

        public async Task AddCommentEvaluationAsync(Comment_Evaluation comment_Evaluation)
        {
            await _context.Comment_Evaluations.AddAsync(comment_Evaluation);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<ProductComment>> GetProductCommentsAsync(int productId)
        {
           return await _context.ProductComments
                .Include(x=>x.User)
                .Include(x=>x.Comment_Evaluations)
                .Include(x=>x.CommentVotes)
                .ThenInclude(x=>x.User)
                .Where(c => c.ProductId == productId).ToListAsync();
        }

        public async Task CommentVoteAsync(int id, int userId, bool vote, int currentUserId)
        {
            var userVoteInComment = _context.CommentVotes
                .FirstOrDefault(c => c.CommentId == id && c.UserId == currentUserId);
            if (userVoteInComment == null)
            {
                _context.CommentVotes.Add(new CommentVote
                {
                    CommentId = id,
                    UserId = currentUserId,
                    Vote = vote,
                    CreateDate = DateTime.Now
                });

            }
            else
            {
                userVoteInComment.Vote = vote;
            }
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<CommentVote>> GetCommentVotesByIdAsync(int id)
        {
            return await _context.CommentVotes.Where(v=>v.CommentId == id).ToListAsync();
        }

        public async Task AddCommentCriteriaAsync(Comment_Criteria_Rating rating1,
            Comment_Criteria_Rating rating2,
            Comment_Criteria_Rating rating3,
            Comment_Criteria_Rating rating4,
            Comment_Criteria_Rating rating5,
            Comment_Criteria_Rating rating6)
        {
            await _context.AddRangeAsync(rating1, rating2, rating3, rating4, rating5, rating6);
            await _context.SaveChangesAsync();
        }

        public async Task<int> CommentsCountAsync(int productId)
        {
            return await _context.ProductComments.Where(p => p.ProductId == productId && p.Comment_Criteria_Ratings.Any()).CountAsync();
        }

        public async Task<List<CriteriaViewModel>> GetCriteriaRatingsAsync(int productId)
        {
            return await _context.Comment_Criterias
                .Where(c => c.IsActive)
                .OrderBy(c=>c.DisplayOrder)
                .Select(c => new CriteriaViewModel
                {
                    CriteriaId = c.Id,
                    Title = c.Title,
                    SumScores = c.Comment_Criteria_Ratings
                    .Where(r => r.ProductComment.ProductId == productId)
                    .Sum(r => r.Score),
                    CountScores=c.Comment_Criteria_Ratings.Count(r=>r.ProductComment.ProductId==productId)
                })
                .ToListAsync();
        }
    }
}
