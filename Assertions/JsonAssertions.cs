using System;
using System.Text.Json;

namespace AssertionToolkit.Assertions
{
    public class JsonAssertions
    {
        private readonly string _json;
        private readonly JsonElement _root;

        public JsonAssertions(string json)
        {
            _json = json;

            try
            {
                using var doc = JsonDocument.Parse(json);
                _root = doc.RootElement.Clone();
            }
            catch (Exception ex)
            {
                throw new AssertionException($"Invalid JSON: {ex.Message}");
            }
        }

        public void HaveProperty(string propertyName)
        {
            if (!_root.TryGetProperty(propertyName, out _))
                throw new AssertionException($"Expected JSON to have property '{propertyName}'.");
        }

        public void PropertyEquals(string propertyName, string expected)
        {
            if (!_root.TryGetProperty(propertyName, out var prop))
                throw new AssertionException($"Expected JSON to have property '{propertyName}'.");

            var actual = prop.GetString();
            if (!string.Equals(actual, expected, StringComparison.Ordinal))
                throw new AssertionException($"Expected '{propertyName}' to be '{expected}', but was '{actual}'.");
        }
    }
}
