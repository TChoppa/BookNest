using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace BookNest.Models
{
    public class MarketplaceSetting
    {
        public int MarketplaceSettingId { get; set; }
        [MaxLength(100)] public string? UpiId { get; set; }
        [Precision(5, 2)] public decimal CommissionPercent { get; set; } = 10;
    }
}
