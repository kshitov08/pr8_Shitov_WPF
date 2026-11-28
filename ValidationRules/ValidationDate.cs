using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace pr8_Shitov_WPF.ValidationRules
{
    public class ValidationDate : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value is not DateTime selectedDate)
            {
                return new ValidationResult(false, "Необходимо выбрать дату тренировки");
            }

            if (selectedDate.Date > DateTime.Today)
            {
                return new ValidationResult(false, "Дата тренировки не может быть из будущего");
            }

            return ValidationResult.ValidResult;
        }
    }
}
