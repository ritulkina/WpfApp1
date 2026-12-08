using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.Class
{
    internal abstract class User
    {
        public string Name { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }

        public abstract void LogIn();
        public void LogOut()
        {

        }
    }
}
