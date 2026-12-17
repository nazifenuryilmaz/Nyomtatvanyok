using Microsoft.EntityFrameworkCore;
using Nyomtatvanyok.Data;
using Nyomtatvanyok.Data.Enums;
using Nyomtatvanyok.Data.Models;
using Nyomtatvanyok.Logic.Interfaces;
using Nyomtatvanyok.Logic.Models;
using System.Globalization;
using System.Data;
using System.Xml.Linq;
using Nyomtatvanyok.Logic.Helpers;

namespace Nyomtatvanyok.Logic.Services
{
    public class FormSubmissionService : IFormSubmissionService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
        private readonly ICurrentUserService _currentUser;

        public FormSubmissionService(IDbContextFactory<ApplicationDbContext> contextFactory, ICurrentUserService currentUser)
        {
            _contextFactory = contextFactory;
            _currentUser = currentUser;
        }

        public async Task<List<FormSubmission>> GetPendingApprovalAsync()
        {
            await _currentUser.RequireRoleAsync("Admin");

            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.FormSubmissions
                .AsNoTracking()
                .Include(s => s.FormTemplate)
                .Where(s => s.Status == FormStatus.PendingApproval)
                .OrderBy(s => s.CreatedAt)
                .ToListAsync();
        }

        public async Task<FormSubmission?> GetPendingByIdAsync(int id)
        {
            await _currentUser.RequireRoleAsync("Admin");

            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.FormSubmissions
                .AsNoTracking()
                .Include(s => s.FormTemplate)
                    .ThenInclude(t => t.Fields)
                        .ThenInclude(f => f.Options)
                .Include(s => s.Values)
                .Include(s => s.Signatures)
                .FirstOrDefaultAsync(s =>
                    s.Id == id &&
                    s.Status == FormStatus.PendingApproval);
        }

        public async Task ApproveAsync(int id)
        {
            await ChangeStatusAsync(id, FormStatus.Approved);
        }

        public async Task RejectAsync(int id)
        {
            await ChangeStatusAsync(id, FormStatus.Rejected);
        }

        private async Task ChangeStatusAsync(int id, FormStatus newStatus)
        {
            await _currentUser.RequireRoleAsync("Admin");

            using var context = await _contextFactory.CreateDbContextAsync();

            int affectedRows = await context.FormSubmissions
                .Where(s => s.Id == id && s.Status == FormStatus.PendingApproval)
                .ExecuteUpdateAsync(setters => setters.SetProperty(s => s.Status, newStatus));

            if (affectedRows == 0)
            {
                throw new InvalidOperationException("A nyomtatvány nem található, vagy már nem vár jóváhagyásra.");
            }
        }

        public async Task<List<UserOption>> GetAvailableSignersAsync()
        {
            await _currentUser.RequireRoleAsync("User");

            string currentUserId = await _currentUser.GetUserIdAsync();

            using var context = await _contextFactory.CreateDbContextAsync();

            return await (
                from user in context.Users
                join userRole in context.UserRoles
                    on user.Id equals userRole.UserId
                join role in context.Roles
                    on userRole.RoleId equals role.Id
                where user.Id != currentUserId &&
                      role.Name == "User"
                orderby user.UserName
                select new UserOption
                {
                    Id = user.Id,
                    Name = user.Email ?? user.UserName ?? user.Id
                })
                .Distinct()
                .ToListAsync();
        }

        private static void ValidateFieldValue(FormField field, string? value)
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

