using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperEscola
{
    public class Administrator : User
    {
        public Administrator(int number, string name, string nif, string email, string phoneNumber, string address, DateTime birthDay)
            : base(number, name, nif, email, phoneNumber, address, birthDay) { }
    }
}