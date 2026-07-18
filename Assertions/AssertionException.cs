using System;

namespace AssertionToolkit.Assertions
{
    public class AssertionException : Exception
    {
        public AssertionException(string message) : base(message) { }
    }
}