                    if (!DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                    {
                        throw new ArgumentException($"Érvénytelen dátum: {field.Label}");
                    }

                    break;

                case FieldType.Radio:

                    if (!int.TryParse(value, out int optionId) || !field.Options.Any(o => o.Id == optionId))
                    {
                        throw new ArgumentException($"Érvénytelen választás: {field.Label}");
                    }

                    break;

                case FieldType.Checkbox:

                    if (field.Options.Count == 0)
                    {
                        if (!bool.TryParse(value, out bool selected) || (field.IsRequired && !selected))
                        {
                            throw new ArgumentException($"Érvénytelen jelölőnégyzet: {field.Label}");
                        }
                    }
                    else
                    {
                        var ids = value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                        if ((field.IsRequired && ids.Length == 0) ||
                            ids.Distinct().Count() != ids.Length ||
                            ids.Any(id => !field.Options.Any(
                                o => o.Id.ToString() == id)))
                        {
                            throw new ArgumentException($"Érvénytelen választás: {field.Label}");
                        }
                    }

                    break;

                default:
                    throw new ArgumentException("Ismeretlen mezőtípus.");
            }
        }

        public async Task<int> CreateSubmissionAsync(FormSubmissionInput input)
        {
            await _currentUser.RequireRoleAsync("User");

            string userId = await _currentUser.GetUserIdAsync();

            using var context = await _contextFactory.CreateDbContextAsync();

            using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            var template = await context.FormTemplates
                .Include(t => t.Fields)
                    .ThenInclude(f => f.Options)
                .FirstOrDefaultAsync(t => t.Id == input.TemplateId);

            if (template == null)
            {
                throw new InvalidOperationException("A nyomtatványsablon nem található.");
            }

            if (template.IsArchived)
            {
                throw new InvalidOperationException("Ez a nyomtatványsablon már nem aktív.");
            }

            var allowedSigners = await GetAvailableSignersAsync();

            var submission = new FormSubmission
            {
                FormTemplateId = template.Id,
                FormTemplate = template,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            foreach (var field in template.Fields)
            {
                if (field.Type == FieldType.Signature)
                {
                    input.Signers.TryGetValue(field.Id, out var signerId);

                    if (string.IsNullOrWhiteSpace(signerId))
                    {
                        if (field.IsRequired)
                        {
                            throw new ArgumentException($"Aláíró megadása kötelező: {field.Label}");
                        }

                        continue;
                    }

                    if (!allowedSigners.Any(u => u.Id == signerId))
                    {
                        throw new ArgumentException("Érvénytelen aláíró.");
                    }

                    submission.Signatures.Add(new Signature
                    {
                        UserId = signerId,
                        FormFieldId = field.Id,
                        FormField = field,
                        FormSubmissionId = submission.Id,
                        FormSubmission = submission,
                        SignedAt = null
                    });
                }
                else
                {
                    input.Values.TryGetValue(field.Id, out var value);

                    FieldValueValidator.Validate(field, value);

                    submission.Values.Add(new FieldValue
                    {
                        FormFieldId = field.Id,
                        FormField = field,
                        FormSubmissionId = submission.Id,
                        FormSubmission = submission,
                        Value = value
                    });
                }
            }

            submission.Status = submission.Signatures.Any() ? FormStatus.WaitingForSignatures : FormStatus.PendingApproval;

            context.FormSubmissions.Add(submission);

            await context.SaveChangesAsync();

            await transaction.CommitAsync();

            return submission.Id;
        }

        public async Task<List<FormSubmission>> GetPendingSignaturesAsync()
        {
            await _currentUser.RequireRoleAsync("User");

            string userId = await _currentUser.GetUserIdAsync();

            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.FormSubmissions
                .AsNoTracking()
                .Include(s => s.FormTemplate)
                .Include(s => s.Signatures)
                .Where(s =>
                    s.Status == FormStatus.WaitingForSignatures &&
                    s.Signatures.Any(sig =>
                        sig.UserId == userId &&
                        sig.SignedAt == null))
                .OrderBy(s => s.CreatedAt)
                .ToListAsync();
        }

        public async Task<FormSubmission?> GetAccessibleSubmissionAsync(int id)
        {
            await _currentUser.RequireRoleAsync("User");

            string userId = await _currentUser.GetUserIdAsync();

            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.FormSubmissions
                .AsNoTracking()
                .Include(s => s.FormTemplate)
                    .ThenInclude(t => t.Fields)
                        .ThenInclude(f => f.Options)
                .Include(s => s.Values)
                .Include(s => s.Signatures)
                .FirstOrDefaultAsync(s =>
                    s.Id == id &&
                    (s.UserId == userId ||
                     s.Signatures.Any(sig => sig.UserId == userId)));
        }

        public async Task SignAsync(int signatureId)
        {
            await ChangeSignatureAsync(signatureId, true);
        }

        public async Task RemoveSignatureAsync(int signatureId)
        {
            await ChangeSignatureAsync(signatureId, false);
        }

        private async Task ChangeSignatureAsync(int signatureId, bool sign)
        {
            await _currentUser.RequireRoleAsync("User");

            string userId = await _currentUser.GetUserIdAsync();

            using var context = await _contextFactory.CreateDbContextAsync();

            using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            var signature = await context.Signatures
                .Include(s => s.FormSubmission)
                    .ThenInclude(s => s.Signatures)
                .FirstOrDefaultAsync(s =>
                    s.Id == signatureId &&
                    s.UserId == userId);

            if (signature == null)
            {
                throw new InvalidOperationException("Az aláírás nem található.");
            }

            var submission = signature.FormSubmission;

            if (submission.Status != FormStatus.WaitingForSignatures && submission.Status != FormStatus.PendingApproval)
            {
                throw new InvalidOperationException("A nyomtatvány már nem módosítható.");
            }

            if (sign && signature.SignedAt.HasValue)
            {
                throw new InvalidOperationException("A nyomtatvány már alá van írva.");
            }

            if (!sign && !signature.SignedAt.HasValue)
            {
                throw new InvalidOperationException("Nincs visszavonható aláírás.");
            }

            signature.SignedAt = sign ? DateTime.UtcNow : null;

            UpdateSubmissionStatus(submission);

            await context.SaveChangesAsync();

            await transaction.CommitAsync();
        }

        private static void UpdateSubmissionStatus(FormSubmission submission)
        {
            if (submission.Signatures.All(s => s.SignedAt.HasValue))
            {
                submission.Status = FormStatus.PendingApproval;
            }
            else
            {
                submission.Status = FormStatus.WaitingForSignatures;
            }
        }

        public async Task<List<FormSubmission>>GetMySubmissionsAsync()
        {
            await _currentUser.RequireRoleAsync("User");

            string userId = await _currentUser.GetUserIdAsync();

            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.FormSubmissions
                .AsNoTracking()
                .Include(s => s.FormTemplate)
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<FormSubmission>> GetSignedSubmissionsAsync()
        {
            await _currentUser.RequireRoleAsync("User");

            string userId = await _currentUser.GetUserIdAsync();

            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.FormSubmissions
                .AsNoTracking()
                .Include(s => s.FormTemplate)
                .Include(s => s.Signatures)
                .Where(s => s.Signatures.Any(sig =>
                    sig.UserId == userId &&
                    sig.SignedAt != null))
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
        }

        public async Task<string> ExportXmlAsync(int submissionId)
        {
            await _currentUser.RequireRoleAsync("User");

            string userId = await _currentUser.GetUserIdAsync();

            var submission = await GetAccessibleSubmissionAsync(submissionId);

            if (submission == null || submission.UserId != userId)
            {
                throw new UnauthorizedAccessException("A nyomtatvány nem exportálható.");
            }

            var document = new XDocument(
                new XElement("FormSubmission",

                    new XAttribute("Id", submission.Id),

                    new XElement("TemplateName", submission.FormTemplate.Name),

                    new XElement("TemplateVersion", submission.FormTemplate.Version),

                    new XElement("CreatedAt", DateTime.SpecifyKind(submission.CreatedAt, DateTimeKind.Utc).ToString("O")),

                    new XElement("Status", submission.Status.ToString()),

                    new XElement("CreatedBy", submission.UserId),

                    new XElement("Fields", submission.FormTemplate.Fields
                            .Where(f => f.Type != FieldType.Signature)
                            .OrderBy(f => f.Id)
                            .Select(field =>

                                new XElement("Field",

                                    new XAttribute("Id", field.Id),

                                    new XElement("Label", field.Label),

                                    new XElement("Type", field.Type.ToString()),

                                    new XElement("Value", GetExportValue(submission, field))
                                )
                            )
                    ),

                    new XElement("Signatures",

                        submission.Signatures.Select(signature =>

                            new XElement("Signature",

                                new XElement("FieldId", signature.FormFieldId),

                                new XElement("Label", submission.FormTemplate.Fields
                                        .First(f => f.Id == signature.FormFieldId).Label),

                                new XElement("UserId", signature.UserId),

                                new XElement("Signed", signature.SignedAt.HasValue),

                                new XElement("SignedAt", signature.SignedAt.HasValue ? DateTime.SpecifyKind(signature.SignedAt.Value, DateTimeKind.Utc).ToString("O") : "")
                            )
                        )
                    )
                )
            );

            return "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n" + document.ToString();
        }

        private static string GetExportValue(FormSubmission submission, FormField field)
        {
            var value = submission.Values
                .FirstOrDefault(v => v.FormFieldId == field.Id) ?.Value;

            return FieldValueFormatter.Format(field, value);
        }
    }
}