using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Convertors;
using OnlineShop.Application.Generator;
using OnlineShop.Application.Mapper;
using OnlineShop.Application.Services.Interfaces;
using OnlineShop.Application.Utilities;
using OnlineShop.Domain.Contracts;
using OnlineShop.Domain.Models.Products;
using OnlineShop.Domain.Models.Users;
using OnlineShop.Domain.ViewModels.Product;
using OnlineShop.Domain.ViewModels.Product.Ratings;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace OnlineShop.Application.Services.Implementation
{
    public class ProductService(IProductRepository _productRepository, ICategoryRepository _categoryRepository) : IProductService
    {
        public async Task<AdminFilterProductViewModel> FilterProductsAsync(AdminFilterProductViewModel filter)
        {
            var query = await _productRepository.FilterAsync();
            query = query.Where(p => !p.IsDelete);

            //Filter the query based on the filter.Title property
            if (!string.IsNullOrEmpty(filter.Title))
            {
                query = query.Where(p => p.Title.Contains(filter.Title));
            }

            //Sort the query based on the filter.SortBy property
            query = query.OrderByDescending(p => p.CreateDate);

            await filter.Paging(ProductMapper.MapToProductViewModel(query));

            return filter;
        }
        public async Task CreateProductAsync(AdminCreateProductViewModel model)
        {
            var imageName = await SaveImageFileAsync(model.ImageFile);

            var product = ProductMapper.MapToProduct(model, imageName);
            _productRepository.Add(product);
            await _productRepository.SaveAsync();

            #region Save Product Tags
            if (!string.IsNullOrEmpty(model.Tags))
            {
                var tags = JsonSerializer.Deserialize<List<ProductTagViewModel>>(model.Tags);
                await _productRepository.AddProductTagsAsync(product.Id, tags);
                await _productRepository.SaveAsync();
            }
            #endregion


            #region Add Product Galleries
            if (model.Galleries != null && model.Galleries.Any())
            {
                foreach (var img in model.Galleries)
                {
                    string galleryImageName = await SaveImageFileAsync(img);
                    ProductGallery gallery = new ProductGallery
                    {
                        ProductId = product.Id,
                        Alt = product.Title,
                        CreateDate = DateTime.Now,
                        ImageName = galleryImageName,
                        IsDelete = false,
                    };
                    await _productRepository.AddProductGalleryAsync(gallery);
                    await _productRepository.SaveAsync();
                }
            }
            #endregion
        }



        public Task<IEnumerable<ProductTag>> GetTagsAsync(string query)
        {
            return _productRepository.GetAllTagsAsync(query);
        }

        public async Task<AdminEditProductViewModel> GetProductForEditAsync(int productId)
        {
            AdminEditProductViewModel model = new AdminEditProductViewModel();
            var product = await _productRepository.GetProductForEditInAdminAsync(productId);


            model.ProductGalleries = product.ProductGalleries?.ToList();

            model.Tags = string.Join(",", product.ProductTags.Select(t => t.TagTitle));

            model.Review = product.Review;
            model.Price = product.Price;
            model.CategoryId = product.CategoryId;
            model.Count = product.Count;
            model.DetailReview = product.DetailReview;
            model.ImageName = product.ImageName;
            model.IsActive = product.IsActive;
            model.ShortDescription = product.ShortDescription;
            model.Title = product.Title;
            model.Slug = product.Slug;

            //if (product.Category.Parent?.Parent == null)
            //{
            //    model.MainCategoryId = product.Category.Parent.Id;
            //    model.SubCategoryId = product.Category.Id;
            //    model.CategoryId = product.Category.Id;  // سطح دوم
            //}
            //else
            //{
            model.MainCategoryId = product.Category.Parent.Parent.Id;
            model.SubCategoryId = product.Category.Parent.Id;
            model.CategoryId = product.Category.Id;  // سطح سوم
            //}

            return model;
        }

        public async Task EditProductAsync(AdminEditProductViewModel model)
        {
            var product = await _productRepository.GetProductForEditInAdminAsync(model.Id);

            #region  Map Product
            product.Title = model.Title;
            product.Price = model.Price;
            product.CategoryId = model.CategoryId;
            product.Count = model.Count;
            product.DetailReview = model.DetailReview;
            product.IsActive = model.IsActive;
            product.ShortDescription = model.ShortDescription;
            product.Review = model.Review;
            product.UpdateDate = DateTime.Now;
            product.Slug = model.Slug;
            #endregion

            #region Save Product Image
            // Save Product Image
            if (model.ImageFile != null)
            {
                // delete existing only if there is a real image
                if (!string.IsNullOrEmpty(product.ImageName) && product.ImageName != "NoPhoto.jpg")
                {
                    DeleteImageFile(product.ImageName);
                }

                // always save the new uploaded image
                product.ImageName = await SaveImageFileAsync(model.ImageFile);

            }
            else
            {
                // if no new image is uploaded, keep the existing image name
                model.ImageName = product.ImageName;
            }
            #endregion

            #region Edit Product Tags
            await _productRepository.DeleteAllProductTagsAsunc(product.Id);   //حذف همه تگ‌های محصول قبل از افزودن تگ‌های جدید
            if (!string.IsNullOrEmpty(model.Tags))
            {
                var tags = JsonSerializer.Deserialize<List<ProductTagViewModel>>(model.Tags);
                await _productRepository.AddProductTagsAsync(product.Id, tags);
            }
            #endregion

            #region Edit Product Galleries 
            if (model.DeletedGalleryIds?.Any() == true)
            {
                foreach (var galleryId in model.DeletedGalleryIds)
                {
                    var gallery = product.ProductGalleries?
                        .FirstOrDefault(g => g.Id == galleryId);

                    if (gallery == null)
                        continue;

                    // حذف فایل تصویر اصلی و تصویر بندانگشتی
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/ProductImages", gallery.ImageName);
                    var thumbPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/ProductImages/Thumb", gallery.ImageName);
                    FileHelper.DeleteFile(path);
                    FileHelper.DeleteFile(thumbPath);

                    // حذف از دیتابیس
                    await _productRepository.DeleteProductGalleryAsync(gallery);
                }
            }



            //Add new photo to gallery
            if (model.Galleries != null && model.Galleries.Any())
            {
                foreach (var img in model.Galleries)
                {
                    string galleryImageName = await SaveImageFileAsync(img);
                    ProductGallery gallery = new ProductGallery
                    {
                        ProductId = product.Id,
                        Alt = product.Title,
                        CreateDate = DateTime.Now,
                        ImageName = galleryImageName,
                        IsDelete = false,
                    };
                    await _productRepository.AddProductGalleryAsync(gallery);
                }
            }
            #endregion

            _productRepository.Update(product);
            await _productRepository.SaveAsync();
        }


        #region Utilities (Save & Delete Image File)
        private async Task<string> SaveImageFileAsync(IFormFile imageFile)
        {

            if (imageFile == null) return "NoPhoto.jpg";

            var imageName = NameGenerator.GenerateUnicName() +
                Path.GetExtension(imageFile.FileName);
            string savePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/ProductImages", imageName);
            using (var stream = System.IO.File.Create(savePath))
            {
                await imageFile.CopyToAsync(stream);
            }

            ImageResizer imageResizer = new ImageResizer();
            var thumbPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/ProductImages/Thumb", imageName);

            imageResizer.ImageResize(savePath, thumbPath, 120, 210);

            return imageName;
        }


        private void DeleteImageFile(string imageName)
        {
            string deletePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "ProductImages", imageName);
            string thumbDeletePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "ProductImages", "Thumb", imageName);
            FileHelper.DeleteFile(deletePath);
            FileHelper.DeleteFile(thumbDeletePath);
        }
        #endregion

        public async Task DeleteImageGallery(int galleryId)
        {
            var gallery = await _productRepository.GetProductGalleryById(galleryId);
            DeleteImageFile(gallery.ImageName);
            await _productRepository.DeleteProductGalleryAsync(gallery);
            await _productRepository.SaveAsync();
        }

        public async Task<string?> GetProductTitleAsync(int productId)
        {
            var product = await _productRepository.GetByIdAsync(productId);

            return product?.Title;
        }

        public async Task<IEnumerable<Product>> GetTopProductsForShowAsync()
        {
            return await _productRepository.GetTopProductsForShowAsync();
        }

        public async Task<Product> GetProductForShortDescById(int productId)
        {
            return await _productRepository.GetProductForShortDescByIdAsync(productId);
        }

        public async Task<IEnumerable<Product>> GetProductsByCategorySlug(string slug)
        {
            return await _categoryRepository.GetProductsBySlug(slug);
        }

        public async Task SoftDeleteProduct(int productId)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            product.IsDelete = true;
            product.DeleteDate = DateTime.Now;
            await _productRepository.SaveAsync();
        }

        public async Task<Product> GetProductForProductPage(int productId)
        {
            return await _productRepository.GetProductForProductPage(productId);
        }

        public async Task<bool> IsExistSlugAsync(string slug)
        {
            return await _productRepository.IsExistSlugAsync(slug);
        }

        public async Task<Product> GetProductBySlug(string slug)
        {
            return await _productRepository.GetProductBySlugAsync(slug);
        }

        public async Task<string> GetSlugProduct(int productId)
        {
            return await _productRepository.GetSlugProduct(productId);
        }

        public async Task<IEnumerable<Product>> GetProductsByGroupId(int groupId)
        {
            return await _productRepository.GetProductsByCategoryId(groupId);
        }

        public async Task CreateProductCommentAsync(int Quality, int Innovation, int EaseOfUse, int Design, int Features, int BuyValue
            , CreateCommentViewModel comment, int currentUserId, string? advantages, string? disadvantages)
        {

            var productComment = new ProductComment()
            {
                CreateDate = DateTime.Now,
                IsDelete = false,
                ProductId = comment.ProductId,
                Text = comment.Text,
                Title = comment.Title,
                UserId = currentUserId
            };

            await _productRepository.AddProductCommentAsync(productComment);

            if (!string.IsNullOrEmpty(advantages))
            {
                foreach (var advantage in advantages.Split(','))
                {
                    await _productRepository.AddCommentEvaluationAsync(new Comment_Evaluation()
                    {
                        CommentId = productComment.Id,
                        Value = advantage,
                        Weakness = false,
                    });
                }
            }
            if (!string.IsNullOrEmpty(disadvantages))
            {
                foreach (var disadvantage in disadvantages.Split(','))
                {
                    await _productRepository.AddCommentEvaluationAsync(new Comment_Evaluation()
                    {
                        CommentId = productComment.Id,
                        Value = disadvantage,
                        Weakness = true,
                    });
                }
            }

            #region Save Criterias
            await _productRepository.AddCommentCriteriaAsync(new Comment_Criteria_Rating()
            {
                CommentId = productComment.Id,
                CriteriaId = 1,
                Score = Quality
            },
            new Comment_Criteria_Rating()
            {
                CommentId = productComment.Id,
                CriteriaId = 2,
                Score = Innovation
            },
            new Comment_Criteria_Rating()
            {
                CommentId = productComment.Id,
                CriteriaId = 3,
                Score = EaseOfUse
            },
            new Comment_Criteria_Rating()
            {
                CommentId = productComment.Id,
                CriteriaId = 4,
                Score = Design
            },
            new Comment_Criteria_Rating()
            {
                CommentId = productComment.Id,
                CriteriaId = 5,
                Score = Features
            },
            new Comment_Criteria_Rating()
            {
                CommentId = productComment.Id,
                CriteriaId = 6,
                Score = BuyValue
            });
            #endregion

        }

        public async Task<IEnumerable<ProductComment>> GetProductComments(int productId)
        {
          return  await _productRepository.GetProductCommentsAsync(productId);
        }

        public async Task CommentVote(int commentId, int userId, bool vote)
        {
            await _productRepository.CommentVoteAsync(commentId, userId, vote, userId);
        }

        public async Task<IEnumerable<CommentVote>> GetCommentVotesById(int commentId)
        {
            return await _productRepository.GetCommentVotesByIdAsync(commentId);
        }

        public async Task SaveChanges()
        {
            await _productRepository.SaveAsync();
        }

        public async Task<ProductRatingViewModel> GetProductRatingAsync(int productId)
        {
            var commentCount = await _productRepository.CommentsCountAsync(productId);
            var criterias = await _productRepository.GetCriteriaRatingsAsync(productId);

            foreach(var item in criterias)
            {
                if(item.CountScores!=0)
                {
                    item.Average =(float) item.SumScores / item.CountScores;
                    item.AveragePercent = (int)Math.Round(item.Average * 100 / 5);
                }
                
            }

            int totalSum = criterias.Sum(s => s.SumScores);
            int totalCount = criterias.Sum(c => c.CountScores);
            float totalAverage = 0;
            if(totalCount!=0)
            {
                totalAverage = (float)totalSum / totalCount;
            }
            int totalAveragePercent = (int)Math.Round(totalAverage * 100 / 5);

            return new ProductRatingViewModel()
            {
                TotalAverage=totalAverage,
                CommentCount=commentCount,
                Criterias=criterias,
                TotalAveragePercent=totalAveragePercent
            };
        }
    }
}
