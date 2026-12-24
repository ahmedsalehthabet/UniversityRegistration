using System;
using UniversityRegistration.Interfaces;
using UniversityRegistration.Utilities;

namespace UniversityRegistration.Models.Academics
{
    public class Term : IIdentifiable
    {
        // Properties
        public int Id { get; }
        public string Name { get; }
        public DateTime StartDate { get; }
        public DateTime EndDate { get; }

        // Constructor
        public Term(int id, string name, DateTime startDate, DateTime endDate)
        {
            InputValidator.ValidatePositiveNumber(id, nameof(Id));
            InputValidator.ValidateRequiredString(name, nameof(Name));
            InputValidator.ValidateDate(startDate, endDate);

            Id = id;
            Name = name;
            StartDate = startDate;
            EndDate = endDate;
        }

        // Overrides ToString
        public override string ToString()
        {
            return $"Term ID: {Id}\n" +
                   $"Name: {Name}\n" +
                   $"Start Date: {StartDate:d}\n" +
                   $"End Date: {EndDate:d}";
        }
    }
}
