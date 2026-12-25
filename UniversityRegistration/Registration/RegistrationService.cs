using UniversityRegistration.DTOs;
using UniversityRegistration.Exceptions;
using UniversityRegistration.Grading;
using UniversityRegistration.Models.Academics;
using UniversityRegistration.Models.People;
using UniversityRegistration.Persistence;
using UniversityRegistration.Utilities;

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

        public int WaitlistCount => _waitlistCount;
        public WaitlistEntry GetWaitlistEntry(int index) => _waitlist[index];



        //-------------------------------------------------------------------------------//
        //------------------------------// Services Part \\------------------------------//
        //-------------------------------------------------------------------------------//


        // ================= Roles =================

        #region roles  // التسجيل هيعدي عليهم كلهم لو تمم يسجل او يحطه انتظار غير كده لا

        //roles
        public int CountEnrolled(Section section)
        {
            int count = 0;

            for (int i = 0; i < _enrollmentCount; i++)
                if (_enrollments[i].Section.Id == section.Id) count++;

            return count;
        }

        private int FindEnrollment(Student student, Section section)
        {
            for (int i = 0; i < _enrollmentCount; i++)
                if (_enrollments[i].Student.Id == student.Id &&
                    _enrollments[i].Section.Id == section.Id)
                    return i;

            return -1;
        }

        private int FindWaitlistEntry(Student student, Section section)
        {
            for (int i = 0; i < _waitlistCount; i++)
                if (_waitlist[i].Student.Id == student.Id &&
                    _waitlist[i].Section.Id == section.Id)
                    return i;

            return -1;
        }

        private void ValidateRegistration(Student student, Section section)
        {
            if (FindEnrollment(student, section) >= 0)
                throw new DuplicateEnrollmentException(
                    "Student is already enrolled in this section.");

            if (FindWaitlistEntry(student, section) >= 0)
                throw new RegistrationException(
                    "Student is already in the waitlist.");

            foreach (Course required in section.Course.Prerequisites)
            {
                bool done = false;

                foreach (Course course in student.CompletedCourses)
                    if (course.Id == required.Id) done = true;

                if (!done)
                    throw new PrerequisiteNotMetException(
                        $"Missing prerequisite: {required.Code}.");
            }

            for (int i = 0; i < _enrollmentCount; i++)
                if (_enrollments[i].Student.Id == student.Id &&
                    _enrollments[i].Section.ConflictsWith(section))
                    throw new TimeConflictException(
                        "This section conflicts with another one.");

            int totalHours = section.Course.CreditHours;

            for (int i = 0; i < _enrollmentCount; i++)
                if (_enrollments[i].Student.Id == student.Id)
                    totalHours += _enrollments[i].Section.Course.CreditHours;

            if (totalHours > student.MaximumCreditHours)
                throw new CreditLimitException(
                    $"Credit limit exceeded ({totalHours}/{student.MaximumCreditHours}).");
        }

        public int GetCurrentCreditHours(Student student)
        {
            int totalHours = 0;

            for (int i = 0; i < _enrollmentCount; i++)
                if (_enrollments[i].Student.Id == student.Id)
                    totalHours += _enrollments[i].Section.Course.CreditHours;

            return totalHours;
        }

        #endregion

        // ================= Register or drop student =================

        #region Register or drop student

        public bool Register(Student student, Section section)
        {
            ValidateRegistration(student, section);

            if (CountEnrolled(section) < section.Capacity)
            {
                if (_enrollmentCount >= MaxEnrollments)
                    throw new RegistrationException("Enrollment storage is full.");

                _enrollments[_enrollmentCount++] = new Enrollment(student, section);
                return true;
            }

            if (_waitlistCount >= MaxWaitlist)
                throw new RegistrationException("Waitlist is full.");

            _waitlist[_waitlistCount++] = new WaitlistEntry(student, section);
            return false;
        }

        public void AddToWaitlist(Student student, Section section)
        {
            ValidateRegistration(student, section);

            if (CountEnrolled(section) < section.Capacity)
                throw new RegistrationException(
                    "This section has available seats. Register directly instead.");

            if (_waitlistCount >= MaxWaitlist)
                throw new RegistrationException("Waitlist is full.");

            _waitlist[_waitlistCount++] = new WaitlistEntry(student, section);
        }

        public void Drop(Student student, Section section)
        {
            int index = FindEnrollment(student, section);

            if (index < 0)
                throw new RegistrationException(
                    "Student is not enrolled in this section.");

            for (int i = index; i < _enrollmentCount - 1; i++)
                _enrollments[i] = _enrollments[i + 1];

            _enrollments[--_enrollmentCount] = null;

           


            for (int i = 0; i < _waitlistCount; i++)
            {
                if (_waitlist[i].Section.Id != section.Id) continue;

                Student next = _waitlist[i].Student;

                for (int j = i; j < _waitlistCount - 1; j++)
                    _waitlist[j] = _waitlist[j + 1];

                _waitlist[--_waitlistCount] = null;

                _enrollments[_enrollmentCount++] = new Enrollment(next, section);
                break;
            }
        }

        public void RemoveFromWaitlist(Student student, Section section)
        {
            int index = FindWaitlistEntry(student, section);

            if (index < 0)
                throw new RegistrationException(
                    "Student is not in the waitlist.");

            for (int i = index; i < _waitlistCount - 1; i++)
                _waitlist[i] = _waitlist[i + 1];

            _waitlist[--_waitlistCount] = null;
        }

        #endregion


        // ================= Enrollment Persistence =================
        #region Enrollment

        public EnrollmentDto[] ExportEnrollments()
        {
            EnrollmentDto[] dtos = new EnrollmentDto[_enrollmentCount];

            for (int i = 0; i < _enrollmentCount; i++)
            {
                dtos[i] = new EnrollmentDto
                {
                    Id = _enrollments[i].Id,
                    StudentId = _enrollments[i].Student.Id,
                    SectionId = _enrollments[i].Section.Id,
                    EnrolledOn = _enrollments[i].EnrolledOn,
                    GradeLetter = _enrollments[i].Grade?.GradeLetter
                };
            }

            return dtos;
        }

        public void SaveEnrollments(JsonDataStore store)
        {
            EnrollmentDto[] dtos = ExportEnrollments();

            store.Save("Enrollments.json", dtos);
        }

        public void RestoreEnrollments(
            EnrollmentDto[] dtos,
            UndergraduateStudent[] undergraduateStudents,
            GraduateStudent[] graduateStudents,
            Section[] sections)
        {
            if (dtos.Length > MaxEnrollments)
                throw new InvalidOperationException
                    ("Maximum enrollment limit exceeded.");

            _enrollments = new Enrollment[MaxEnrollments];
            _enrollmentCount = 0;

            for (int i = 0; i < dtos.Length; i++)
            {
                Student? student = null;

                // Search in Undergraduate Students
                for (int j = 0; j < undergraduateStudents.Length; j++)
                {
                    if (undergraduateStudents[j].Id == dtos[i].StudentId)
                    {
                        student = undergraduateStudents[j];
                        break;
                    }
                }

                // Search in Graduate Students
                if (student == null)
                {
                    for (int j = 0; j < graduateStudents.Length; j++)
                    {
                        if (graduateStudents[j].Id == dtos[i].StudentId)
                        {
                            student = graduateStudents[j];
                            break;
                        }
                    }
                }

                // Search for Section
                Section? section = null;

                for (int j = 0; j < sections.Length; j++)
                {
                    if (sections[j].Id == dtos[i].SectionId)
                    {
                        section = sections[j];
                        break;
                    }
                }

                if (student == null || section == null)
                    throw new InvalidOperationException(
                        "Student or Section not found for an Enrollment.");

                // Recreate Enrollment
                Enrollment enrollment = new Enrollment(
                    dtos[i].Id,
                    student,
                    section,
                    dtos[i].EnrolledOn
                );

                // Restore Grade if it exists
                if (dtos[i].GradeLetter.HasValue)
                {
                    Grade grade = new Grade
                    {
                        GradeLetter = dtos[i].GradeLetter.Value
                    };

                    enrollment.AssignGrade(grade);
                }

                _enrollments[_enrollmentCount++] = enrollment;
            }

            IdGenerator.InitializeEnrollmentIds(
                GetEnrollments()
            );
        }

        public Enrollment[] GetEnrollments()
        {
            Enrollment[] enrollments = new Enrollment[_enrollmentCount];

            for (int i = 0; i < _enrollmentCount; i++)
            {
                enrollments[i] = _enrollments[i];
            }

            return enrollments;
        }

        #endregion



        // ================= Waitlist Persistence =================
        #region Waitlist

        public WaitlistDto[] ExportWaitlist()
        {
            WaitlistDto[] dtos = new WaitlistDto[_waitlistCount];

            for (int i = 0; i < _waitlistCount; i++)
                dtos[i] = new WaitlistDto
                {
                    StudentId = _waitlist[i].Student.Id,
                    SectionId = _waitlist[i].Section.Id
                };

            return dtos;
        }

        public void SaveWaitlist(JsonDataStore store)
        {
            store.Save("Waitlist.json", ExportWaitlist());
        }

        public void RestoreWaitlist(
            WaitlistDto[] dtos,
            UndergraduateStudent[] undergraduateStudents,
            GraduateStudent[] graduateStudents,
            Section[] sections)
        {
            if (dtos.Length > MaxWaitlist)
                throw new InvalidOperationException(
                    "Maximum waitlist limit exceeded.");

            _waitlist = new WaitlistEntry[MaxWaitlist];
            _waitlistCount = 0;

            foreach (WaitlistDto dto in dtos)
            {
                Student student = null;
                Section section = null;

                foreach (UndergraduateStudent s in undergraduateStudents)
                    if (s.Id == dto.StudentId)
                    {
                        student = s;
                        break;
                    }

                if (student == null)
                    foreach (GraduateStudent s in graduateStudents)
                        if (s.Id == dto.StudentId)
                        {
                            student = s;
                            break;
                        }

                foreach (Section s in sections)
                    if (s.Id == dto.SectionId)
                    {
                        section = s;
                        break;
                    }

                if (student == null || section == null)
                    throw new InvalidOperationException(
                        "Student or Section not found for a Waitlist entry.");

                _waitlist[_waitlistCount++] = new WaitlistEntry(student, section);
            }
        }

        #endregion

    }
}