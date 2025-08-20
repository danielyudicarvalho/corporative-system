namespace Test.Logic.Builders.Processo
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Processo;
    using System.Collections.Generic;

    internal class ProcessoMotivoBuilder
    {
        private int _processoMotivoID;
        private string _descricao;
        private ESituacao _situacaoValorID;
        private readonly List<Valor> _acoesProcessoAdm = new List<Valor>();
        private readonly List<Valor> _situacoesProcessoAI = new List<Valor>();
        private readonly List<Valor> _situacoesPenalidadeJulgamento = new List<Valor>();
        private readonly List<Valor> _acoesDividaAtivaCobrancaExecucaoFiscal = new List<Valor>();
        private readonly List<Valor> _acoesProcessoAutoInfracao = new List<Valor>();

        internal static ProcessoMotivoBuilder CriarUmNovoProcessoMotivo()
        {
            return new ProcessoMotivoBuilder();
        }

        internal ProcessoMotivoBuilder ComProcessoMotivoID(int processoMotivoID)
        {
            _processoMotivoID = processoMotivoID;
            return this;
        }

        internal ProcessoMotivoBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal ProcessoMotivoBuilder AdicionarAcaoProcessoAdministrativo(EAcaoProcessoAdministrativo acaoProcessoAdmValorID)
        {
            _acoesProcessoAdm.Add(new Valor((int)acaoProcessoAdmValorID, acaoProcessoAdmValorID.Descricao(), 0));
            return this;
        }

        internal ProcessoMotivoBuilder AdicionarSituacaoProcessoAutoInfracao(ESituacaoProcessoAutoInfracao situacaoProcessoAIValorID)
        {
            _situacoesProcessoAI.Add(new Valor((int)situacaoProcessoAIValorID, situacaoProcessoAIValorID.Descricao(), 0));
            return this;
        }

        internal ProcessoMotivoBuilder AdicionarSituacaoPenalidade(ESituacaoPenalidadeComSituacaoRelato situacaoPenalidadeValorID)
        {
            _situacoesPenalidadeJulgamento.Add(new Valor((int)situacaoPenalidadeValorID, situacaoPenalidadeValorID.Descricao(), 0));
            return this;
        }

        internal ProcessoMotivoBuilder ComSituacao(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ProcessoMotivoBuilder AdicionarAcaoDividaAtivaCobrancaExecucaoFiscal(EAcaoDividaAtivaCobrancaExecucaoFiscal acaoDividaAtivaCobrancaExecucaoFiscalValorID)
        {
            _acoesDividaAtivaCobrancaExecucaoFiscal.Add(new Valor((int)acaoDividaAtivaCobrancaExecucaoFiscalValorID, acaoDividaAtivaCobrancaExecucaoFiscalValorID.Descricao(), 0));
            return this;
        }

        internal ProcessoMotivoBuilder AdicionarAcaoProcessoAutoInfracao(EAcaoProcessoAutoInfracao acaoValorID)
        {
            _acoesProcessoAutoInfracao.Add(new Valor((int)acaoValorID, acaoValorID.Descricao(), 0));
            return this;
        }

        internal ProcessoMotivo Criar()
        {
            return new ProcessoMotivo
            {
                Descricao = _descricao,
                ProcessoMotivoID = _processoMotivoID,
                SituacaoValorID = _situacaoValorID,
                AcoesProcessoAdm = _acoesProcessoAdm,
                SituacoesPenalidadeJulgamento = _situacoesPenalidadeJulgamento,
                SituacoesProcessoAI = _situacoesProcessoAI,
                AcoesDividaAtivaCobrancaExecucaoFiscal = _acoesDividaAtivaCobrancaExecucaoFiscal,
                AcoesProcessoAI = _acoesProcessoAutoInfracao
            };
        }
    }
}