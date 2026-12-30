using System;
using System.Collections.Generic;
using System.Text;

namespace OnlineShop.Domain.ViewModels.Product.Ratings
{
    public class ProductRatingViewModel
    {
        public float TotalAverage { get; set; }
        public List<CriteriaViewModel> Criterias { get; set; } = new();
        public int CommentCount { get; set; }
        public int TotalAveragePercent { get; set; }

    }
}
