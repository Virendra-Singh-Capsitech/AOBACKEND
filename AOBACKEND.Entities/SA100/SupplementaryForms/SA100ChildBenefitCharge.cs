using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace AOBACKEND.Entities.SA100.Forms
{
    [BsonIgnoreExtraElements]
    public class SA100ChildBenefitChargeForm
    {

        [BsonIgnoreIfNull]
        public string DR_Id { get; set; }

        [BsonElement("box1"), BsonIgnoreIfDefault]
        public decimal Box1 { get; set; }

        [BsonElement("box2"), BsonIgnoreIfDefault]
        public int Box2 { get; set; }

        [BsonElement("box3"), BsonIgnoreIfNull, BsonDateTimeOptions(DateOnly = true)]
        public DateTime? Box3 { get; set; }


    }
}
