using Workora.Application.Common.Pagination;

namespace Workora.Tests.Common;

public sealed class PaginationTests
{
    [Theory]
    [InlineData(1, 0, 1, 0, 0, false, false)]
    [InlineData(1, 21, 1, 2, 0, false, true)]
    [InlineData(3, 40, 2, 2, 20, true, false)]
    [InlineData(100000, 41, 3, 3, 40, true, false)]
    public void PageAndOffsetStayConsistent(int requested, int count, int page, int pages, int offset,
        bool previous, bool next)
    {
        var result = Pagination.Resolve(requested, 20, count);
        Assert.Equal(offset, result.Offset);
        Assert.Equal(page, result.Meta.Page);
        Assert.Equal(pages, result.Meta.TotalPages);
        Assert.Equal(previous, result.Meta.HasPreviousPage);
        Assert.Equal(next, result.Meta.HasNextPage);
    }
}
