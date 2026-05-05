using System.Collections.Generic;

namespace BankDirectory
{
    public class Bank
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Ownership { get; set; }
        public string Status { get; set; }
        public double DepositRate { get; set; }
        public double CreditRate { get; set; }

        public Bank()
        {
        }

        public Bank(int id, string name, string address, string ownership, string status, double depositRate, double creditRate)
        {
            Id = id;
            Name = name;
            Address = address;
            Ownership = ownership;
            Status = status;
            DepositRate = depositRate;
            CreditRate = creditRate;
        }
    }

    public class Client
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string ServiceType { get; set; }

        public Client()
        {
        }

        public Client(int id, string fullName, string phone, string serviceType)
        {
            Id = id;
            FullName = fullName;
            Phone = phone;
            ServiceType = serviceType;
        }
    }

    public class ClientBank
    {
        public int ClientId { get; set; }
        public int BankId { get; set; }

        public ClientBank()
        {
        }

        public ClientBank(int clientId, int bankId)
        {
            ClientId = clientId;
            BankId = bankId;
        }
    }

    public class StorageData
    {
        public List<Bank> Banks { get; set; } = new List<Bank>();
        public List<Client> Clients { get; set; } = new List<Client>();
        public List<ClientBank> ClientBanks { get; set; } = new List<ClientBank>();
        public int NextBankId { get; set; }
        public int NextClientId { get; set; }
    }
}