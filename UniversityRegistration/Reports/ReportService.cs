using System;
using System.Collections.Generic;
using System.Text;
using UniversityRegistration.Models.Academics;
using UniversityRegistration.Registration;

namespace UniversityRegistration.Reports
{
    internal class ReportService
    {

        //دالة تطبع الشعب القريبة من الامتلاء ومصفوفة لعدد السكاشن اللي موجودة ونستقبل خدمة التسجيل عشان نعرف الطلاب المتسجلين
        public void PrintNearlyFullSections(Section[] sections, RegistrationService registrationService)
        {
            Console.WriteLine("NearlyFullSection");
            for (int i = 0; i < sections.Length; i++)//بنلف على السكاشن
            {
                int count = 0;
                for (int j = 0; j < registrationService.EnrollmentCount; j++)//بنلف على عمليات التسجيل
                {
                    //بنجيب التسجيل الحالي ونخزنه في نتغير اسمه 
                    Enrollment enrollment = registrationService.GetEnrollment(j);
                    if (enrollment.Section.Id == sections[i].Id)//هنقارن الشعبتين ببعض
                        count++;
                    //هنحسب نسبة الاماكن المحجوزة عدد الطلاب على سعة الشعبة*100
                    double percentage = (double)count / sections[i].Capacity * 100;
                    if (percentage >= 80)
                    {
                        Console.WriteLine(sections[i] + "-" + percentage + "%full");
                    }

                }

            }
               
        }



    }
}
