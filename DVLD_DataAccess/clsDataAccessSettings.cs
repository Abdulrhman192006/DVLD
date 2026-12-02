using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Configuration;


static class clsDataAccessSettings
{

    public static string ConnectionString = ConfigurationManager.ConnectionStrings["DVLD"].ConnectionString;
}

