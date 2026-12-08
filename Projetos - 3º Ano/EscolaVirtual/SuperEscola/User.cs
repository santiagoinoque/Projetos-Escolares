using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperEscola
{
    public abstract class User
    {
        private int u_userNumber;
        private string u_name;
        private string u_nif;
        private string u_email;
        private string u_phoneNumber;
        private string u_address;
        private DateTime u_birthDay;

        public int Number { get => u_userNumber; set => u_userNumber = value; }
        public string Name
        {
            get => u_name;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("O nome não pode estar vazio.");
                u_name = value;
            }
        }
        public string Nif
        {
            get => u_nif;
            set
            {
                if (GeralValidation.Nif(value, this)) u_nif = value;
                else throw new ArgumentException("NIF inválido ou já existente no sistema.");
            }
        }
        public string Email
        {
            get => u_email;
            set
            {
                if (GeralValidation.Email(value, this)) u_email = value;
                else throw new ArgumentException("Email inválido ou já existente no sistema.");
            }
        }
        public string PhoneNumber
        {
            get => u_phoneNumber;
            set
            {
                if (GeralValidation.PhoneNumber(value, this)) u_phoneNumber = value;
                else throw new ArgumentException("Número de telefone inválido ou já existente.");
            }
        }
        public string Address { get => u_address; set => u_address = value; }
        public DateTime BirthDay { get => u_birthDay; set => u_birthDay = value; }

        protected User(int number, string name, string nif, string email, string phoneNumber, string address, DateTime birthDay)
        {
            Number = number;
            Name = name;
            Nif = nif;
            Email = email;
            PhoneNumber = phoneNumber;
            Address = address;
            BirthDay = birthDay;
        }

        public override string ToString() => $"{Name} (No. {Number})";
    }
}