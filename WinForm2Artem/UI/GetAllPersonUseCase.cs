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
    public class GetAllPersonUseCase
    {
        public IRepository repository {  get; set; }
        public GetAllPersonUseCase(IRepository rep)
        {
            repository = rep;
        }
        public async Task<List<Person>> Handler()
        {
           var getAll = await  repository.GetAllPerson();
            return getAll;
        }
    }
}
