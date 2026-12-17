using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nyomtatvanyok.Data.Models
{
    public class FormField
    {
        public int Id { get; set; }
        public required string Label { get; set; }
        public string? Description { get; set; }
        public Nyomtatvanyok.Data.Enums.FieldType Type { get; set; }
        public bool IsRequired { get; set; }
        public required int FormTemplateId { get; set; }
        public required FormTemplate FormTemplate { get; set; }
        public List<FieldOption> Options { get; set; } = new List<FieldOption>();
        public List<FieldValue> Values { get; set; } = new List<FieldValue>();
        public List<Signature> Signatures { get; set; } = new List<Signature>();
    }
}
