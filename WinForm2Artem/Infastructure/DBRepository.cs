using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinForm2Artem.Core;
using WinForm2Artem.UseCase;

namespace WinForm2Artem.Infastructure
{
    public class DBRepository : IRepository
    {
        public string _connetion = @$"Server=(localdb)\MSSQLLocalDB;Database=mongDB;Trusted_Connection=True;";
        public DBRepository()
        {
              
        }
        public async Task AddPerson(Person person)
        {
           using(var connetion = new SqlConnection(_connetion))
            {
                await connetion.OpenAsync();
                string insertAdd = @"INSERT INTO People(Name,Age,Photo)
                                 Values (@Name,@Age,@Photo)";
                await connetion.ExecuteAsync(insertAdd, new
                {
                    Name = person.Name,
                    Age = person.Age,
                    Photo = person.Photo
                });
                
            }
        }

        public async Task DeletePerson(int id)
        {
           using(var connetion = new SqlConnection(_connetion))
            {
               await connetion.OpenAsync();
                string insertDel = @"DELETE People
                                    WHERE Id = @Id";
                await connetion.ExecuteAsync(insertDel, new
                {
                    Id = id
                });
            }
        }

        public async  Task<List<Person>> GetAllPerson()
        {
            using (var connetion = new SqlConnection(_connetion))
            {
                await connetion.OpenAsync();
                string querySel = @"SELECT * FROM People";
                var people = await connetion.QueryAsync<Person>(querySel); 
                return people.ToList();
            }
        }
    }
}
