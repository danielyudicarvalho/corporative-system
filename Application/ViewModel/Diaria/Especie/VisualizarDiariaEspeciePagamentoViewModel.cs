namespace Application.ViewModel.Diaria.Especie
{
    using Cadastro.Municipio;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    public class VisualizarDiariaEspeciePagamentoViewModel 
    {
        public int DiariaEspeciePagamentoID { get; set; }

        [Display(Name = "Espécie:")]
        public EEspeciePagamento EspecieValorID { get; set; }

        [Display(Name = "Tipo beneficiário:")]
        public ETipoBeneficiario? TipoBeneficiarioValorID { get; set; }

        [Display(Name = "Valor:")]
        public decimal Valor { get; set; }

        [Display(Name = "Valor limite:")]
        public decimal? ValorLimite { get; set; }

        [Display(Name = "Exercício:")]
        public int Exercicio { get; set; }

        [Display(Name = "Data de validade:")]
        public DateTime? DataValidade { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoDiariaEspeciePagamento SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }

        [Display(Name = "Data de Cadastro:")]
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        [Display(Name = "Data de Atualização:")]
        public DateTime? DataAtualizacao { get; set; }

        [Display(Name = "Usuário de Cadastro:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Usuário de Atualização:")]
        public string UsuarioAtualizacao { get; set; }

        public List<UnidadeFederativaViewModel> UFs { get; set; } = new List<UnidadeFederativaViewModel>();
    }
}
