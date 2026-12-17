using System;
using System.Collections.Generic;
using System.Text;

namespace Nyomtatvanyok.Data.Models
{
    public class FieldValue
    {
        public int Id { get; set; }
        public string? Value { get; set; }
        public int FormFieldId { get; set; }
        public required FormField FormField { get; set; }
        public int FormSubmissionId { get; set; }
        public required FormSubmission FormSubmission { get; set; }

    }
}
