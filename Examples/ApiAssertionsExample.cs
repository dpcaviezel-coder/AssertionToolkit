using System;
using AssertionToolkit.Extensions;
using AssertionToolkit.Assertions;

namespace AssertionToolkit.Examples
{
    public static class ApiAssertionsExample
    {
        public static void Run()
        {
            Console.WriteLine("ApiAssertionsExample:");

            var response = new HttpResponseStub
            {
                StatusCode = 200,
                Body = "{\"id\":1,\"name\":\"Alice\"}",
                ContentType = "application/json"
            };

            try
            {
                response.Should().HaveStatus(200);
                response.Should().BeJson();
                response.Body.ShouldJson().HaveProperty("name");
                response.Body.ShouldJson().PropertyEquals("name", "Alice");

                Console.WriteLine("  All API assertions passed.");
            }
            catch (AssertionException ex)
            {
                Console.WriteLine($"  Assertion failed: {ex.Message}");
            }
        }
    }
}
