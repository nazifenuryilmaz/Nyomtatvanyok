using System;
using System.Collections.Generic;
using System.Text;

namespace Nyomtatvanyok.Data.Models
{
    public class FormTemplate
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public int Version { get; set; } = 1;
        public bool IsArchived { get; set; } = false;
        public int? PreviousVersionId { get; set; }
        public List<FormField> Fields { get; set; } = new List<FormField>();
        public List<FormSubmission> Submissions { get; set; } = new List<FormSubmission>();

    }
}
