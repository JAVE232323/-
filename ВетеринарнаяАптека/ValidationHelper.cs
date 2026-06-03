using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ВетеринарнаяАптека
{
    public static class ValidationHelper
    {
        /// <summary>
        /// Проверяет, что целое число больше нуля.
        /// </summary>
        public static bool IsPositiveInt(int value, string fieldName, out string errorMessage)
        {
            if (value <= 0)
            {
                errorMessage = $"Поле '{fieldName}' должно быть положительным числом (больше 0).";
                return false;
            }
            errorMessage = null;
            return true;
        }

        /// <summary>
        /// Проверяет, что десятичное число больше нуля.
        /// </summary>
        public static bool IsPositiveDecimal(decimal value, string fieldName, out string errorMessage)
        {
            if (value <= 0)
            {
                errorMessage = $"Поле '{fieldName}' должно быть положительным (больше 0).";
                return false;
            }
            errorMessage = null;
            return true;
        }

        /// <summary>
        /// Проверяет, что дата не является минимальной и не превышает разумный предел (например, год 2100).
        /// </summary>
        public static bool IsValidDate(DateTime date, string fieldName, out string errorMessage, bool allowFuture = true)
        {
            if (date == DateTime.MinValue)
            {
                errorMessage = $"Поле '{fieldName}' не заполнено или имеет недопустимую дату.";
                return false;
            }
            if (!allowFuture && date > DateTime.Now)
            {
                errorMessage = $"Поле '{fieldName}' не может быть в будущем.";
                return false;
            }
            if (date.Year > 2100)
            {
                errorMessage = $"Поле '{fieldName}' содержит слишком отдалённую дату (после 2100 года).";
                return false;
            }
            errorMessage = null;
            return true;
        }

        /// <summary>
        /// Проверяет, что срок годности больше текущей даты (для новых поставок).
        /// </summary>
        public static bool IsExpiryDateValid(DateTime expiryDate, out string errorMessage)
        {
            if (expiryDate <= DateTime.Now.Date)
            {
                errorMessage = "Срок годности не может быть меньше или равен сегодняшней дате.";
                return false;
            }
            errorMessage = null;
            return true;
        }

        /// <summary>
        /// Проверяет, что строка не пуста.
        /// </summary>
        public static bool IsNotEmpty(string value, string fieldName, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                errorMessage = $"Поле '{fieldName}' обязательно для заполнения.";
                return false;
            }
            errorMessage = null;
            return true;
        }

        /// <summary>
        /// Проверяет, что телефон (если указан) состоит только из цифр, скобок, плюса и пробелов.
        /// </summary>
        public static bool IsPhoneValid(string phone, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                errorMessage = null;
                return true; // телефон не обязателен
            }
            // Простая проверка: допустимые символы: цифры, +, (, ), -, пробел
            bool isValid = System.Text.RegularExpressions.Regex.IsMatch(phone, @"^[\d\s\(\)\+-]+$");
            if (!isValid)
            {
                errorMessage = "Телефон может содержать только цифры, знак +, пробелы, скобки и дефис.";
                return false;
            }
            errorMessage = null;
            return true;
        }
    }
}
