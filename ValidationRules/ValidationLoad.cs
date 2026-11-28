using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace pr8_Shitov_WPF.ValidationRules
{
    public class ValidationLoad : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? string.Empty).ToString()?.Trim();

            if (string.IsNullOrEmpty(input))
            {
                return ValidationResult.ValidResult;
            }

            if (input.Length < 3)
            {
                return new ValidationResult(false, "Нагрузка должна содержать не менее 3 символов");
            }

            return ValidationResult.ValidResult;
        }
    }
}
