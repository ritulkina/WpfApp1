using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.Class
{
    internal class Client : User
    {
        public override void LogIn()
        {
            new client().Show();
        }
    }
}
