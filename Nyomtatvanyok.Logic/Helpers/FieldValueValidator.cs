using Nyomtatvanyok.Data.Models;
using System.Globalization;
using FieldType = Nyomtatvanyok.Data.Enums.FieldType;

namespace Nyomtatvanyok.Logic.Helpers
{
    public static class FieldValueValidator
    {
        public static void Validate(FormField field, string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                if (field.IsRequired)
                {
                    throw new ArgumentException($"A(z) {field.Label} mező kitöltése kötelező.");
                }

                return;
            }

            switch (field.Type)
            {
                case FieldType.Text:
                    break;

                case FieldType.Date:

                    if (!DateTime.TryParseExact( value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                    {
                        throw new ArgumentException("Érvénytelen dátum.");
                    }

                    break;

                case FieldType.Radio:

                    if (!int.TryParse(value, out int id) || !field.Options.Any(o => o.Id == id))
                    {
                        throw new ArgumentException("Érvénytelen választás.");
                    }

                    break;

                case FieldType.Checkbox:

                    if (field.Options.Count == 0)
                    {
                        if (!bool.TryParse(value, out bool selected) || (field.IsRequired && !selected))
                        {
                            throw new ArgumentException("Érvénytelen jelölőnégyzet.");
                        }
                    }
                    else
                    {
                        var ids = value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                        if ((field.IsRequired && ids.Length == 0) || ids.Distinct().Count() != ids.Length || ids.Any(id => !field.Options.Any(o => o.Id.ToString() == id)))
                        {
                            throw new ArgumentException("Érvénytelen választás.");
                        }
                    }

                    break;

                default:
                    throw new ArgumentException("Ismeretlen mezőtípus.");
            }
        }
    }
}