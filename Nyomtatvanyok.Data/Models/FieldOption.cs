using System;
using System.Collections.Generic;
using System.Text;

namespace Nyomtatvanyok.Data.Models
{
    public class FieldOption
    {
        public int Id { get; set; }
        public required string Text { get; set; }
        public int FormFieldId { get; set; }
        public required FormField FormField { get; set; }
    }
}
