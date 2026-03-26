using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinForm2Artem.Infastructure
{
    public class DBContext
    {
        public string _connetion = @$"Server=(localdb)\MSSQLLocalDB;Database=mongDB;Trusted_Connection=True;";
        public SqlConnection SqlCon()
        {
            using(var connetion = new SqlConnection(_connetion))
            {
                connetion.Open();
                return connetion;
            }
        }
    }
}
