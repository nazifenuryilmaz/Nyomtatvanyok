using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nyomtatvanyok.Data.Models;
using Nyomtatvanyok.Logic.Helpers;
using FieldType = Nyomtatvanyok.Data.Enums.FieldType;

namespace Nyomtatvanyok.Tests
{
    [TestClass]
    public class FieldValueValidatorTests
    {
        private static FormField CreateField(FieldType type, bool required)
        {
            return new FormField
            {
                Label = "Tesztmező",
                Type = type,
                IsRequired = required,
                FormTemplateId = 1,
                FormTemplate = new FormTemplate
                {
                    Id = 1,
                    Name = "Tesztsablon"
                }
            };
        }

        [TestMethod]
        public void RequiredText_Empty_ThrowsException()
        {
            var field = CreateField(FieldType.Text, true);

            Assert.ThrowsExactly<ArgumentException>(() => FieldValueValidator.Validate(field, ""));
        }

        [TestMethod]
        public void OptionalText_Empty_IsValid()
        {
            var field = CreateField(FieldType.Text, false);

            FieldValueValidator.Validate(field, "");
        }

        [TestMethod]
        public void Date_Invalid_ThrowsException()
        {
            var field = CreateField(FieldType.Date, true);

            Assert.ThrowsExactly<ArgumentException>(() => FieldValueValidator.Validate(field, "hibás dátum"));
        }

        [TestMethod]
        public void Date_Valid_IsAccepted()
        {
            var field = CreateField(FieldType.Date, true);

            FieldValueValidator.Validate(field, "2026-12-13");
        }

        [TestMethod]
        public void RequiredCheckbox_False_ThrowsException()
        {
            var field = CreateField(FieldType.Checkbox, true);

            Assert.ThrowsExactly<ArgumentException>(() => FieldValueValidator.Validate(field, "False"));
        }

        [TestMethod]
        public void RequiredCheckbox_True_IsAccepted()
        {
            var field = CreateField(FieldType.Checkbox, true);

            FieldValueValidator.Validate(field, "True");
        }

        [TestMethod]
        public void Radio_InvalidOption_ThrowsException()
        {
            var field = CreateField(FieldType.Radio, true);

            field.Options.Add(new FieldOption
            {
                Id = 1,
                Text = "Első lehetőség",
                FormField = field
            });

            Assert.ThrowsExactly<ArgumentException>(() => FieldValueValidator.Validate(field, "999"));
        }

        [TestMethod]
        public void Radio_ValidOption_IsAccepted()
        {
            var field = CreateField(FieldType.Radio, true);

            field.Options.Add(new FieldOption
            {
                Id = 1,
                Text = "Első lehetőség",
                FormField = field
            });

            FieldValueValidator.Validate(field, "1");
        }
    }
}