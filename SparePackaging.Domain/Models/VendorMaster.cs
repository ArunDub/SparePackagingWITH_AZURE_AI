using SparePackaging.Domain.Models.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SparePackaging.Domain.Models
{
    [Table("VendorMaster", Schema = "Packaging")]
    public class VendorMaster : BaseModel
    {
        [Key]
        public int? VendorId { get; set; }
        public string VendorCode { get; set; }
        public string VendorName { get; set; }
    }
}
