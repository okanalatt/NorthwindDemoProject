using FluentValidation;


namespace Northwind.Business.Utilities
{
    public class ValidationTools
    {
        public static void Validate<T>(IValidator<T> validator, T entity)
        {
            var validationResult = validator.Validate(entity);
            if (validationResult.Errors.Count > 0)
            {
                throw new ValidationException(validationResult.Errors);
            }
        }
    }
}
