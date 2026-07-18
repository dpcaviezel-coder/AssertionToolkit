using System;
using AssertionToolkit.Extensions;
using AssertionToolkit.Assertions;

namespace AssertionToolkit.Examples
{
    public static class BasicAssertionsExample
    {
        public static void Run()
        {
            Console.WriteLine("BasicAssertionsExample:");

            try
            {
                "hello world".Should().Contain("world");
                "test".Should().NotBeNullOrEmpty();
                5.Should().BeGreaterThan(3);
                10.Should().BeBetween(5, 15);

                Console.WriteLine("  All basic assertions passed.");
            }
            catch (AssertionException ex)
            {
                Console.WriteLine($"  Assertion failed: {ex.Message}");
            }
        }
    }
}
