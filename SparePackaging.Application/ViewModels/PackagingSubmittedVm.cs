namespace SparePackaging.Application.ViewModels
{
    public class PackagingSubmittedVm
    {
        public int Id { get; set; }

        public int VendorItemId { get; set; }

        public string? DocumentId { get; set; }

        public string? VendorCode { get; set; }

        public string? ItemCode { get; set; }

        public string? ItemDescription { get; set; }

        public string? Status { get; set; }

        public DateTime SubmittedDate { get; set; }
    }
}