using PhoneBook.Core;
using PhoneBook.Models;
using PhoneBook.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Windows.Input;

namespace PhoneBook.ViewModels
{
    public class ContactsListViewModel : ObservableObject
    {
        private readonly IDialogService _dialogService;
        private readonly INavigationService _navigationService;
        private readonly IDbContextFactory<ApplicationContext> _contextFactory;

        public ObservableCollection<Contact> Contacts { get; }

        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set => Set(ref _name, value);
        }

        private string _phone = string.Empty;
        public string Phone
        {
            get => _phone;
            set => Set(ref _phone, value);
        }

        private Contact? _selectedContact;
        public Contact? SelectedContact
        {
            get => _selectedContact;
            set => Set(ref _selectedContact, value);
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand EditCommand { get; }

        public ContactsListViewModel(IDialogService dialogService, INavigationService navigationService, IDbContextFactory<ApplicationContext> contextFactory)
        {
            _dialogService = dialogService;
            _navigationService = navigationService;
            _contextFactory = contextFactory;

            try
            {
                // Чтение с использованием локального кратковременного контекста
                using (var context = _contextFactory.CreateDbContext())
                {
                    Contacts = new ObservableCollection<Contact>(context.Contacts.ToList());
                }
            }
            catch (System.Exception ex)
            {
                Contacts = new ObservableCollection<Contact>();

                _dialogService.ShowError(
                    $"Ошибка при чтении данных из БД. Убедитесь, что БД и таблица 'Contacts' созданы.\n\nДетали: {ex.Message}",
                    "Ошибка инициализации БД"
                );
            }

            AddCommand = new RelayCommand(AddContact, CanAddContact);
            DeleteCommand = new RelayCommand<Contact>(DeleteContact, CanDeleteContact);
            EditCommand = new RelayCommand<Contact>(EditContact, CanEditContact);
        }

        private void AddContact()
        {
            string digitsOnly = new string(Phone.Where(char.IsDigit).ToArray());

            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    // Проверка наличия дубликата в базе данных перед добавлением
                    bool duplicateExists = context.Contacts.AsEnumerable()
                        .Any(c => new string(c.Phone.Where(char.IsDigit).ToArray()) == digitsOnly);

                    if (duplicateExists)
                    {
                        _dialogService.ShowWarning("Контакт с таким номером уже существует!");
                        return;
                    }

                    var newContact = new Contact(Name, Phone);

                    context.Contacts.Add(newContact);
                    context.SaveChanges(); // Сохранение в БД

                    Contacts.Add(newContact); // Обновление UI коллекции
                }

                _dialogService.ShowInfo($"Контакт {Name} успешно добавлен.");

                Name = string.Empty;
                Phone = string.Empty;
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Не удалось добавить контакт: {ex.Message}");
            }
        }

        private bool CanAddContact()
        {
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Phone))
                return false;

            if (Phone.Any(char.IsLetter)) return false;

            string digitsOnly = new string(Phone.Where(char.IsDigit).ToArray());
            return digitsOnly.Length >= 10 && digitsOnly.Length <= 12;
        }

        private void DeleteContact(Contact? contact)
        {
            if (contact != null)
            {
                bool isConfirmed = _dialogService.ShowConfirmation($"Вы действительно хотите удалить контакт {contact.Name}?");
                if (isConfirmed)
                {
                    try
                    {
                        using (var context = _contextFactory.CreateDbContext())
                        {
                            // Находим сущность в новом контексте по первичному ключу
                            var contactToDelete = context.Contacts.Find(contact.Id);
                            if (contactToDelete != null)
                            {
                                context.Contacts.Remove(contactToDelete);
                                context.SaveChanges(); // Удаление из БД
                            }
                        }

                        Contacts.Remove(contact); // Обновление UI коллекции
                    }
                    catch (Exception ex)
                    {
                        _dialogService.ShowError($"Не удалось удалить контакт: {ex.Message}");
                    }
                }
            }
        }

        private bool CanDeleteContact(Contact? contact) => contact != null;

        private void EditContact(Contact? contact)
        {
            if (contact != null)
            {
                _navigationService.NavigateTo<ContactEditViewModel>(contact);
            }
        }

        private bool CanEditContact(Contact? contact) => contact != null;
    }
}