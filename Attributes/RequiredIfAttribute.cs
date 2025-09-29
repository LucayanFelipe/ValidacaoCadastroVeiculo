using System.ComponentModel.DataAnnotations;

namespace ValidacaoCadastroVeiculo.Attributes;

public class RequiredIfAttribute : ValidationAttribute
{
    
    private readonly string _propertyName;
    private readonly int _minAno;

    public RequiredIfAttribute(string propertyName, int minAno)
    {
        _propertyName = propertyName;
        _minAno = minAno;
    }

    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        var property = validationContext.ObjectType.GetProperty(_propertyName);
        if (property == null)
            throw new ArgumentException("Propriedade não encontrada");

        int anoModelo = (int)property.GetValue(validationContext.ObjectInstance);

        if (anoModelo > _minAno && value == null)
            return new ValidationResult(ErrorMessage);

        return ValidationResult.Success;
    }
}