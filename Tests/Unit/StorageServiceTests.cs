using SchoolOS.Infrastructure;
using SchoolOS.Shared.Constants;
using Xunit;

namespace SchoolOS.UnitTests;

public sealed class StorageServiceTests
{
    [Fact]
    public void GetPath_rejects_segments_outside_the_requested_storage_area()
    {
        var service = new StorageService(new ApplicationPaths("SchoolOS.Tests"));

        Assert.Throws<InvalidOperationException>(() => service.GetPath(StorageAreas.Logs, "..", "LogsUnmanaged", "escape.log"));
    }
}
