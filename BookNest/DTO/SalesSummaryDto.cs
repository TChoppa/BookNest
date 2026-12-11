namespace BookNest.DTO
{
    public class SalesSummaryDto
    {
        // buyer
        public int Purchased { get; set; }
        public int AwaitingConfirmation { get; set; }
        // author
        public decimal Earned { get; set; }
        public decimal AwaitingPayout { get; set; }
        // admin
        public decimal Commission { get; set; }
        public int PaymentsToConfirm { get; set; }
        public decimal PayoutsDue { get; set; }
    }
}
