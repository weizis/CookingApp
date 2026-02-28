using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cooking.DbService
{
    internal class DbConnect
    {
        internal static string connectionStr = @"Server=localhost; Port=5432;
        DataBase=cooking; User Id=postgres;Password=minion";
    }
}
