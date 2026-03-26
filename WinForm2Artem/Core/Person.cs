using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinForm2Artem.Core
{
    public class Person
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Photo { get; set; }
        public Person(string name, int age, string photo)
        {
            Name = name;
            Age = age;
            Photo = photo;
            
        }
        public Person()
        {
            
        }
    }
}
