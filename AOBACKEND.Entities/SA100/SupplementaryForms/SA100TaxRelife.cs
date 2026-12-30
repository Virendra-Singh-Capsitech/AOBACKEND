using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace AOBACKEND.Entities.SA100.Forms
{
    [BsonIgnoreExtraElements]
    public class SA100TaxReliefsForm
    {
        [BsonElement("box1")]
        public decimal Box1 { get; set; }

        [BsonElement("box1_1per"), BsonIgnoreIfDefault]
        public decimal Box1_1per { get; set; }

        [BsonElement("box1_1"), BsonIgnoreIfDefault]
        public decimal Box1_1 { get; set; }

        [BsonElement("box2"), BsonIgnoreIfDefault]
        public decimal Box2 { get; set; }

        [BsonElement("box3"), BsonIgnoreIfDefault]
        public decimal Box3 { get; set; }

        [BsonElement("box4"), BsonIgnoreIfDefault]
        public decimal Box4 { get; set; }

        [BsonElement("box5"), BsonIgnoreIfDefault]
        public decimal Box5 { get; set; }

        [BsonElement("box6"), BsonIgnoreIfDefault]
        public decimal Box6 { get; set; }

        [BsonElement("box7"), BsonIgnoreIfDefault]
        public decimal Box7 { get; set; }

        [BsonElement("box8"), BsonIgnoreIfDefault]
        public decimal Box8 { get; set; }

        [BsonElement("box9"), BsonIgnoreIfDefault]
        public decimal Box9 { get; set; }

        [BsonElement("box10"), BsonIgnoreIfDefault]
        public decimal Box10 { get; set; }

        [BsonElement("box11"), BsonIgnoreIfDefault]
        public decimal Box11 { get; set; }

        [BsonElement("box12"), BsonIgnoreIfDefault]
        public decimal Box12 { get; set; }

        [BsonElement("box13"), BsonIgnoreIfDefault]
        public bool Box13 { get; set; }

        [BsonElement("box14"), BsonIgnoreIfNull]
        public string Box14 { get; set; }
    }
}
