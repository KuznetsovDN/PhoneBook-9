using PhoneBook.ViewModels;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PhoneBook.Models
{
    /// <summary>
    /// Модель данных контакта. Реализует INotifyPropertyChanged унаследованным способом
    /// через ObservableObject. Содержит бизнес-логику валидации.
    /// </summary>
    public class Contact : ObservableObject
    {
        private string _name = string.Empty;
        private string _phone = string.Empty;

        /// <summary>
        /// Конструктор, проверяющий корректность данных. Если данные невалидны, выбрасывает исключение.
        /// </summary>
        public Contact(string name, string phone)
        {
            // Используем временные поля, чтобы проверка прошла до присвоения свойств.
            // Присвоим через свойства, которые вызовут Set и уведомления.
            Name = name;
            Phone = phone;

            if (!Validate())
                throw new ArgumentException("Некорректные данные контакта");
        }

        /// <summary>
        /// Имя контакта. При изменении уведомляет подписчиков.
        /// </summary>
        public string Name
        {
            get => _name;
            set => Set(ref _name, value);   // Set реализован в ObservableObject
        }

        /// <summary>
        /// Номер телефона. При изменении уведомляет подписчиков.
        /// </summary>
        public string Phone
        {
            get => _phone;
            set => Set(ref _phone, value);
        }

        /// <summary>
        /// Проверяет, что имя не пустое и телефон соответствует форматам:
        /// - +7XXXXXXXXXX (12 символов, начинается с +7, остальные цифры)
        /// - или строка только из цифр длиной не менее 10
        /// </summary>
        public bool Validate()
        {
            if (string.IsNullOrWhiteSpace(Name))
                return false;

            if (string.IsNullOrWhiteSpace(Phone))
                return false;

            // Формат с кодом страны: +7 и ровно 10 цифр
            if (Phone.StartsWith("+7"))
            {
                if (Phone.Length != 12)
                    return false;
                // Проверяем, что оставшиеся 10 символов - цифры
                for (int i = 2; i < Phone.Length; i++)
                    if (!char.IsDigit(Phone[i]))
                        return false;
                return true;
            }
            else
            {
                // Без кода страны: все символы цифры, длина >= 10
                if (Phone.Length < 10)
                    return false;
                foreach (char c in Phone)
                    if (!char.IsDigit(c))
                        return false;
                return true;
            }
        }
    }
}