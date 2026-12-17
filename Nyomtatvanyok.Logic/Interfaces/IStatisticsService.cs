using Nyomtatvanyok.Logic.Models;

namespace Nyomtatvanyok.Logic.Interfaces
{
    public interface IStatisticsService
    {
        Task<StatusStatistics> GetStatusStatisticsAsync();

        Task<List<TemplateStatistics>> GetTemplateStatisticsAsync();
    }
}