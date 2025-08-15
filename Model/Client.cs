using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BlazorApp.Model
{
    public class Client
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Имя клиента обязательно")]
        [StringLength(100, MinimumLength = 3)]
        public string ClientName { get; set; }
        [Required(ErrorMessage = "Адрес обязателен")]
        [StringLength(100, MinimumLength = 3)]
        public string Address { get; set; }
        public bool Isdeleted { get; set; }

        public virtual ICollection<ShippingDocument> ShippingDocuments { get; set; } = new List<ShippingDocument>();
    }
}
