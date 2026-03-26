using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinForm2Artem.Infastructure;
using WinForm2Artem.UseCase;

namespace WinForm2Artem.UI
{
    public class DeletePersonUseCase
    {
        public IRepository repository {  get; set; }
        public DeletePersonUseCase(IRepository rep)
        {
           repository = rep;
        }
        public async Task Handle(int id)
        {
            if(id > 0)
            await repository.DeletePerson(id);
            return;
        }
    }
}
