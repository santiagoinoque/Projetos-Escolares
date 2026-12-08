using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SuperEscola
{
    public static class GeralValidation
    {
        public static bool Nif(string nif, User currentUser = null)
        {
            if (string.IsNullOrWhiteSpace(nif) || nif.Length != 9 || !nif.All(char.IsDigit)) return false;

            if (Data.studentsList.Any(s => s.Nif == nif && s != currentUser) ||
                Data.teachersList.Any(t => t.Nif == nif && t != currentUser) ||
                Data.administratorsList.Any(a => a.Nif == nif && a != currentUser)) return false;

            int somaNif = 0;
            for (int i = 0; i < 8; i++) somaNif += (nif[i] - '0') * (9 - i);
            int restNif = somaNif % 11;
            return ((restNif < 2) ? 0 : 11 - restNif) == (nif[8] - '0');
        }

        public static bool PhoneNumber(string phone, User currentUser = null)
        {
            if (string.IsNullOrWhiteSpace(phone) || phone.Length != 9 || !phone.All(char.IsDigit)) return false;
            if (Data.studentsList.Any(s => s.PhoneNumber == phone && s != currentUser) ||
                Data.teachersList.Any(t => t.PhoneNumber == phone && t != currentUser)) return false;

            char d1 = phone[0], d2 = phone[1];
            return d1 == '2' || (d1 == '9' && (d2 == '1' || d2 == '2' || d2 == '3' || d2 == '6'));
        }

        public static bool Email(string email, User currentUser = null)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            if (Data.studentsList.Any(s => s.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && s != currentUser) ||
                Data.teachersList.Any(t => t.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && t != currentUser)) return false;

            return Regex.IsMatch(email, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
        }

        public static bool InformationChange(string name, string email, string phone, string address, User currentUser = null)
        {
            return !string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(address) && Email(email, currentUser) && PhoneNumber(phone, currentUser);
        }
    }
}
