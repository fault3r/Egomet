
using System;
using Xunit;

namespace Egomet.Tests;

public class JITTest
{
    [Fact]
    public void JustInTimeTest()
    {
        Console.WriteLine("test started..");

        Assert.True(true);
    }
}
