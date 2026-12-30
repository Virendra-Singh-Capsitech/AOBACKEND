
using System.Text.Json.Serialization;
using AOBACKEND.Entities; 
namespace AOBACKEND.ViewModel.Clients
{
    public class ClientBusiness
    {
        public string Id { get; set; } = string.Empty;

        public string ClientReference { get; set; } = string.Empty;

        public string BusinessName { get; set; } = string.Empty;

        public string BusinessType { get; set; } = string.Empty;

        // Existing Contact Fields

        public string ContactPerson { get; set; } = string.Empty;

        public string ContactNumber { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string Notes { get; set; } = string.Empty;

        // New Contact Fields

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Alias { get; set; } = string.Empty;

        public string Designation { get; set; } = string.Empty;

        //public string Mode { get; set; } = string.Empty;

        //Phone Type Enum
       [JsonConverter(typeof(JsonStringEnumConverter))]
        public PhoneType PhoneType { get; set; } = PhoneType.Work;

        // Email Type Enum
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public EmailType EmailType { get; set; } = EmailType.Work;

        public string ContactMode { get; set; } = "New";

        public string? ExistingContactId { get; set; }

        public string Status { get; set; } = "Active";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;



    }
}
