using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace OnlineShop.Domain.Models.Products
{
    public class Comment_Criteria_Rating
    {
        [Key]
        public int Id { get; set; }
        public int CommentId { get; set; }
        public int CriteriaId { get; set; }
        public int Score { get; set; }

        [ForeignKey("CommentId")]
        public ProductComment? ProductComment { get; set; }
        [ForeignKey("CriteriaId")]
        public Comment_Criteria? Comment_Criteria { get; set; }
    }
}
