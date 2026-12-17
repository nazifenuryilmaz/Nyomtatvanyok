using System;
using System.Collections.Generic;
using System.Text;
using Nyomtatvanyok.Data.Models;

namespace Nyomtatvanyok.Logic.Interfaces
{
    public interface IFormTemplateService
    {
        Task<List<FormTemplate>> GetAllAsync();
        Task<FormTemplate?> GetByIdAsync(int id);
        Task CreateAsync(FormTemplate formTemplate);
        Task UpdateAsync(FormTemplate formTemplate);
        Task DeleteAsync(int id);
        Task<List<FormTemplate>> GetActiveAsync();
    }
}
