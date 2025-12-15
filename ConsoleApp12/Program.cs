using System;
using System.Collections.Generic;

class BankCard
{
    public string PAN { get; set; }
    public string PIN { get; set; }
    public string CVC { get; set; }
    public string ExpireDate { get; set; }
    public decimal Balance { get; set; }

    public BankCard(string pan, string pin, string cvc, string expireDate, decimal balance)
    {
        PAN = pan;
        PIN = pin;
        CVC = cvc;
        ExpireDate = expireDate;
        Balance = balance;
    }
}

class Client
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public int Age { get; set; }
    public decimal Salary { get; set; }
    public BankCard bankAccount { get; set; }

    public Client(int id, string name, string surname, int age, decimal salary, BankCard card)
    {
        Id = id;
        Name = name;
        Surname = surname;
        Age = age;
        Salary = salary;
        bankAccount = card;
    }
}

class Operation
{
    public DateTime Time { get; set; }
    public string Information { get; set; }

    public Operation(string info)
    {
        Time = DateTime.Now;
        Information = info;
    }
}

class Bank
{
    public List<Client> Clients = new List<Client>();
    public List<Operation> Operations = new List<Operation>();

    public Client FindByPIN(string pin)
    {
        foreach (var client in Clients)
            if (client.bankAccount.PIN == pin)
                return client;
        return null;
    }

    public Client FindByPAN(string pan)
    {
        foreach (var client in Clients)
            if (client.bankAccount.PAN == pan)
                return client;
        return null;
    }

    public void showCardBalance(BankCard card)
    {
        Console.WriteLine($"Kart balansı: {card.Balance} AZN");
    }
}

class InsufficientBalanceException : Exception
{
    public InsufficientBalanceException(string message) : base(message) { }
}

class CardNotFoundException : Exception
{
    public CardNotFoundException(string message) : base(message) { }
}

class Program
{
    static Random random = new Random();

