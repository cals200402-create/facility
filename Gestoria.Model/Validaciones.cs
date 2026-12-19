using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace Gestoria.Model
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
    public class Validaciones : ValidationAttribute
    {
        private readonly TimeSpan _horaMin;
        private readonly TimeSpan _horaMax;

        public Validaciones(string horaMin, string horaMax)
        {
            _horaMin = TimeSpan.ParseExact(horaMin, "hh\\:mm", CultureInfo.InvariantCulture);
            _horaMax = TimeSpan.ParseExact(horaMax, "hh\\:mm", CultureInfo.InvariantCulture);
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
                return ValidationResult.Success;

            if (value is TimeSpan hora)
            {
                if (hora < _horaMin || hora > _horaMax)
                {
                    return new ValidationResult($"La hora debe estar entre las {_horaMin:hh\\:mm} y las {_horaMax:hh\\:mm}.");
                }
            }
            return ValidationResult.Success;
        }
    }
}
