using System;
using Application.ViewModel.Autenticacao.Usuario;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Anuidade.BaixaAnuidadeOutroCrea
{
    public class SolicitacaoBaixaAnuidadeParcelaHistoricoViewModel
    {
        public int SolicitacaoBaixaAnuidadeParcelaHistoricoID { get; set; }
        public int SolicitacaoBaixaAnuidadeParcelaID { get; set; }
        public string Justificativa { get; set; }
        public ESituacaoSolicitacaoBaixaAnuidadeParcela SituacaoValorID { get; set; }
        public ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao? SituacaoAprovacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public SolicitacaoBaixaAnuidadeParcelaViewModel SolicitacaoBaixaAnuidadeParcela { get; set; }
        public UsuarioViewModel UsuarioCadastro { get; set; }
    }
}