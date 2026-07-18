using System;
using AssertionToolkit.Extensions;

namespace AssertionToolkit.Assertions
{
    public class HttpAssertions
    {
        private readonly HttpResponseStub _response;

        public HttpAssertions(HttpResponseStub response)
        {
            _response = response;
        }

        public void HaveStatus(int expectedStatus)
        {
            if (_response.StatusCode != expectedStatus)
                throw new AssertionException($"Expected status {expectedStatus}, but was {_response.StatusCode}.");
        }

        public void BeJson()
        {
            if (!_response.ContentType.Contains("application/json", StringComparison.OrdinalIgnoreCase))
                throw new AssertionException($"Expected content type application/json, but was '{_response.ContentType}'.");
        }

        public void BodyShouldContain(string substring)
        {
            _response.Body.Should().Contain(substring);
        }
    }
}
