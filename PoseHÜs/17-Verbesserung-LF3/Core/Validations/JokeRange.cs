using Core.Entities;

using System.ComponentModel.DataAnnotations;

namespace Core.Validations;

using System;

public class JokeRange : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null)
        {
            return ValidationResult.Success;
        }

        DateTime to      = (DateTime)value;
        var      joke = (Joke)validationContext.ObjectInstance;
        
        if (to <= joke.Created)
        {
            var result = new ValidationResult("To-Date must be after From-Date");
            return result;
        }

        return ValidationResult.Success;
    }
}