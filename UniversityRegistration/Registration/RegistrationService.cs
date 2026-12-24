using System;
using UniversityRegistration.Exceptions;
using UniversityRegistration.Models.Academics;
using UniversityRegistration.Models.People;

namespace UniversityRegistration.Registration
{
    public class RegistrationService
    {
        private const int MaxEnrollments = 100;
        private const int MaxWaitlist = 30;


        // هحجز مكان بالعدد الكلي الي يقدر يسجل
        private Enrollment[] _enrollments = new Enrollment[MaxEnrollments];
        private int _enrollmentCount; //هعد اللي سجلو بالفعل


        //هحجز مكان بالعدد الكلي اللي يقدر يبقي ويت
        private WaitlistEntry[] _waitlist = new WaitlistEntry[MaxWaitlist];
        private int _waitlistCount;// هيعدلي كم حد ويت


        //ده علشان موديول 3 هيستخدمه لم ياجي يسحب المعدل الترامكمي
        public int EnrollmentCount => _enrollmentCount;
        public Enrollment GetEnrollment(int index) => _enrollments[index];





        #region Methods used in register or drop


        // helper methods
        // بعرف كم حد مسجل ف السكشن
        private int CountEnrolled(Section section)
        {
            int count = 0;
            for (int i = 0; i < _enrollmentCount; i++)
            {
                if (_enrollments[i].Section.Id == section.Id) count++;
            }
            return count;
        }





        //الريجيستر تستخدمه علشان تتاكد إنه مش مسجّل قبل كده ولو مسجل
        // تعرف تحذف أنهي خانة  
        private int FindEnrollment(Student student, Section section)
        {
            for (int i = 0; i < _enrollmentCount; i++)
            {
                if (_enrollments[i].Student.Id == student.Id &&
                    _enrollments[i].Section.Id == section.Id)
                    return i;
            }
            return -1; // مش مسجل 
        }





        //لو هحذف وعلشان هي اراي هعمل ازاحه
        private void RemoveEnrollmentAt(int index)
        {
            for (int i = index; i < _enrollmentCount - 1; i++)
                _enrollments[i] = _enrollments[i + 1];
            _enrollmentCount--;//دي ال بعمل بها الازاحه 
        }



        //علشان اول طالب ف الانتظار يروح ياخد كرسي
        private void PromoteFirstWaiting(Section section)
        {
            for (int i = 0; i < _waitlistCount; i++)
            {
                if (_waitlist[i].Section.Id != section.Id) continue; // ده مستني سيشكن غيري هسيبه

                Student next = _waitlist[i].Student;
                for (int j = i; j < _waitlistCount - 1; j++)
                    _waitlist[j] = _waitlist[j + 1];
                _waitlistCount--;

                _enrollments[_enrollmentCount++] = new Enrollment(next, section);
                return;
            }

        }

        #endregion





        #region roles  // التسجيل هيعدي عليهم كلهم لو تمم يسجل او يحطه انتظار غير كده لا

        //roles
        private void CheckPrerequisites(Student student, Section section)
        {
            foreach (Course required in section.Course.Prerequisites)
            {
                bool done = false;
                foreach (Course c in student.CompletedCourses)
                {
                    if (c.Id == required.Id) done = true;
                }

                if (!done)
                    throw new PrerequisiteNotMetException($"Missing prerequisite: {required.Code}.");
            }
        }




        private void CheckTimeConflict(Student student, Section section)
        {
            for (int i = 0; i < _enrollmentCount; i++)
            {
                if (_enrollments[i].Student.Id == student.Id &&
                    _enrollments[i].Section.ConflictsWith(section))
                    throw new TimeConflictException("This section conflicts with another one.");
            }
        }





        private void CheckCreditLimit(Student student, Section section)
        {
            int total = section.Course.CreditHours;
            for (int i = 0; i < _enrollmentCount; i++)
            {
                if (_enrollments[i].Student.Id == student.Id)
                    total += _enrollments[i].Section.Course.CreditHours;
            }

            if (total > student.MaximumCreditHours)
                throw new CreditLimitException($"Credit limit exceeded ({total}/{student.MaximumCreditHours}).");
        }





        #endregion



        #region Register or drop student

        // true = enrolled, false = added to the waiting list
        public bool Register(Student student, Section section)
        {
            if (FindEnrollment(student, section) >= 0)
                throw new DuplicateEnrollmentException("Student is already enrolled in this section.");

            CheckPrerequisites(student, section);
            CheckTimeConflict(student, section);
            CheckCreditLimit(student, section);

            if (CountEnrolled(section) < section.Capacity)
            {
                _enrollments[_enrollmentCount++] = new Enrollment(student, section);
                return true;
            }

            _waitlist[_waitlistCount++] = new WaitlistEntry(student, section);
            return false;
        }


        public void Drop(Student student, Section section)
        {
            int index = FindEnrollment(student, section);
            if (index < 0)
                throw new RegistrationException("Student is not enrolled in this section.");

            RemoveEnrollmentAt(index);
            PromoteFirstWaiting(section);
        }
        #endregion









    }
}