    static void Main()
    {
        Bank bank = new Bank();

        bank.Clients.Add(new Client(1, "Murad", "Rehimov", 25, 1500,
            new BankCard("1111222233334444", "1111", GenerateRandomCVC(), "06/2026", GenerateRandomBalance())));

        bank.Clients.Add(new Client(2, "Aysel", "Memmedova", 30, 2000,
            new BankCard("5555666677778888", "2222", GenerateRandomCVC(), "05/2025", GenerateRandomBalance())));

        bank.Clients.Add(new Client(3, "Kamran", "Hesenov", 28, 1800,
            new BankCard("9999000011112222", "3333", GenerateRandomCVC(), "12/2027", GenerateRandomBalance())));

        bank.Clients.Add(new Client(4, "Gunay", "Quliyeva", 35, 2500,
            new BankCard("1234432112344321", "4444", GenerateRandomCVC(), "08/2028", GenerateRandomBalance())));

        bank.Clients.Add(new Client(5, "Ruslan", "Ismayilov", 27, 1700,
            new BankCard("1010101010101010", "5555", GenerateRandomCVC(), "01/2029", GenerateRandomBalance())));

        while (true)
        {
            Console.Clear();
            Console.Write("PIN daxil edin: ");
            string pin = Console.ReadLine();

            Client activeClient = bank.FindByPIN(pin);

            if (activeClient == null)
            {
                Console.WriteLine("Bu PIN koduna uyğun kart tapılmadı!");
                Console.ReadKey();
                continue;
            }

            while (true)
            {
                Console.Clear();
                Console.WriteLine($"Xoş gəlmisiniz {activeClient.Name} {activeClient.Surname}");
                Console.WriteLine("1. Balansa bax");
                Console.WriteLine("2. Nağd pul çıxar");
                Console.WriteLine("3. Əməliyyatların siyahısı");
                Console.WriteLine("4. Kartdan-karta köçürmə");
                Console.WriteLine("5. Çıxış");
                Console.Write("Seçiminiz: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    bank.showCardBalance(activeClient.bankAccount);
                    bank.Operations.Add(new Operation("Balans yoxlanıldı"));
                    Console.ReadKey();
                }

                else if (choice == "2")
                {
                    Console.WriteLine("1. 10 AZN");
                    Console.WriteLine("2. 20 AZN");
                    Console.WriteLine("3. 50 AZN");
                    Console.WriteLine("4. 100 AZN");
                    Console.WriteLine("5. Digər");
                    Console.Write("Məbləğ seçin: ");

                    string s = Console.ReadLine();
                    decimal amount = 0;

                    switch (s)
                    {
                        case "1": amount = 10; break;
                        case "2": amount = 20; break;
                        case "3": amount = 50; break;
                        case "4": amount = 100; break;
                        case "5":
                            Console.Write("Məbləğ daxil edin: ");
                            amount = Convert.ToDecimal(Console.ReadLine());
                            break;
                    }

                    try
                    {
                        if (activeClient.bankAccount.Balance < amount)
                            throw new InsufficientBalanceException("Balans kifayət etmir!");

                        activeClient.bankAccount.Balance -= amount;
                        bank.Operations.Add(new Operation($"{amount} AZN çıxarıldı"));

                        Console.WriteLine("Pul uğurla verildi.");
                    }
                    catch (InsufficientBalanceException ex)
                    {
                        Console.WriteLine("Xəta: " + ex.Message);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Gözlənilməz xəta: " + ex.Message);
                    }

                    Console.ReadKey();
                }

                else if (choice == "3")
                {
                    Console.WriteLine("Əməliyyatların siyahısı:");
                    Console.WriteLine("1. Son 1 gün");
                    Console.WriteLine("2. Son 5 gün");
                    Console.WriteLine("3. Son 10 gün");
                    Console.WriteLine("4. Bütün əməliyyatlar");
                    Console.Write("Seçiminiz: ");

                    string filterChoice = Console.ReadLine();
                    DateTime filterDate = DateTime.Now;

                    switch (filterChoice)
                    {
                        case "1": filterDate = filterDate.AddDays(-1); break;
                        case "2": filterDate = filterDate.AddDays(-5); break;
                        case "3": filterDate = filterDate.AddDays(-10); break;
                        case "4": filterDate = DateTime.MinValue; break;
                        default: filterDate = DateTime.MinValue; break;
                    }

                    Console.WriteLine("\nƏməliyyatlar:");
                    foreach (var op in bank.Operations)
                    {
                        if (op.Time >= filterDate)
                            Console.WriteLine($"{op.Time}  -->  {op.Information}");
                    }

                    Console.ReadKey();
                }

                else if (choice == "4")
                {
                    Console.Write("Köçürüləcək kartın PIN kodunu daxil edin: ");
                    string targetPin = Console.ReadLine();

                    Client targetClient = bank.FindByPIN(targetPin);

                    if (targetClient == null)
                    {
                        Console.WriteLine("Bu PIN kodlu kart tapılmadı!");
                        Console.ReadKey();
                        continue;
                    }

                    if (targetClient.Id == activeClient.Id)
                    {
                        Console.WriteLine("Öz kartınıza köçürmə edə bilməzsiniz!");
                        Console.ReadKey();
                        continue;
                    }

                    Console.Write("Məbləğ daxil edin: ");
                    decimal amount = Convert.ToDecimal(Console.ReadLine());

                    try
                    {
                        if (activeClient.bankAccount.Balance < amount)
                            throw new InsufficientBalanceException("Balans kifayət etmir!");

                        activeClient.bankAccount.Balance -= amount;
                        targetClient.bankAccount.Balance += amount;

                        bank.Operations.Add(new Operation($"{amount} AZN {targetClient.Name} adlı istifadəçiyə köçürüldü"));

                        Console.WriteLine("Köçürmə uğurla tamamlandı!");
                    }
                    catch (InsufficientBalanceException ex)
                    {
                        Console.WriteLine("Xəta: " + ex.Message);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Gözlənilməz xəta: " + ex.Message);
                    }

                    Console.ReadKey();
                }

                else if (choice == "5")
                {
                    break;
                }
            }
        }
    }

    static string GenerateRandomCVC()
    {
        return random.Next(100, 1000).ToString();
    }

    static decimal GenerateRandomBalance()
    {
        return random.Next(100, 5000);
    }
}