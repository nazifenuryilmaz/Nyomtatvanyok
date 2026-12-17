using Nyomtatvanyok.Data.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nyomtatvanyok.Data.Models
{
    public class FormSubmission
    {
        public int Id { get; set; }
        public int FormTemplateId { get; set; }
        public required FormTemplate FormTemplate { get; set; }
        public required string UserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public FormStatus Status { get; set; } = FormStatus.Draft;
        public List<FieldValue> Values { get; set; } = new List<FieldValue>();
        public List<Signature> Signatures { get; set; } = new List<Signature>();

    }
}
