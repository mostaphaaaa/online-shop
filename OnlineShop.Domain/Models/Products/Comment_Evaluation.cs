using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace OnlineShop.Domain.Models.Products
{
    public class Comment_Evaluation
    {
        [Key]
        public int Id { get; set; }
        public int CommentId { get; set; }
        [Required]
        public string Value { get; set; }
        public bool Weakness { get; set; }


        [ForeignKey("CommentId")]
        public ProductComment? ProductComment { get; set; }

    }
}
