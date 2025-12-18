using CollegeLibraryApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollegeLibraryApp.Data
{
    public static class Db
    {
        public static CollegeLibraryEntities Create() => new CollegeLibraryEntities();
    }
}
