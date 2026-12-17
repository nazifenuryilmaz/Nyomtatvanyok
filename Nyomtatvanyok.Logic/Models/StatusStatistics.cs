namespace Nyomtatvanyok.Logic.Models
{
    public class StatusStatistics
    {
        public int PendingApproval { get; set; }

        public int Approved { get; set; }

        public int Rejected { get; set; }

        public int Total => PendingApproval + Approved + Rejected;
    }
}