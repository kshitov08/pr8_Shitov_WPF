using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace pr8_Shitov_WPF.ValidationRules
{
    class ValidationDuration : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? string.Empty).ToString()?.Trim();

            if (string.IsNullOrEmpty(input))
            {
                return ValidationResult.ValidResult;
            }

            if (!int.TryParse(input, out int minutes))
            {
                return new ValidationResult(false, "Необходимо ввести целое число (только цифры)");
            }

            if (minutes <= 0)
            {
                return new ValidationResult(false, "Продолжительность должна быть больше 0 минут");
            }

            return ValidationResult.ValidResult;
        }
    }
}
