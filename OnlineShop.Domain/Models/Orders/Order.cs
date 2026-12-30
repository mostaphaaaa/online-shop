using OnlineShop.Domain.Models.Common;
using OnlineShop.Domain.Models.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace OnlineShop.Domain.Models.Orders
{
    public class Order : BaseEntity
    {
        public int UserId { get; set; }
        public bool IsFinally { get; set; }



        //Relations
        [ForeignKey("UserId")]
        public User? User { get; set; }

        public ICollection<OrderDetail>? OrderDetails { get; set; }

    }
}
