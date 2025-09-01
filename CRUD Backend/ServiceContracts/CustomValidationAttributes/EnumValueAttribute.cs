using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceContracts.CustomValidationAttributes
{
    internal class EnumValueAttribute : ValidationAttribute
    {
        private readonly Type _enumType;
        public EnumValueAttribute(Type enumType)
        {
            if (!enumType.IsEnum)
            {
                throw new ArgumentException("Type must be an enum", nameof(enumType));
            }
            _enumType = enumType;
        }
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (String.IsNullOrEmpty(value?.ToString()))
            {
                return ValidationResult.Success;
            }

            if (!Enum.IsDefined(_enumType, value))
            {
                return new ValidationResult($"The value '{value}' is not a valid value for {_enumType.Name}.");
            }
            return ValidationResult.Success;
        }
    }
}
