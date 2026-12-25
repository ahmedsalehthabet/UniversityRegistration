using System;
using System.Collections.Generic;
using System.Text;
using UniversityRegistration.Models.Academics;
using UniversityRegistration.Models.People;
using UniversityRegistration.Registration;

namespace UniversityRegistration.Reports
{
    internal class Transcript
    {
        public void PrintTranscript(Student student, RegistrationService registrationService)//نجيب بيانات الطالب وتسجيلات الطالب والدرجات الخاصة بها
        {
            Console.WriteLine("Student Transcript");
            Console.WriteLine(".......................");
            Console.WriteLine("Student Name: "+student .Name);
            Console.WriteLine("Completed Courses: "+student.CompletedCoursesCount );
            for (int i = 0; i< registrationService.EnrollmentCount;i++)//يمر على كل التسجيلات 
            {
                Enrollment Enrollment = registrationService.GetEnrollment(i);//ويتاكد ان التسجيل يخص الطالب المطلوب
                if ( Enrollment.Student.Id == student.Id)
                {
                    string CourseName = Enrollment.Section.Course.Name;
                    Console.WriteLine("Course: " + CourseName);//هيطبع اسم الكورس
                   if(Enrollment.Grade != null)//لو الطالب متسجل وعنده درجة
                    {
                        Console.WriteLine("Grade: " + Enrollment.Grade.GradeLetter);
                    }
                   else
                        Console.WriteLine("Grade:In Progress" );


                }
            }
           
        }

    }

}
