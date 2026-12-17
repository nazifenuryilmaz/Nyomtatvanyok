using Nyomtatvanyok.Data.Enums;

namespace Nyomtatvanyok.Logic.Models
{
    public static class FormStatusExtensions
    {
        public static string ToHungarian(this FormStatus status)
        {
            return status switch
            {
                FormStatus.Draft => "Piszkozat",

                FormStatus.WaitingForSignatures => "Aláírásokra vár",

                FormStatus.PendingApproval => "Jóváhagyásra vár",

                FormStatus.Approved => "Jóváhagyva",

                FormStatus.Rejected => "Elutasítva",

                _ => "Ismeretlen"
            };
        }
    }
}