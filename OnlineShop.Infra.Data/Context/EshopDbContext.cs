using Microsoft.EntityFrameworkCore;
using OnlineShop.Domain.Models.Ads;
using OnlineShop.Domain.Models.Categories;
using OnlineShop.Domain.Models.Orders;
using OnlineShop.Domain.Models.Permission;
using OnlineShop.Domain.Models.Products;
using OnlineShop.Domain.Models.Roles;
using OnlineShop.Domain.Models.Setting;
using OnlineShop.Domain.Models.Slider;
using OnlineShop.Domain.Models.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace OnlineShop.Infra.Data.Context
{
    public class EshopDbContext(DbContextOptions<EshopDbContext> options) :
        DbContext(options)
    {
        #region Users
        public DbSet<User> Users { get; set; }
        public DbSet<UserAddress> UserAddresses { get; set; }
        #endregion

        #region Roles
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserInRoles> UserInRoles { get; set; }
        #endregion

        #region Permissions
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermissionMapping> RolePermissionMappings { get; set; }
        #endregion

        #region Category
        public DbSet<Category> Categories { get; set; }
        #endregion

        #region Product
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductColor> ProductColors { get; set; }
        public DbSet<ProductFeature> ProductFeatures { get; set; }
        public DbSet<ProductGallery> ProductGalleries { get; set; }
        public DbSet<ProductTag> ProductTags { get; set; }
        public DbSet<ProductComment> ProductComments { get; set; }
        public DbSet<Comment_Evaluation> Comment_Evaluations { get; set; }
        public DbSet<Comment_Criteria> Comment_Criterias { get; set; }
        public DbSet<Comment_Criteria_Rating> Comment_Criteria_Ratings { get; set; }
        public DbSet<CommentVote> CommentVotes { get; set; }

        #endregion

        #region Order
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        #endregion

        #region Slider
        public DbSet<Slide> Sliders { get; set; }
        #endregion

        #region Ads
        public DbSet<Ads> Ads { get; set; }
        public DbSet<AdsZone> AdsZones { get; set; }
        #endregion

        #region Site Setting
        public DbSet<SiteSetting> SiteSettings { get; set; }
        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

            #region Query Filters
            #endregion
            modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
