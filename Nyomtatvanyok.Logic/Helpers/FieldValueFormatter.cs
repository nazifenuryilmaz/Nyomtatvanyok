using Nyomtatvanyok.Data.Models;
using FieldType = Nyomtatvanyok.Data.Enums.FieldType;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Nyomtatvanyok.Logic.Helpers
{
    public static class FieldValueFormatter
    {
        public static string Format(FormField field, string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "";
            }

            switch (field.Type) 
            {
                case FieldType.Radio:
                    return field.Options.FirstOrDefault(o => o.Id.ToString() == value)?.Text ?? "";

                case FieldType.Checkbox:
                    if(field.Options.Count == 0)
                    {
                        return bool.TryParse(value, out bool selected) ? (selected ? "Igen" : "Nem") : "";
                    }

                    var ids = value.Split(',',  StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                    return string.Join(", ", field.Options.Where(o => ids.Contains(o.Id.ToString())).Select(o => o.Text));

                default:
                    return value;
            }
        }
    }
}
