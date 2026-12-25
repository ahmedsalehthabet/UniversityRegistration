using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.RegularExpressions;
using UniversityRegistration.Interfaces;
using UniversityRegistration.Utilities;

namespace UniversityRegistration.Models.People
{
    public abstract class Person : IIdentifiable
    {
        // Private Fields
        private int _id;
        private string _name;
        private string _email;

        //Properties
        //Private setters to restrict external modification
        public int Id
        {
            get { return _id; }
            private set
            {
                InputValidator.ValidatePositiveNumber(value, nameof(Id));
                _id = value;
            }
        }
        public string Name
        {
            get { return _name; }
            private set
            {
                InputValidator.ValidateRequiredString(value, nameof(Name));
                _name = value;
            }
        }
        public string Email
        {
            get { return _email; }
            private set
            {
                if (!IsValidEmail(value))
                    throw new ArgumentException("Invalid email format.");

                _email = value;
            }
        }

        // Parameterized Constructor with Default Values
        // Protected so we don't want to make an onject
        // It can be called but not for initializing an object
        protected Person(int id, string name, string email)
        {
            Id = id;
            Name = name;
            Email = email;
        }

        //Validate email format using a regular expression
        //Static as the class is abstracted and make an object from it
        //Privet because I won't use it outside the class
        private static bool IsValidEmail(string Email)
        {
            if (string.IsNullOrWhiteSpace(Email))
                return false;

            // A Regex Pattern That Checks the Email 
            // ^ From beginning of the string
            // $ The end of the string
            // [^@\s] Letter or more without @ or whitespace
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            return Regex.IsMatch(Email, pattern);
        }

        public static bool ValidateEmail(string email)
        {
            return IsValidEmail(email);
        }

        // Abstract Method
        public abstract string GetRole();

        //An override of the ToString Function To Print Personal Info
        public override string ToString()
        {
            return $"{GetRole()} Info:\nID: {Id}\nName: {Name}\nEmail: {Email}";
        }

    }
}
