namespace Domain.Logic.Entities.Processo
{
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Processo.Administrativo;
    using ConstantTypes.Processo.AutoInfracao;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class ProcessoMotivo : BaseEntity
    {
        public int ProcessoMotivoID { get; set; }
        public string Descricao { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<Valor> AcoesProcessoAdm { get; set; } = new List<Valor>();
        public virtual ICollection<Valor> SituacoesProcessoAI { get; set; } = new List<Valor>();
        public virtual ICollection<Valor> SituacoesPenalidadeJulgamento { get; set; } = new List<Valor>();
        public virtual ICollection<Valor> AcoesDividaAtivaCobrancaExecucaoFiscal { get; set; } = new List<Valor>();
        public virtual ICollection<Valor> SituacoesDividaAtivaAdm { get; set; } = new List<Valor>();
        public virtual ICollection<Valor> AcoesProcessoAI { get; set; } = new List<Valor>();

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public override string ToString()
        {
            return Descricao;
        }

        internal void VerificaSeEstaAtivoEAcaoProcessoAdmEhValida(EAcaoProcessoAdministrativo acao)
        {
            VerificaSeEstaComSituacao(ESituacao.ATIVO);
            if (!EhValido) return;

            if (AcoesProcessoAdm.All(x => (EAcaoProcessoAdministrativo)x.ValorID != acao))
                AdicionarQuebraDeRegra("Motivo inválido!");
        }

        internal void VerificaSeEstaAtivoESituacaoProcessoAutoInfracaoEhValida(ESituacaoProcessoAutoInfracao situacao)
        {
            VerificaSeEstaComSituacao(ESituacao.ATIVO);
            if (!EhValido) return;

            if (SituacoesProcessoAI.All(x => (ESituacaoProcessoAutoInfracao)x.ValorID != situacao))
                AdicionarQuebraDeRegra("Motivo inválido!");
        }

        internal void VerificaSeEstaAtivoESituacaoRelatoJulgamentoEhValida(ESituacaoPenalidadeComSituacaoRelato situacao)
        {
            VerificaSeEstaComSituacao(ESituacao.ATIVO);
            if (!EhValido) return;

            if (SituacoesPenalidadeJulgamento.All(x => (ESituacaoPenalidadeComSituacaoRelato)x.ValorID != situacao))
                AdicionarQuebraDeRegra("Motivo inválido!");
        }

        internal void VerificaSeEstaAtivoEAcaoProcessoAIValida(EAcaoProcessoAutoInfracao acao)
        {
            VerificaSeEstaComSituacao(ESituacao.ATIVO);
            if (!EhValido) return;

            if (AcoesProcessoAI.All(x => (EAcaoProcessoAutoInfracao)x.ValorID != acao))
                AdicionarQuebraDeRegra("Motivo inválido!");
        }

        private void VerificaSeEstaComSituacao(ESituacao situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"O motivo informado não está {situacao.Descricao()}!");
        }
    }
}