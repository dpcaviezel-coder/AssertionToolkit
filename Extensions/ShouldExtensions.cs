using AssertionToolkit.Assertions;

namespace AssertionToolkit.Extensions
{
    public static class ShouldExtensions
    {
        public static StringAssertions Should(this string value)
            => new StringAssertions(value);

        public static NumberAssertions Should(this int value)
            => new NumberAssertions(value);

        public static NumberAssertions Should(this double value)
            => new NumberAssertions(value);

        public static JsonAssertions ShouldJson(this string json)
            => new JsonAssertions(json);

        public static HttpAssertions Should(this HttpResponseStub response)
            => new HttpAssertions(response);
    }

    // Simple stub for HTTP response (for demo / tests)
    public class HttpResponseStub
    {
        public int StatusCode { get; set; }
        public string Body { get; set; } = "";
        public string ContentType { get; set; } = "application/json";
    }
}
