using System.ComponentModel.DataAnnotations;
using System;
using ValidacaoCadastroVeiculo.Attributes;

namespace ValidacaoCadastroVeiculo.Models;

 public class VeiculoViewModel
    {
        [Required(ErrorMessage = "A placa é obrigatória.")]
        [RegularExpression(@"^[A-Za-z]{3}[0-9]{1}[A-Za-z]{1}[0-9]{2}$", 
            ErrorMessage = "Placa inválida. Use o padrão Mercosul (ABC1D23 ou abc1d23).")]
        [PlacaUnica(ErrorMessage = "Já existe um veículo cadastrado com essa placa.")]
        public string Placa { get; set; }

        [Required(ErrorMessage = "O Renavam é obrigatório.")]
        [RegularExpression(@"^\d{11}$", ErrorMessage = "O Renavam deve conter 11 dígitos numéricos.")]
        [RenavamValido(ErrorMessage = "Renavam inválido.")]
        public string Renavam { get; set; }

        [Required(ErrorMessage = "O Chassi é obrigatório.")]
        [RegularExpression(@"^[A-HJ-NPR-Za-hj-npr-z0-9]{17}$", 
            ErrorMessage = "Chassi inválido. Deve ter 17 caracteres alfanuméricos (maiúsculo ou minúsculo) e não pode conter I, O ou Q.")]
        public string Chassi { get; set; }

        [Required(ErrorMessage = "O Ano de Fabricação é obrigatório.")]
        [Range(1981, int.MaxValue, ErrorMessage = "Ano de Fabricação deve ser posterior a 1980.")]
        public int AnoFabricacao { get; set; }

        [Required(ErrorMessage = "O Ano Modelo é obrigatório.")]
        [Range(1981, int.MaxValue, ErrorMessage = "Ano Modelo deve ser posterior a 1980.")]
        public int AnoModelo { get; set; }

        [Required(ErrorMessage = "O Tipo de Combustível é obrigatório.")]
        [EnumDataType(typeof(TipoCombustivel), ErrorMessage = "Tipo de combustível inválido.")]
        public TipoCombustivel TipoCombustivel { get; set; }

        [RequiredIf("AnoModelo", 2010, ErrorMessage = "O valor do seguro é obrigatório para veículos a partir de 2011.")]
        [Range(500, double.MaxValue, ErrorMessage = "O valor do seguro deve ser no mínimo 500.")]
        public decimal? ValorSeguro { get; set; }

        [Required(ErrorMessage = "O Nome do Proprietário é obrigatório.")]
        [RegularExpression(@"^[A-Za-zÀ-ÖØ-öø-ÿ ]{6,100}$", ErrorMessage = "Nome inválido. Use apenas letras e espaços, entre 6 e 100 caracteres.")]
        public string NomeProprietario { get; set; }
    }

    public enum TipoCombustivel
    {
        Gasolina,
        Diesel,
        Etanol,
        Flex,
        Elétrico,
        GNV
    }

