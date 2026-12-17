using Nyomtatvanyok.Data.Models;
using Nyomtatvanyok.Logic.Models;

namespace Nyomtatvanyok.Logic.Interfaces
{
    public interface IFormSubmissionService
    {
        // Adminisztrátori funkciók

        Task<List<FormSubmission>> GetPendingApprovalAsync();

        Task<FormSubmission?> GetPendingByIdAsync(int id);

        Task ApproveAsync(int id);

        Task RejectAsync(int id);

        // Felhasználói funkciók

        Task<List<UserOption>> GetAvailableSignersAsync();

        Task<int> CreateSubmissionAsync(FormSubmissionInput input);

        Task<List<FormSubmission>> GetMySubmissionsAsync();

        Task<List<FormSubmission>> GetPendingSignaturesAsync();

        Task<List<FormSubmission>> GetSignedSubmissionsAsync();

        Task<FormSubmission?> GetAccessibleSubmissionAsync(int id);

        Task SignAsync(int signatureId);

        Task RemoveSignatureAsync(int signatureId);

        Task<string> ExportXmlAsync(int submissionId);
    }
}