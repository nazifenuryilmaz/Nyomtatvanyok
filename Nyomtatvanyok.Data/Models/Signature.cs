using System;
using System.Collections.Generic;
using System.Text;

namespace Nyomtatvanyok.Data.Models
{
    public class Signature
    {
        public int Id { get; set; }
        public required string UserId { get; set; }
        public DateTime? SignedAt { get; set; }
        public int FormFieldId { get; set; }
        public required FormField FormField { get; set; }
        public int FormSubmissionId { get; set; }
        public required FormSubmission FormSubmission { get; set; }
        public bool IsSigned => SignedAt.HasValue;

    }
}
