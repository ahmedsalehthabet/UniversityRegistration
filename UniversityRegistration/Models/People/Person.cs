using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.RegularExpressions;

namespace UniversityRegistration.Models.People
{
    public abstract class Person
    {
        //Properties
        //Private setters to restrict external modification
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Email { get; private set; }

        // Parameterized Constructor with Default Values
        public Person(int Id = 0, string Name = "Unknown",
            string Email = "Invalid")
        {
            if (string.IsNullOrWhiteSpace(Name))
                throw new ArgumentException("Name cannot be empty.");

            if (!IsValidEmail(Email))
                throw new ArgumentException("Invalid email format.");

            this.Id = Id;
            this.Name = Name;
            this.Email = Email;
        }

        //Validate email format using a regular expression
        //Static as the class is abstracted and make an object from it
        public static bool IsValidEmail(string Email)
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

        //An override of the ToString Function To Print Personal Info
        public virtual string ToString()
        {
            return $"{Name} Info:\n___________\nID: {Id}\nEmail: {Email}";
        }

    }
}
