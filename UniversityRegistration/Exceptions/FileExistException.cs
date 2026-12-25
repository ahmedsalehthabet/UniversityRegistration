using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityRegistration.Exceptions
{
    internal class FileExistException : RegistrationException
    {
        public FileExistException(string message) : base(message)
        {             
        }
    }
}
