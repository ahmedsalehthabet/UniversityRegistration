using System;
using System.Collections.Generic;
using System.Text;
using UniversityRegistration.Interfaces;
using UniversityRegistration.Utilities;

namespace UniversityRegistration.Models.Academics
{
    public class Course : IIdentifiable
    {
        private int _id;

        public int Id
        {
            get { return _id; }
            private set
            {
                InputValidator.ValidatePositiveNumber(value, nameof(Id));
                _id = value;
            }
        }
    }
}
