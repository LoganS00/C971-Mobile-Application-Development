using SQLite;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolApp
{
    [SQLite.Table("student")]
    public class Student
    {
        [PrimaryKey]
        [AutoIncrement]
        [SQLite.Column("id")]
        public int Id { get; set; }

        [SQLite.Column("student_name")]
        public string StudentName { get; set; }

        [SQLite.Column("mobile")]
        public string Mobile { get; set; }

        [SQLite.Column("email")]
        public string Email { get; set; }
    }
}
