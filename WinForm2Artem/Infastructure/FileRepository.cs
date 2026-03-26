using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WinForm2Artem.Core;
using WinForm2Artem.UseCase;

namespace WinForm2Artem.Infastructure
{
    public class FileRepository : IRepository
    {
        public string Path {  get; set; }
        public JsonSerializerOptions Options {  get; set; }
        public List<Person> list { get; set; }
        public FileRepository()
        {
            Path = "C:\\Source\\WinForm2Artem.txt";
            Options  = new JsonSerializerOptions
           {
              WriteIndented = true
           };
            
        }
        
        public async Task AddPerson(Person person)
        {
            list = new List<Person>();
            using(FileStream fs = new FileStream(Path,FileMode.OpenOrCreate))
            {
                byte[] buffer = new byte[fs.Length];
                await fs.ReadAsync(buffer, 0, buffer.Length);
                list =JsonSerializer.Deserialize<List<Person>>(buffer);
                person.Id = list.Count + 1;
                list.Add(person);

            }

            using (FileStream fsWrite = new FileStream(Path, FileMode.Truncate))
            {
                var stringPerson =JsonSerializer.Serialize(list, Options);
                var buffer = Encoding.UTF8.GetBytes(stringPerson);
                fsWrite.Write(buffer, 0, buffer.Length);
            }
        }

        public async Task DeletePerson(int id)
        {
            list = new List<Person>();
            using (FileStream fs = new FileStream(Path, FileMode.OpenOrCreate))
            {
                byte[] buffer = new byte[fs.Length];
                await fs.ReadAsync(buffer, 0, buffer.Length);
                list = JsonSerializer.Deserialize<List<Person>>(buffer);
                list = list.Where(c => c.Id != id).ToList();

            }

            using (FileStream fsWrite = new FileStream(Path, FileMode.Truncate))
            {
                var stringPerson = JsonSerializer.Serialize(list, Options);
                var buffer = Encoding.UTF8.GetBytes(stringPerson);
                await fsWrite.WriteAsync(buffer, 0, buffer.Length);
            }
        }

        public async Task<List<Person>> GetAllPerson()
        {
           list = new List<Person>();
            using (FileStream fs = new FileStream(Path, FileMode.OpenOrCreate))
            {
                byte[] buffer = new byte[fs.Length];
                await fs.ReadAsync(buffer, 0, buffer.Length);
                list = JsonSerializer.Deserialize<List<Person>>(buffer);
            }

            using (FileStream fsWrite = new FileStream(Path, FileMode.Truncate))
            {
                var stringPerson = JsonSerializer.Serialize(list, Options);
                var buffer = Encoding.UTF8.GetBytes(stringPerson);
                await fsWrite.WriteAsync(buffer, 0, buffer.Length);
            }
            return list;
        }
    }
}
