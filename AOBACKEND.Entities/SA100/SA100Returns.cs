using AOBACKEND.Entities.SA100.Forms;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace AOBACKEND.Entities.SA100
{
    public class SA100Return
    {
        public int YearId { get; set; }
        public int RefNo { get; set; }

        public string Description { get; set; } = string.Empty;

        public string Status { get; set; } = "Active";

        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        public string ClientId { get; set; } = string.Empty;

        public SA100Return()
        {
            SA100 = new SA100Form();
            SA102 = new List<SA102Form>();
        }

        // Main Form
        public SA100Form SA100 { get; set; }

        // Supplementary Form Selection
        public bool IsSA102 { get; set; }
        public bool IsSA103 { get; set; }


        // Supplementary Form Data
        [BsonIgnoreIfNull]
        public List<SA102Form> SA102 { get; set; }

        public string TaxYear => $"{1999 + YearId}-{YearId}";

        [BsonIgnore]
        public DateTime TaxYearStart =>
            new((YearId > 0 ? YearId : 0) + 1999, 4, 6);

        [BsonIgnore]
        public DateTime TaxYearEnd =>
            new((YearId > 0 ? YearId : 0) + 2000, 4, 5);

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
