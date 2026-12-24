using System;
using System.Collections.Generic;
using System.Text;
using UniversityRegistration.Interfaces;
using UniversityRegistration.Models.Academics;
using UniversityRegistration.Models.People;
using UniversityRegistration.Utilities;

namespace UniversityRegistration.Registration
{
    public class WaitlistEntry : IPrintable
    {

        public Student Student { get; } 
        public Section Section { get; }
        public DateTime RequestedOn { get; }//علشان اعرف مين قبل مين ف طابور الطلب
                                            //يعني ال سجل ده بقيله قد اي مستني



        public WaitlistEntry(Student student, Section section)
        {
            InputValidator.ValidateObject(student, nameof(student));
            InputValidator.ValidateObject(section, nameof(section));

            //if (student == null)
            //    throw new ArgumentNullException(nameof(student));

            //if (section == null)
            //    throw new ArgumentNullException(nameof(section));

            Student = student;
            Section = section;



            RequestedOn = DateTime.Now; //بتساعدنا نعرف ترتيب دخول الطلاب لقائمة الانتظار
        }





        public string GetPrintableText()
         => $"Waiting: {Student.Name} for {Section} since {RequestedOn:g}";


        public override string ToString() => GetPrintableText();
    }
}
