using SparePackaging.Application.Dtos;

public class PackagingEntryVm
{
    public int Id { get; set; }
    public int VendorItemId { get; set; }
    public string? DocumentId { get; set; }
    public string? VendorCode { get; set; }
    public string? ItemCode { get; set; }
    public string? Status { get; set; }
    public bool IsTertiary { get; set; }
    public DateTime CreatedDate { get; set; }
    public VendorInformationDto? VendorInformation { get; set; }

    public PrimaryPackagingDto? PrimaryPackaging { get; set; }

    public SecondaryPackagingDto? SecondaryPackaging { get; set; }

    public TertiaryPackagingDto? TertiaryPackaging { get; set; }

    public List<AdditionalPackagingDto> AdditionalPackagings
    { get; set; } = new();

    public Additional11PackagingDto? Additional11Packaging { get; set; }

    public bool IsOtherSelected { get; set; }

    public OthersPackagingDto? OthersPackaging { get; set; }
}