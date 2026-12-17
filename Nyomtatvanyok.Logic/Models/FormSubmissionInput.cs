namespace Nyomtatvanyok.Logic.Models
{
    public class FormSubmissionInput
    {
        public int TemplateId { get; set; }

        public Dictionary<int, string?> Values { get; set; } = new();

        public Dictionary<int, string> Signers { get; set; } = new();
    }
}