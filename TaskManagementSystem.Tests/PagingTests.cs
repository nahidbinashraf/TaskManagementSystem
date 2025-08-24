using FluentAssertions;
using TaskManagementSystem.Models.Common;

namespace TaskManagementSystem.Tests
{
    public class PagingTests
    {
        [Fact]
        public void PagedResult_Should_Hold_Data()
        {
            var pr = new PagedResult<int> { PageNumber = 1, PageSize = 2, TotalCount = 5, Items = new[] { 1, 2 } };
            pr.PageNumber.Should().Be(1);
            pr.Items.Should().HaveCount(2);
            pr.TotalCount.Should().Be(5);
        }
    }
}