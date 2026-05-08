using System.Collections.ObjectModel;
using System.Windows.Input;
using PhoneBook.Models;

namespace PhoneBook.ViewModels
{
    /// <summary>
    /// Главная ViewModel приложения. Содержит коллекцию контактов, свойства для ввода,
    /// команды добавления и удаления.
    /// </summary>
    public class MainViewModel : ObservableObject
    {
        // Коллекция с автоматическим обновлением UI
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

        // Команда добавления (без параметра)
        public ICommand AddCommand { get; }
        // Команда удаления (с параметром - выбранный контакт)
        public ICommand DeleteCommand { get; }

        public MainViewModel()
        {
            Contacts = new ObservableCollection<Contact>();

            AddCommand = new RelayCommand(AddContact, CanAddContact);
            DeleteCommand = new RelayCommand<object?>(DeleteContact, CanDeleteContact);
        }

        /// <summary>
        /// Логика добавления контакта: создаёт новый объект Contact, добавляет в коллекцию,
        /// очищает поля ввода.
        /// </summary>
        private void AddContact()
        {
            // Создаём контакт; валидация произойдёт в конструкторе
            Contact newContact = new Contact(Name.Trim(), Phone.Trim());
            Contacts.Add(newContact);

            // Очистка полей ввода
            Name = string.Empty;
            Phone = string.Empty;
        }

        /// <summary>
        /// Проверяет, можно ли добавить контакт. Должны быть заполнены оба поля и данные валидны.
        /// </summary>
        private bool CanAddContact()
        {
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Phone))
                return false;

            // Используем статический метод валидации из Contact (можно создать временный объект)
            try
            {
                var temp = new Contact(Name.Trim(), Phone.Trim());
                return temp.Validate(); // Лишний вызов, т.к. конструктор проверяет, но так явно
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Удаляет контакт, переданный в параметре (приходит из CommandParameter).
        /// </summary>
        private void DeleteContact(object? parameter)
        {
            if (parameter is Contact contact)
            {
                Contacts.Remove(contact);
                // Если удалённый контакт был выбран, сбрасываем выбранный
                if (SelectedContact == contact)
                    SelectedContact = null;
            }
        }

        /// <summary>
        /// Проверяет, можно ли удалить: параметр не null и является Contact.
        /// </summary>
        private bool CanDeleteContact(object? parameter)
        {
            return parameter is Contact;
        }
    }
}