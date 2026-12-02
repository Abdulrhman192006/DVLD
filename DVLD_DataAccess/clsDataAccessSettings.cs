using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Configuration;


static class clsDataAccessSettings
{

    private const string ConnectionStringName = "DVLD";

    public static readonly string ConnectionString =
        ConfigurationManager.ConnectionStrings[ConnectionStringName]
        ?.ConnectionString
        ?? throw new ConfigurationErrorsException(
            $"Connection string '{ConnectionStringName}' was not found.");
}

