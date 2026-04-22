using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace laba10.Libr
{
    public static class Validator
    {
        public static (bool IsValid, string Error) CheckBaseText(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return (false, "Поле обязательно");
            if (text != text.Trim()) return (false, "Некорректный ввод");
            if (text.Contains("  ")) return (false, "Не используйте пробелы подряд");
            return (true, string.Empty);
        }

        public static (bool IsValid, string Error) ValidateEmail(string email)
        {
            var baseCheck = CheckBaseText(email);
            if (!baseCheck.IsValid) return baseCheck;
            if (!Regex.IsMatch(email.Trim(), @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"))
                return (false, "Некорректный формат email");
            return (true, string.Empty);
        }

        public static (bool IsValid, string Error) ValidatePhone(string phone)
        {
            var baseCheck = CheckBaseText(phone);
            if (!baseCheck.IsValid) return baseCheck;
            if (!Regex.IsMatch(phone.Trim(), @"^(\+7|8)\d{10}$"))
                return (false, "Формат: +79991234567 и 89991234567");
            return (true, string.Empty);
        }

        public static (bool IsValid, string Error) ValidatePassword(string pwd)
        {
            if (string.IsNullOrWhiteSpace(pwd)) return (false, "Поле обязательно");
            if (pwd != pwd.Trim() || pwd.Contains(" ")) return (false, "Без пробелов");
            if (pwd.Length < 6) return (false, "Минимум 6 символов");
            if (!Regex.IsMatch(pwd, @"^[A-Za-z0-9\p{P}\p{S}]+$", RegexOptions.ECMAScript))
                return (false, "Только латиница, цифры и знаки");
            return (true, string.Empty);
        }

        public static (bool IsValid, string Error) ValidateName(string name)
        {
            var baseCheck = CheckBaseText(name);
            if (!baseCheck.IsValid) return baseCheck;
            if (!Regex.IsMatch(name.Trim(), @"^[А-Яа-яЁё]+$"))
                return (false, "Только русские символы");
            return (true, string.Empty);
        }

        public static (bool IsValid, string Error, DateTime? Date) ValidateDate(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return (false, "Поле обязательно", null);
            if (!Regex.IsMatch(input.Trim(), @"^\d{2}\.\d{2}\.\d{2,4}$")) return (false, "Формат: дд.мм.гг", null);
            if (!DateTime.TryParseExact(input.Trim(), new[] { "dd.MM.yy", "dd.MM.yyyy" },
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
                return (false, "Некорректная дата", null);
            return (true, string.Empty, result);
        }
    }
}