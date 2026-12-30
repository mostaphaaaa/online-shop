using System;
using System.Collections.Generic;
using System.Text;

namespace OnlineShop.Domain.ViewModels.Product.Ratings
{
    public class CriteriaViewModel
    {
        public int CriteriaId { get; set; }
        public string Title { get; set; } = "";
        public int CountScores { get; set; }
        public int SumScores { get; set; }
        public float Average { get; set; }
        public int AveragePercent { get; set; }
    }
}
