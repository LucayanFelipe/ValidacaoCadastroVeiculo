using System.ComponentModel.DataAnnotations;

namespace ValidacaoCadastroVeiculo.Attributes;

public class PlacaUnicaAttribute : ValidationAttribute
{
    private static readonly HashSet<string> PlacasCadastradas = new HashSet<string>
    {
        "ABC1D23", "XYZ9A87" // Mock inicial
    };

    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value is string placa && PlacasCadastradas.Contains(placa.ToUpper()))
            return new ValidationResult(ErrorMessage);

        return ValidationResult.Success;
    }   
}