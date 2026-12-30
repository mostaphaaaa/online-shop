using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace OnlineShop.Domain.Models.Products
{
    public class Comment_Criteria
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(100)]
        public string Title { get; set; }
        [MaxLength(100)]
        public string Code { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }



        public List<Comment_Criteria_Rating>? Comment_Criteria_Ratings { get; set; }
    }
}
