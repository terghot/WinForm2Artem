using Azure.Identity;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinForm2Artem.Core;
using WinForm2Artem.Infastructure;
using WinForm2Artem.UseCase;

namespace WinForm2Artem.UI
{
    public class AddPersonUseCase
    {
        public IRepository repository {  get; set; }
        public AddPersonUseCase(IRepository rep)
        {
            repository = rep;
        }
        public async Task Handle(Person person)
        {
            try
            {
                if (person != null)
                  await repository.AddPerson(person);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
           
        }
    }
}
