using DataLayer.Entities.Banners;
using DataLayer.Entities.Categories;
using DataLayer.Entities.Configs;

using DataLayer.Entities.Orders;
using DataLayer.Entities.Posts;
using DataLayer.Entities.Product;
using DataLayer.Entities.Sliders;
using DataLayer.Entities.Users;
using Microsoft.EntityFrameworkCore;
using System;

namespace DataLayer.Context
{
	public class ApplicationContext : DbContext
	{
		public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options)
		{

		}

		#region (User)
		public DbSet<User> Users { get; set; }
		public DbSet<UserPermission> UserPermissions { get; set; }
		public DbSet<Address> Addresses { get; set; }
		public DbSet<Discount> Discounts { get; set; }
		public DbSet<UserDiscount> UserDiscounts { get; set; }
		#endregion

		#region (Category)
		public DbSet<Category> Categories { get; set; }
		public DbSet<SubCategory> SubCategories { get; set; }
		#endregion

		#region (Order)
		public DbSet<Order> Orders { get; set; }
		public DbSet<OrderDetail> OrderDetails { get; set; }
		#endregion

		#region (Post)
		public DbSet<Post> Posts { get; set; }
		#endregion

		#region (Products)
		public DbSet<Product> Products { get; set; }
		public DbSet<ProductSub> ProductSubs { get; set; }
		public DbSet<ImageGallery> ImageGalleries { get; set; }
		#endregion

		#region (Slider)
		public DbSet<Slider> Sliders { get; set; }
		#endregion

		#region (Banner)
		public DbSet<Banner> Banners { get; set; }
        #endregion

       

        #region ( Config )
        public DbSet<Config> Configs { get; set; }
		#endregion

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<User>().HasData(new User
			{
				Id = 1,
				UserName = "navidkhanjari",
				Name = null,
				Family = null,
				Password = "81-DC-9B-DB-52-D0-4D-C2-00-36-DB-D8-31-3E-D0-55",
				Mobile = "09334062314",
				Type = 0,
				Active = true,
				CreatedBy = "System",
				CreatedDate = DateTime.Now,
				Modified = false,
				ModifiedBy = null,
				Removed = false,
				RemovedBy = null
			});
		}
	}
}
