using PhoneBook.Core;
using PhoneBook.Models;
using PhoneBook.Services;
using System;
using System.Linq;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;

namespace PhoneBook.ViewModels
{
    public class ContactEditViewModel : ObservableObject, INavigationAware
    {
        private readonly INavigationService _navigation;
        private readonly IDbContextFactory<ApplicationContext> _contextFactory;
        private readonly IDialogService _dialogService;
        private Contact _contact = null!;

        private string _editName = string.Empty;
        public string EditName
        {
            get => _editName;
            set => Set(ref _editName, value);
        }

        private string _editPhone = string.Empty;
        public string EditPhone
        {
            get => _editPhone;
            set => Set(ref _editPhone, value);
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        // Добавили IDialogService в конструктор, DI-контейнер передаст его автоматически
        public ContactEditViewModel(INavigationService navigation, IDbContextFactory<ApplicationContext> contextFactory, IDialogService dialogService)
        {
            _navigation = navigation;
            _contextFactory = contextFactory;
            _dialogService = dialogService;

            // Теперь кнопка "Сохранить" блокируется автоматически, если формат ввода некорректен
            SaveCommand = new RelayCommand(SaveContact, CanSaveContact);

            CancelCommand = new RelayCommand(
                () => _navigation.NavigateTo<ContactsListViewModel>());
        }

        private void SaveContact()
        {
            if (_contact != null)
            {
                string newName = EditName.Trim();
                string newPhone = EditPhone.Trim();

                string digitsOnly = new string(newPhone.Where(char.IsDigit).ToArray());

                try
                {
                    using (var context = _contextFactory.CreateDbContext())
                    {
                        // Проверяем дубликаты у других контактов в базе
                        var otherContacts = context.Contacts.AsEnumerable()
                            .Where(c => c.Id != _contact.Id)
                            .ToList();

                        bool duplicateExists = otherContacts.Any(c =>
                            new string(c.Phone.Where(char.IsDigit).ToArray()) == digitsOnly);

                        if (duplicateExists)
                        {
                            _dialogService.ShowWarning("Контакт с таким номером телефона уже существует у другого пользователя!");
                            return; // Прерываем сохранение
                        }

                        // Находим актуальную сущность в БД. Теперь она отслеживается контекстом.
                        var contactToUpdate = context.Contacts.Find(_contact.Id);
                        if (contactToUpdate != null)
                        {
                            // Переносим данные из UI в отслеживаемый объект
                            contactToUpdate.Name = newName;
                            contactToUpdate.Phone = newPhone;

                            // Сохраняем.
                            context.SaveChanges();

                            // Синхронизируем состояние оригинального объекта для UI
                            _contact.Name = newName;
                            _contact.Phone = newPhone;
                        }
                        else
                        {
                            _dialogService.ShowError("Редактируемый контакт не был найден в базе данных.");
                            return;
                        }
                    }
                }
                catch (Exception ex)
                {
                    _dialogService.ShowError($"Не удалось сохранить изменения: {ex.Message}");
                    return;
                }
            }
            _navigation.NavigateTo<ContactsListViewModel>();
        }

        // Логика блокировки кнопки "Сохранить" при неверном формате (буквы, неверная длина)
        private bool CanSaveContact()
        {
            if (string.IsNullOrWhiteSpace(EditName) || string.IsNullOrWhiteSpace(EditPhone))
                return false;

            if (EditPhone.Any(char.IsLetter))
                return false;

            string digitsOnly = new string(EditPhone.Where(char.IsDigit).ToArray());
            return digitsOnly.Length >= 10 && digitsOnly.Length <= 12;
        }

        public void OnNavigatedTo(object? parameter)
        {
            if (parameter is Contact c)
            {
                _contact = c;
                EditName = c.Name;
                EditPhone = c.Phone;
            }
        }
    }
}