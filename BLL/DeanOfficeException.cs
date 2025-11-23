using System;

namespace DeanOfficeSystem.BLL.Exceptions
{
    public class DeanOfficeException : Exception
    {
        public DeanOfficeException(string message) : base(message) { }
    }
}