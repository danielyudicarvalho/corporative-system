using System;
using Domain.Architecture;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Autenticacao;

namespace Domain.Logic.Entities.Anuidade.BaixaAnuidadeOutroCrea
{
    public class SolicitacaoBaixaAnuidadeParcelaHistorico : BaseEntity
    {
        public int SolicitacaoBaixaAnuidadeParcelaHistoricoID { get; set; }
        public int SolicitacaoBaixaAnuidadeParcelaID { get; set; }
        public string Justificativa { get; set; }
        public ESituacaoSolicitacaoBaixaAnuidadeParcela SituacaoValorID { get; set; }
        public ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao? SituacaoAprovacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual SolicitacaoBaixaAnuidadeParcela SolicitacaoBaixaAnuidadeParcela { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}