using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoVar5.Database
{
    internal static class ConnectionDb
    {
        public static owndemo5Entities db = new owndemo5Entities();
    }
    public static class CurrentUser
    {
        public static User user { get; set; }
    }
}
