using System.ComponentModel.DataAnnotations.Schema;
namespace SparePackaging.Domain.Models
{
    [Table("RefreshToken", Schema = "Packaging")]
    public class RefreshToken
    {
        public int Id { get; set; }

        public string Token { get; set; }
        public string UserId { get; set; }
        public DateTime IssuedUtc { get; set; }
        public DateTime ExpiresUtc { get; set; }
    }
}
