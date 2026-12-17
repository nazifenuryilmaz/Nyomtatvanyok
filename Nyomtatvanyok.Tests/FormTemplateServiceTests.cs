using Nyomtatvanyok.Data.Models;
using Nyomtatvanyok.Logic.Services;
using Nyomtatvanyok.Data.Enums;
using Nyomtatvanyok.Tests.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nyomtatvanyok.Tests
{
    [TestClass]
    public class FormTemplateServiceTests
    {
        private FormTemplateService _service = null!;

        [TestInitialize]
        public void Setup()
        {
            _service = new FormTemplateService(null!, new FakeCurrentUserService("Admin"));
        }

        [TestMethod]
        public async Task CreateAsync_EmptyName_ThrowsException()
        {
            var template = new FormTemplate
            {
                Name = ""
            };

            await Assert.ThrowsExactlyAsync<ArgumentException>(() => _service.CreateAsync(template));
        }

        [TestMethod]
        public async Task CreateAsync_NoFields_ThrowsException()
        {
            var template = new FormTemplate
            {
                Name = "Teszt nyomtatvány"
            };

            await Assert.ThrowsExactlyAsync<ArgumentException>(() => _service.CreateAsync(template));
        }

        [TestMethod]
        public async Task CreateAsync_NoSignature_ThrowsException()
        {
            var template = new FormTemplate
            {
                Name = "Teszt nyomtatvány"
            };

            template.Fields.Add(new FormField
            {
                Label = "Dátum",
                Type = FieldType.Date,
                IsRequired = true,
                FormTemplateId = template.Id,
                FormTemplate = template
            });

            await Assert.ThrowsExactlyAsync<ArgumentException>(() => _service.CreateAsync(template));
        }

        [TestMethod]
        public async Task CreateAsync_NoDate_ThrowsException()
        {
            var template = new FormTemplate
            {
                Name = "Teszt nyomtatvány"
            };

            template.Fields.Add(new FormField
            {
                Label = "Aláírás",
                Type = FieldType.Signature,
                IsRequired = true,
                FormTemplateId = template.Id,
                FormTemplate = template
            });

            await Assert.ThrowsExactlyAsync<ArgumentException>(() => _service.CreateAsync(template));
        }

        [TestMethod]
        public async Task CreateAsync_NormalUser_ThrowsException()
        {
            var service = new FormTemplateService(null!, new FakeCurrentUserService("User"));

            var template = new FormTemplate
            {
                Name = "Teszt"
            };

            await Assert.ThrowsExactlyAsync<UnauthorizedAccessException>(() => service.CreateAsync(template));
        }
    }
}
