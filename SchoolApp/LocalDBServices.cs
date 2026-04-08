using SchoolApp.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SchoolApp
{
    public class LocalDBServices
    {
        private const string DB_Name = "schoolapp_local_db_v4.db3";
        private readonly SQLiteAsyncConnection _connection;
        

        public LocalDBServices()
        {
            _connection = new SQLiteAsyncConnection(Path.Combine(FileSystem.AppDataDirectory, DB_Name));
            _connection.CreateTableAsync<Term>().Wait();
            _connection.CreateTableAsync<Course>().Wait();
            _connection.CreateTableAsync<Assessment>().Wait();


        }

        public async Task<List<Student>> GetStudents()
        {
            return await _connection.Table<Student>().ToListAsync();
        }

        public async Task<Student> GetStudentById(int id)
        {
            return await _connection.Table<Student>().Where(x => x.Id == id).FirstOrDefaultAsync();
        }

        public async Task Create(Student student)
        {
            await _connection.InsertAsync(student);
        }

        public async Task Update(Student student)
        {
            await _connection.UpdateAsync(student);
        }

        public async Task Delete(Student student)
        {
            await _connection.DeleteAsync(student);
        }

        public async Task<List<Term>> GetTerms()
        {
            return await _connection.Table<Term>().ToListAsync();
        }

        public async Task SaveTerm(Term term)
        {
            if (term.Id != 0)
                await _connection.UpdateAsync(term);
            else
                await _connection.InsertAsync(term);

        }

        public async Task DeleteTerm(Term term)
        {
            await _connection.DeleteAsync(term);
        }

        public async Task SeedData()
        {
            var count = await _connection.Table<Term>().CountAsync();

            if (count > 0)
                return; // already has data → do nothing

            await _connection.InsertAllAsync(new List<Term>
    {
        new Term
        {
            Title = "Term 1",
            StartDate = new DateTime(2026, 4, 5),
            EndDate = new DateTime(2026, 7, 5)
        },
        new Term
        {
            Title = "Term 2",
            StartDate = new DateTime(2026, 8, 5),
            EndDate = new DateTime(2026, 11, 5)
        },
        new Term
        {
            Title = "Term 3",
            StartDate = new DateTime(2026, 12, 5),
            EndDate = new DateTime(2027, 3, 5)
        }
        });
        }

        public async Task CreateTerm(Term term)
        {
            await _connection.InsertAsync(term);
        }

        public async Task UpdateTerm(Term term)
        {
            await _connection.UpdateAsync(term);
        }

        public async Task<Term> GetTermById(int id)
        {
            return await _connection.Table<Term>()
                .Where(t => t.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<List<Course>> GetCoursesByTerm(int termId)
        {
            return await _connection.Table<Course>()
                .Where(c => c.TermId == termId)
                .ToListAsync();
        }

        public async Task CreateCourse(Course course)
        {
            await _connection.InsertAsync(course);
        }

        public async Task UpdateCourse(Course course)
        {
            await _connection.UpdateAsync(course);
        }

        public async Task DeleteCourse(Course course)
        {
            await _connection.DeleteAsync(course);
        }

        public async Task<Course> GetCourseById(int id)
        {
            return await _connection.Table<Course>()
                .Where(c => c.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<List<Assessment>> GetAssessmentsByCourse(int courseId)
        {
            return await _connection.Table<Assessment>()
                .Where(a => a.CourseId == courseId)
                .ToListAsync();
        }

        public async Task SaveAssessment(Assessment a)
        {
            if (a.Id == 0)
                await _connection.InsertAsync(a);
            else
                await _connection.UpdateAsync(a);
        }

        public async Task DeleteAssessment(Assessment a)
        {
            await _connection.DeleteAsync(a);
        }

        public async Task<Assessment> GetAssessmentById(int id)
        {
            return await _connection.Table<Assessment>()
                .Where(a => a.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task CreateAssessment(Assessment assessment)
        {
            await _connection.InsertAsync(assessment);
        }

        public async Task UpdateAssessment(Assessment assessment)
        {
            await _connection.UpdateAsync(assessment);
        }

        

    }


}
