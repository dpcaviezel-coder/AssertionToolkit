using System;

namespace AssertionToolkit.Assertions
{
    public class NumberAssertions
    {
        private readonly double _value;

        public NumberAssertions(double value)
        {
            _value = value;
        }

        public void BeGreaterThan(double min)
        {
            if (!(_value > min))
                throw new AssertionException($"Expected {_value} to be greater than {min}.");
        }

        public void BeLessThan(double max)
        {
            if (!(_value < max))
                throw new AssertionException($"Expected {_value} to be less than {max}.");
        }

        public void BeBetween(double min, double max)
        {
            if (!(_value >= min && _value <= max))
                throw new AssertionException($"Expected {_value} to be between {min} and {max}.");
        }

        public void BeEqualTo(double expected)
        {
            if (_value != expected)
                throw new AssertionException($"Expected {expected}, but was {_value}.");
        }
    }
}
