using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nyomtatvanyok.Logic.Models;

namespace Nyomtatvanyok.Tests
{
    [TestClass]
    public class StatusStatisticsTests
    {
        [TestMethod]
        public void Total_ReturnsSumOfStatuses()
        {
            var statistics = new StatusStatistics
            {
                PendingApproval = 5,
                Approved = 10,
                Rejected = 3
            };

            Assert.AreEqual(18, statistics.Total);
        }

        [TestMethod]
        public void Total_EmptyStatistics_ReturnsZero()
        {
            var statistics = new StatusStatistics();

            Assert.AreEqual(0, statistics.Total);
        }
    }
}