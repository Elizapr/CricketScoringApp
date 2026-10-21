using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace CricketScoringApp.Common
{
    public class FileSystemHelper
    {
        public static string GetDatabasePath(string rootPath, string databaseFileName)
        {
            return Path.Combine(rootPath, "db", databaseFileName);
        }
    }
}