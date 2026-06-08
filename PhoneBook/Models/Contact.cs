using PhoneBook.Core;
using System;
using System.Linq;

namespace PhoneBook.Models
{
    public class Contact : ObservableObject
    {
        private int _id;
        private string _name = string.Empty;
        private string _phone = string.Empty;

        public int Id
        {
            get => _id;
            set => Set(ref _id, value);
        }

        public string Name
        {
            get => _name;
            set => Set(ref _name, value);
        }

        public string Phone
        {
            get => _phone;
            set => Set(ref _phone, value);
        }

        // Пустой конструктор необходим для EF Core
        public Contact()
        {
        }

        public Contact(string name, string phone)
        {
            Name = name;
            Phone = phone;

            if (!Validate())
            {
                throw new ArgumentException("Некорректные данные контакта.");
            }
        }

        public bool Validate()
        {
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Phone))
                return false;

            if (Phone.Any(char.IsLetter)) return false;

            string digitsOnly = new string(Phone.Where(char.IsDigit).ToArray());

            return digitsOnly.Length >= 10 && digitsOnly.Length <= 12;
        }
    }
}