using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace AOBACKEND.Entities.SA100.Forms
{
    [BsonIgnoreExtraElements]
    public class SA100IncomeForm
    {

        [BsonElement("box1"), BsonIgnoreIfDefault]
        public decimal Box1 { get; set; }

        [BsonElement("box1_"), BsonIgnoreIfDefault]
        public decimal Box1_ { get; set; }

        [BsonElement("box2"), BsonIgnoreIfDefault]
        public decimal Box2 { get; set; }

        [BsonElement("box3"), BsonIgnoreIfDefault]
        public decimal Box3 { get; set; }

        [BsonElement("box4"), BsonIgnoreIfDefault]
        public decimal Box4 { get; set; }

        [BsonElement("box4_1"), BsonIgnoreIfDefault]
        public decimal Box4_1 { get; set; }

        [BsonElement("box4_2"), BsonIgnoreIfDefault]
        public decimal Box4_2 { get; set; }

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
        public decimal Box13 { get; set; }

        [BsonElement("box14"), BsonIgnoreIfDefault]
        public decimal Box14 { get; set; }

        [BsonElement("box15"), BsonIgnoreIfDefault]
        public decimal Box15 { get; set; }

        [BsonElement("box16"), BsonIgnoreIfDefault]
        public decimal Box16 { get; set; }

        [BsonElement("box17"), BsonIgnoreIfDefault]
        public decimal Box17 { get; set; }

        [BsonElement("box18"), BsonIgnoreIfDefault]
        public decimal Box18 { get; set; }

        [BsonElement("box19"), BsonIgnoreIfDefault]
        public decimal Box19 { get; set; }

        [BsonElement("box20"), BsonIgnoreIfDefault]
        public decimal Box20 { get; set; }

        [BsonElement("box21"), BsonIgnoreIfNull]
        public string Box21 { get; set; }

    }
}
