using Microsoft.EntityFrameworkCore;
using Nyomtatvanyok.Data;
using Nyomtatvanyok.Data.Enums;
using Nyomtatvanyok.Data.Models;
using Nyomtatvanyok.Logic.Interfaces;
using System.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nyomtatvanyok.Logic.Services
{
    public class FormTemplateService : IFormTemplateService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        private readonly ICurrentUserService _currentUser;
        public FormTemplateService(IDbContextFactory<ApplicationDbContext> contextFactory , ICurrentUserService currentUser )
        {
            _contextFactory = contextFactory;
            _currentUser = currentUser;
        }

        public async Task CreateAsync(FormTemplate formTemplate)
        {
            await _currentUser.RequireRoleAsync("Admin");

            ValidateTemplate(formTemplate);

            using var context = await _contextFactory.CreateDbContextAsync();

            var newTemplate = new FormTemplate
            {
                Name = formTemplate.Name.Trim()
            };

            CopyFields(formTemplate, newTemplate);

            context.FormTemplates.Add(newTemplate);

            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _currentUser.RequireRoleAsync("Admin");

            using var context = await _contextFactory.CreateDbContextAsync();

            using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            var template = await context.FormTemplates.FirstOrDefaultAsync(t => t.Id == id);

            if (template == null)
            {
                throw new InvalidOperationException("A nyomtatványsablon nem található.");
            }

            bool hasSubmissions = await context.FormSubmissions.AnyAsync(s => s.FormTemplateId == id);

            bool hasNewerVersion = await context.FormTemplates.AnyAsync(t => t.PreviousVersionId == id);

            if (hasSubmissions || hasNewerVersion || template.PreviousVersionId.HasValue)
            {
                template.IsArchived = true;
            }
            else
            {
                context.FormTemplates.Remove(template);
            }

            await context.SaveChangesAsync();

            await transaction.CommitAsync();
        }

        public async Task<List<FormTemplate>> GetAllAsync()
        {
            await _currentUser.RequireRoleAsync("Admin");

            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.FormTemplates
                .AsNoTracking()
                .OrderBy(t => t.Name)
                .ToListAsync();
        }

        public async Task<FormTemplate?> GetByIdAsync(int id)
        {
            bool isAdmin = await _currentUser.IsInRoleAsync("Admin");

            bool isUser = await _currentUser.IsInRoleAsync("User");

            if (!isAdmin && !isUser)
            {
                throw new UnauthorizedAccessException( "Nincs megfelelő jogosultság.");
            }

            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.FormTemplates
                .AsNoTracking()
                .Include(t => t.Fields)
                    .ThenInclude(f => f.Options)
                .FirstOrDefaultAsync(t =>
                    t.Id == id &&
                    (isAdmin || !t.IsArchived));
        }

        public async Task UpdateAsync(FormTemplate formTemplate)
        {
            await _currentUser.RequireRoleAsync("Admin");

            ValidateTemplate(formTemplate);

            using var context = await _contextFactory.CreateDbContextAsync();

            using var transaction = await context.Database.BeginTransactionAsync( IsolationLevel.Serializable);

            var existingTemplate = await context.FormTemplates
                .Include(t => t.Fields)
                    .ThenInclude(f => f.Options)
                .FirstOrDefaultAsync(t => t.Id == formTemplate.Id);

            if (existingTemplate == null)
            {
                throw new InvalidOperationException( "A nyomtatványsablon nem található.");
            }

            if (existingTemplate.IsArchived)
            {
                throw new InvalidOperationException("Archivált sablon nem módosítható.");
            }

            bool hasSubmissions = await context.FormSubmissions
                .AnyAsync(s => s.FormTemplateId == existingTemplate.Id);

            if (hasSubmissions)
            {
                existingTemplate.IsArchived = true;

                var newTemplate = new FormTemplate
                {
                    Name = formTemplate.Name.Trim(),
                    Version = existingTemplate.Version + 1,
                    PreviousVersionId = existingTemplate.Id,
                    IsArchived = false
                };

                CopyFields(formTemplate, newTemplate);

                context.FormTemplates.Add(newTemplate);
            }
            else
            {
                existingTemplate.Name = formTemplate.Name.Trim();

                context.FormFields.RemoveRange(existingTemplate.Fields);

                existingTemplate.Fields.Clear();

                CopyFields(formTemplate, existingTemplate);
            }

            await context.SaveChangesAsync();

            await transaction.CommitAsync();
        }
        private void CopyFields(FormTemplate source, FormTemplate target)
        {
            foreach (var field in source.Fields)
            {
                var newField = new FormField
                {
                    Label = field.Label.Trim(),
                    Description = field.Description,
                    Type = field.Type,
                    IsRequired = field.IsRequired,
                    FormTemplateId = target.Id,
                    FormTemplate = target
                };

                foreach (var option in field.Options)
                {
                    newField.Options.Add(new FieldOption
                    {
                        Text = option.Text.Trim(),
                        FormField = newField
                    });
                }

                target.Fields.Add(newField);
            }
        }

        private void ValidateTemplate(FormTemplate formTemplate)
        {
            if (string.IsNullOrWhiteSpace(formTemplate.Name))
            {
                throw new ArgumentException("A nyomtatványsablon neve kötelező.");
            }

            if (!formTemplate.Fields.Any())
            {
                throw new ArgumentException("A nyomtatványnak legalább egy mezőt tartalmaznia kell.");
            }

            if (!formTemplate.Fields.Any(f => f.Type == FieldType.Signature))
            {
                throw new ArgumentException("A nyomtatványnak aláírásmezőt kell tartalmaznia.");
            }

            if (!formTemplate.Fields.Any(f => f.Type == FieldType.Date))
            {
                throw new ArgumentException("A nyomtatványnak dátummezőt kell tartalmaznia.");
            }

            foreach (var field in formTemplate.Fields)
            {
                if (string.IsNullOrWhiteSpace(field.Label))
                {
                    throw new ArgumentException("Minden mezőnek rendelkeznie kell megnevezéssel.");
                }

                if (!Enum.IsDefined(field.Type))
                {
                    throw new ArgumentException("Érvénytelen mezőtípus.");
                }

                if (field.Type == FieldType.Radio && field.Options.Count < 2)
                {
                    throw new ArgumentException("A rádiógombos mezőhöz legalább két válaszlehetőség szükséges.");
                }

                if (field.Type != FieldType.Radio && field.Type != FieldType.Checkbox && field.Options.Any())
                {
                    throw new ArgumentException("Ehhez a mezőtípushoz nem tartozhat válaszlehetőség.");
                }

                foreach (var option in field.Options)
                {
                    if (string.IsNullOrWhiteSpace(option.Text))
                    {
                        throw new ArgumentException("A válaszlehetőség szövege nem lehet üres.");
                    }
                }
            }
        }

        public async Task<List<FormTemplate>> GetActiveAsync()
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.FormTemplates
                .AsNoTracking()
                .Where(t => !t.IsArchived)
                .OrderBy(t => t.Name)
                .ToListAsync();
        }
    }
}
