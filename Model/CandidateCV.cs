using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAn.Model
{
    public class CandidateCV
    {
        public string Username { get; set; }
        public string FullName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public bool Gender { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Position { get; set; }
        public string Salary { get; set; }
        public string Education { get; set; }
        public string Major { get; set; }
        public DateTime GraduationYear { get; set; }
        public string WorkExperience { get; set; }
        public string Skills { get; set; }
        public string Certifications { get; set; }

        public CandidateCV() { }
        public CandidateCV(string username, string fullName, DateTime dateOfBirth, bool gender, string email, string phone, string address, string position, string salary, string education, string major, DateTime graduationYear, string workExperience, string skills,  string certifications)
        {
            Username=username;
            FullName=fullName;
            DateOfBirth=dateOfBirth;
            Gender=gender;
            Email=email;
            Phone=phone;
            Address=address;
            Position=position;
            Salary=salary;
            Education=education;
            Major=major;
            GraduationYear=graduationYear;
            WorkExperience=workExperience;
            Skills=skills;
            Certifications=certifications;
        }
    }
}
