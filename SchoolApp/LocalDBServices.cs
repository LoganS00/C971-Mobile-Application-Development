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
        private const string DB_Name = "schoolapp_local_db.db3";
        private readonly SQLiteAsyncConnection _connection;

        public LocalDBServices()
        {
            _connection = new SQLiteAsyncConnection(Path.Combine(FileSystem.AppDataDirectory, DB_Name));
            _connection.CreateTableAsync<Term>();

        }

        public async Task<List<Student>> GetStudents()
        {
            return await _connection.Table<Student>().ToListAsync();
        }

        public async Task<Student> GetById(int id)
        {
            return await _connection.Table<Student>().Where ( x => x.Id == id).FirstOrDefaultAsync();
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
            var terms = await _connection.Table<Term>().ToListAsync();

            if (!terms.Any(t => t.Title == "Term 1"))
            {
                await _connection.InsertAsync(new Term
                {
                    Title = "Term 1",
                    StartDate = DateTime.Now,
                    EndDate = DateTime.Now.AddMonths(3)
                });
            }

            if (!terms.Any(t => t.Title == "Term 2"))
            {
                await _connection.InsertAsync(new Term
                {
                    Title = "Term 2",
                    StartDate = DateTime.Now.AddMonths(4),
                    EndDate = DateTime.Now.AddMonths(7)
                });
            }

            if (!terms.Any(t => t.Title == "Term 3"))
            {
                await _connection.InsertAsync(new Term
                {
                    Title = "Term 3",
                    StartDate = DateTime.Now.AddMonths(8),
                    EndDate = DateTime.Now.AddMonths(11)
                });
            }
        }
    }


}
