using System.ComponentModel.DataAnnotations;

namespace CargoT_Web.Infrastructure.Utils
{
    public static class ValidationHelper
    {
        public static IList<ValidationResult> Validate(object model)
        {
            var results = new List<ValidationResult>();
            var context = new ValidationContext(model, null, null);
            Validator.TryValidateObject(model, context, results, true);
            return results;
        }
    }
}
