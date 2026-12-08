using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperEscola
{
    public class PendingChange
    {
        public int UserId { get; set; }
        public string UserNIF { get; set; }
        public string UserType { get; set; }
        public string FieldName { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public DateTime RequestDate { get; set; }
        public string Status { get; set; }

        public PendingChange()
        {
            RequestDate = DateTime.Now;
            Status = "Pendente";
        }

        public static void AdicionarPedidoAlteracao(int userId, string userNIF, string userType, string fieldName, string oldValue, string newValue)
        {
            if (string.IsNullOrWhiteSpace(fieldName) || string.IsNullOrWhiteSpace(newValue))
                throw new ArgumentException("Campos obrigatórios em falta.");

            if (Data.PendingChanges.Any(p => p.UserNIF == userNIF && p.FieldName.Equals(fieldName, StringComparison.OrdinalIgnoreCase) && p.Status == "Pendente"))
                throw new InvalidOperationException("Já existe um pedido pendente para este campo.");

            Data.PendingChanges.Add(new PendingChange
            {
                UserId = userId,
                UserNIF = userNIF,
                UserType = userType,
                FieldName = fieldName,
                OldValue = oldValue,
                NewValue = newValue
            });
        }

        public void Aprovar()
        {
            if (Status != "Pendente") throw new InvalidOperationException("Apenas pedidos pendentes podem ser aprovados.");

            User u = (User)Data.studentsList.FirstOrDefault(s => s.Nif == UserNIF) ?? Data.teachersList.FirstOrDefault(t => t.Nif == UserNIF);
            if (u == null) throw new InvalidOperationException("Utilizador não encontrado.");

            switch (FieldName.Trim().ToLower())
            {
                case "nome": u.Name = NewValue; break;
                case "email":
                    if (!GeralValidation.Email(NewValue, u)) throw new InvalidOperationException("Email inválido.");
                    u.Email = NewValue; break;
                case "telefone":
                    if (!GeralValidation.PhoneNumber(NewValue, u)) throw new InvalidOperationException("Telefone inválido.");
                    u.PhoneNumber = NewValue; break;
                case "morada": u.Address = NewValue; break;
            }
            Status = "Aprovado";
        }

        public void Rejeitar() => Status = "Rejeitado";
    }
}
