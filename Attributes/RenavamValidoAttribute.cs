using System.ComponentModel.DataAnnotations;

namespace ValidacaoCadastroVeiculo.Attributes;

public class RenavamValidoAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value is not string renavam || renavam.Length != 11)
            return new ValidationResult(ErrorMessage);

        // Cálculo do dígito verificador do RENAVAM
        string baseNum = renavam.Substring(0, 10);
        int dvInformado = int.Parse(renavam[10].ToString());

        int soma = 0, peso = 2;
        for (int i = 9; i >= 0; i--)
        {
            soma += (baseNum[i] - '0') * peso++;
            if (peso > 9) peso = 2;
        }

        int resto = soma % 11;
        int dvCalculado = (resto == 0 || resto == 1) ? 0 : (11 - resto);

        if (dvInformado != dvCalculado)
            return new ValidationResult(ErrorMessage);

        return ValidationResult.Success;
    }
}