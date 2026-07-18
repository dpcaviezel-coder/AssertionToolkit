using System;

namespace AssertionToolkit.Assertions
{
    public class StringAssertions
    {
        private readonly string _value;

        public StringAssertions(string value)
        {
            _value = value;
        }

        public void Contain(string substring)
        {
            if (_value == null || !_value.Contains(substring))
                throw new AssertionException($"Expected string to contain '{substring}', but it was '{_value}'.");
        }

        public void NotBeNullOrEmpty()
        {
            if (string.IsNullOrEmpty(_value))
                throw new AssertionException("Expected string to not be null or empty.");
        }

        public void BeEqualTo(string expected)
        {
            if (!string.Equals(_value, expected, StringComparison.Ordinal))
                throw new AssertionException($"Expected '{expected}', but was '{_value}'.");
        }
    }
}
