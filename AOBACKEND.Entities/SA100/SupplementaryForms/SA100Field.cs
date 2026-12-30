using System;
using System.Collections.Generic;
using System.Text;

namespace AOBACKEND.Entities.SA100.Forms
{
    public class SA100FieldUpdate
    {
        public string FieldName { get; set; } = string.Empty;

        public decimal Value { get; set; }
    }
}
