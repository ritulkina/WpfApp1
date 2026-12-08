using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.Class
{
    internal class Department
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public List<Books> books { get; private set; }

        public Department(string name, string address)
        {
            books = new List<Books>();
            Name = name;
            Address = address;
        }
    }
}
