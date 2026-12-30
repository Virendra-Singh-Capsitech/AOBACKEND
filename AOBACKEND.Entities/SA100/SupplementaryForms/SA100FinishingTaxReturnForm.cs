using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace AOBACKEND.Entities.SA100.Forms
{
    public class SA100FinishingTaxReturnForm
    {

        [BsonElement("box1"), BsonIgnoreIfDefault]
        public decimal Box1 { get; set; }

        [BsonElement("box2"), BsonIgnoreIfDefault]
        public bool Box2 { get; set; }

        [BsonElement("box3"), BsonIgnoreIfDefault]
        public bool Box3 { get; set; }

        [BsonElement("box4"), BsonIgnoreIfNull]
        public string Box4 { get; set; }

        [BsonElement("box5"), BsonIgnoreIfNull]
        public string Box5 { get; set; }

        [BsonElement("box6"), BsonIgnoreIfNull]
        public string Box6 { get; set; }

        [BsonElement("box7"), BsonIgnoreIfNull]
        public string Box7 { get; set; }

        [BsonElement("box8"), BsonIgnoreIfNull]
        public string Box8 { get; set; }

        [BsonElement("box9"), BsonIgnoreIfDefault]
        public bool Box9 { get; set; }

        [BsonElement("box10"), BsonIgnoreIfDefault]
        public bool Box10 { get; set; }

        [BsonElement("box11"), BsonIgnoreIfDefault]
        public bool Box11 { get; set; }

        [BsonElement("box12"), BsonIgnoreIfNull]
        public string Box12 { get; set; }

        [BsonElement("box13"), BsonIgnoreIfNull]
        public string Box13 { get; set; }

        [BsonIgnore]
        public string NomineeAddress => $"{Box12} {Box13}";

        [BsonElement("box14"), BsonIgnoreIfNull]
        public string Box14 { get; set; }

        [BsonElement("box15"), BsonIgnoreIfNull]
        public string Box15 { get; set; }

        [BsonElement("box16"), BsonIgnoreIfNull]
        public string Box16 { get; set; }

        [BsonElement("box17"), BsonIgnoreIfNull]
        public string Box17 { get; set; }

        [BsonElement("box18"), BsonIgnoreIfNull]
        public string Box18 { get; set; }

        [BsonElement("box19"), BsonIgnoreIfNull]
        public string Box19 { get; set; }

        [BsonElement("box20"), BsonIgnoreIfDefault]
        public bool Box20 { get; set; }

        [BsonElement("box20_1"), BsonIgnoreIfDefault]
        public bool Box20_1 { get; set; }

        [BsonElement("box21"), BsonIgnoreIfDefault]
        public bool Box21 { get; set; }

        [BsonElement("box22"), BsonIgnoreIfNull, BsonDateTimeOptions(DateOnly = true)]
        public DateTime? Box22 { get; set; }

        [BsonElement("box23"), BsonIgnoreIfNull]
        public string Box23 { get; set; }

        [BsonElement("box24"), BsonIgnoreIfNull]
        public string Box24 { get; set; }

        [BsonElement("box25"), BsonIgnoreIfNull]
        public string Box25 { get; set; }
    }
}
