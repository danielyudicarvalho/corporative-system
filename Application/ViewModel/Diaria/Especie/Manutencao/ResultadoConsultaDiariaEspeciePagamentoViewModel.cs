using Application.ViewModel.Cadastro.Municipio;

namespace Application.ViewModel.Diaria.Especie.Manutencao
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using System.Collections.Generic;
    public class ResultadoConsultaDiariaEspeciePagamentoViewModel
    {
        public int DiariaEspeciePagamentoID { get; set; }
        public EEspeciePagamento EspecieValorID { get; set; }
        public ETipoBeneficiario TipoBeneficiarioValorID { get; set; }
        public decimal Valor { get; set; }
        public decimal? ValorLimite { get; set; }
        public int Exercicio { get; set; }
        public DateTime? DataValidade { get; set; }
        public ESituacaoDiariaEspeciePagamento SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }

        public List<UnidadeFederativaViewModel> UFs { get; set; } = new List<UnidadeFederativaViewModel>();
    }
}
