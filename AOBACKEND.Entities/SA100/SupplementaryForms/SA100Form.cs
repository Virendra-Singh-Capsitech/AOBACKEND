using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace AOBACKEND.Entities.SA100.Forms
{
    public class SA100Form
    {
        public SA100Form()
        {
            Income = new();
            TaxReliefs = new();
            ChildBenefit = new();
            //StudentLoan = new();
            FinishingTaxReturn = new();
        }

        [BsonElement("income"), BsonIgnoreIfNull]
        public SA100IncomeForm Income { get; set; }

        [BsonElement("taxReliefs"), BsonIgnoreIfNull]
        public SA100TaxReliefsForm TaxReliefs { get; set; }

        [BsonElement("childBenefit"), BsonIgnoreIfNull]
        public SA100ChildBenefitChargeForm ChildBenefit { get; set; }

        //[BsonElement("studentLoan"), BsonIgnoreIfNull]
        //public SA100StudentLoanForm StudentLoan { get; set; }

        [BsonElement("finishingTaxReturn"), BsonIgnoreIfNull]
        public SA100FinishingTaxReturnForm FinishingTaxReturn { get; set; }
    }
}
