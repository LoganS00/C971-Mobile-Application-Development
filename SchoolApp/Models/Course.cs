using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace SchoolApp.Models
{
    public class Course
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int TermId { get; set; } // links to term

        public string Name { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public string Status {  get; set; }


        public string InstructorName { get; set; }
        public string InstructorPhone { get; set; }
        public string InstructorEmail { get; set; }

        public DateTime DueDate { get; set; }

        public string Notes { get; set; }

        // alerts
        public bool NotifyStart { get; set; }
        public bool NotifyEnd { get; set; }

        [Ignore]
        public List<Assessment> Assessments { get; set; }

    }
}
