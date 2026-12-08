using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperEscola
{
    public class Card
    {
        private decimal cd_balance;

        public string CardNumber { get; set; }
        public string Name { get; set; }
        public User UserNumber { get; set; }
        public List<Transaction> Transactions { get; } = new List<Transaction>();

        public decimal Balance
        {
            get => cd_balance;
            set
            {
                if (value < 0) throw new ArgumentException("O saldo não pode ser negativo.");
                cd_balance = value;
            }
        }

        public Card(string cardNumber, string name, User userNumber, decimal initialBalance = 0.00m)
        {
            CardNumber = cardNumber;
            Name = name;
            UserNumber = userNumber;
            Balance = initialBalance;
            if (initialBalance > 0)
                Transactions.Add(new Transaction(DateTime.Now, initialBalance, "Carga Inicial", initialBalance));
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("O valor do depósito tem de ser superior a zero.");
            Balance += amount;
            Transactions.Add(new Transaction(DateTime.Now, amount, "Depósito", Balance));
        }

        public void Pay(decimal amount, string description = "Pagamento")
        {
            if (amount <= 0) throw new ArgumentException("O valor do pagamento tem de ser superior a zero.");
            if (amount > Balance) throw new InvalidOperationException("Saldo insuficiente no cartão escolar.");
            Balance -= amount;
            Transactions.Add(new Transaction(DateTime.Now, amount, description, Balance));
        }
    }

    public class Transaction
    {
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; }
        public decimal ResultingBalance { get; set; }

        public Transaction(DateTime date, decimal amount, string type, decimal resultingBalance)
        {
            Date = date;
            Amount = amount;
            Type = type;
            ResultingBalance = resultingBalance;
        }

        public override string ToString() => $"{Date:dd/MM/yyyy HH:mm} - {Type}: {Amount:0.00}€ (Saldo: {ResultingBalance:0.00}€)";
    }
}