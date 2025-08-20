using System.Linq;

namespace Core.Logic.Financeiro
{
    using System;
    using System.Collections.Generic;
    using Autenticacao;
    using Cadastro;
    using ConstantTypes;

    public class AnuidadeProfissional
    {
        public AnuidadeProfissional()
        {
            Parcelas = new List<AnuidadeProfissionalParcela>();
        }

        public int AnuidadeProfissionalID { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public int Ano { get; set; }
        public DateTime? DataPagamento { get; set; }
        public int TipoCriterioCobrancaID { get; set; }
        public bool EhParcelamento { get; set; }
        public int TotalParcelas { get; set; }
        public int? TotalParcelasPagas { get; set; }
        public int TituloID { get; set; }
        public DateTime? DataEnvioRecebimentoConfea { get; set; }
        public ESituacaoEnvioRecebimentoConfea SituacaoEnvioRecebimentoConfeaValorID { get; set; }
        public ESituacaoPagamentoConfea? SituacaoPagamentoConfeaValorID { get; set; }
        public int? CodigoCreaPagamento { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual ProfissionalSistema ProfissionalSistema { get; set; }
        public virtual TipoCriterioCobranca TipoCriterioCobranca { get; set; }
        public virtual Titulo Titulo { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<AnuidadeProfissionalParcela> Parcelas { get; set; }

        public int TotalDeParcelasEnviadas => Parcelas.Count(p => p.SituacaoEnvioConfeaValorID == ESituacaoEnvioRecebimentoConfea.Enviada);
    }
}