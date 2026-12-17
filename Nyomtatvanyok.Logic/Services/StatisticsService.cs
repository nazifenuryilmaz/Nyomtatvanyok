using Microsoft.EntityFrameworkCore;
using Nyomtatvanyok.Data;
using Nyomtatvanyok.Data.Enums;
using Nyomtatvanyok.Logic.Interfaces;
using Nyomtatvanyok.Logic.Models;

namespace Nyomtatvanyok.Logic.Services
{
    public class StatisticsService : IStatisticsService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
        private readonly ICurrentUserService _currentUser;
        public StatisticsService(IDbContextFactory<ApplicationDbContext> contextFactory, ICurrentUserService currentUser)
        {
            _contextFactory = contextFactory;
            _currentUser = currentUser;
        }

        public async Task<StatusStatistics>GetStatusStatisticsAsync()
        {
            await _currentUser.RequireRoleAsync("Admin");
            using var context = await _contextFactory.CreateDbContextAsync();

            var counts = await context.FormSubmissions
                .GroupBy(s => s.Status)
                .Select(g => new { Status = g.Key, Count = g.Count()})
                .ToDictionaryAsync(item => item.Status, item => item.Count);

            return new StatusStatistics
            {
                PendingApproval = counts.GetValueOrDefault(FormStatus.PendingApproval),

                Approved = counts.GetValueOrDefault(FormStatus.Approved),

                Rejected = counts.GetValueOrDefault(FormStatus.Rejected)
            };
        }

        public async Task<List<TemplateStatistics>>GetTemplateStatisticsAsync()
        {
            await _currentUser.RequireRoleAsync("Admin");
            using var context = await _contextFactory.CreateDbContextAsync();

            return await context.FormTemplates
                .AsNoTracking()
                .Select(t => new TemplateStatistics
                {
                    TemplateId = t.Id,

                    TemplateName = t.Name,

                    SubmissionCount = t.Submissions.Count()
                })
                .OrderByDescending(t => t.SubmissionCount)
                .ThenBy(t => t.TemplateName)
                .ToListAsync();
        }
    }
}