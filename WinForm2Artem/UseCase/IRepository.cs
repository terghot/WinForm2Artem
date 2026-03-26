using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinForm2Artem.Core;

namespace WinForm2Artem.UseCase
{
    public interface IRepository
    {
        public Task AddPerson(Person person);
        public Task DeletePerson(int id);
        public Task<List<Person>> GetAllPerson();
    }
}
