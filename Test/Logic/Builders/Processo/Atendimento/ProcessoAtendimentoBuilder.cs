namespace Test.Logic.Builders.Processo.Atendimento
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using System.Collections.Generic;

    internal class ProcessoAtendimentoBuilder
    {
        private int _processoID;
        private ESituacao? _situacaoVotoValorID;
        private ESituacaoProcessoAtendimento _situacaoValorID;
        private string _numeroRegistro;
        private EUFForaMS? _ufRegistroID;
        private Solicitacao _solicitacao;
        private CarteiraProfissionalSistema _carteiraProfissionalSistema;
        private readonly List<AnexoProcesso> _anexos = new List<AnexoProcesso>();
        private readonly List<AreaResponsavelProcesso> _areasResponsaveis = new List<AreaResponsavelProcesso>();
        private readonly List<HistoricoProcesso> _historicos = new List<HistoricoProcesso>();
        private readonly List<VotacaoProcesso> _votacoes = new List<VotacaoProcesso>();

        internal static ProcessoAtendimentoBuilder CriarUmNovoProcesso()
        {
            return new ProcessoAtendimentoBuilder();
        }

        internal ProcessoAtendimentoBuilder ComProcessoID(int processoID)
        {
            _processoID = processoID;
            return this;
        }

        internal ProcessoAtendimentoBuilder ComSituacaoVoto(ESituacao situacaoVotoValorID)
        {
            _situacaoVotoValorID = situacaoVotoValorID;
            return this;
        }

        internal ProcessoAtendimentoBuilder ComSituacao(ESituacaoProcessoAtendimento situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ProcessoAtendimentoBuilder ComNumeroRegistro(string numeroRegistro)
        {
            _numeroRegistro = numeroRegistro;
            return this;
        }

        internal ProcessoAtendimentoBuilder ComUFRegistro(EUFForaMS ufRegistroID)
        {
            _ufRegistroID = ufRegistroID;
            return this;
        }

        internal ProcessoAtendimentoBuilder ComSolicitacao(Solicitacao solicitacao)
        {
            _solicitacao = solicitacao;
            return this;
        }

        internal ProcessoAtendimentoBuilder ComCarteiraProfissionalSistema(CarteiraProfissionalSistema carteiraProfissionalSistema)
        {
            _carteiraProfissionalSistema = carteiraProfissionalSistema;
            return this;
        }

        internal ProcessoAtendimentoBuilder AdicionarAnexo(AnexoProcesso anexo)
        {
            _anexos.Add(anexo);
            return this;
        }

        internal ProcessoAtendimentoBuilder AdicionarAreaResponsavelProcesso(AreaResponsavelProcesso areaResponsavelProcesso)
        {
            _areasResponsaveis.Add(areaResponsavelProcesso);
            return this;
        }

        internal ProcessoAtendimentoBuilder AdicionarHistorico(HistoricoProcesso historico)
        {
            _historicos.Add(historico);
            return this;
        }

        internal ProcessoAtendimentoBuilder AdicionarVotacao(VotacaoProcesso votacao)
        {
            _votacoes.Add(votacao);
            return this;
        }

        internal Processo Criar()
        {
            return new Processo
            {
                Anexos = _anexos,
                AreasResponsaveis = _areasResponsaveis,
                CarteiraProfissionalSistema = _carteiraProfissionalSistema,
                Historico = _historicos,
                NumeroRegistro = _numeroRegistro,
                ProcessoID = _processoID,
                SituacaoValorID = _situacaoValorID,
                SituacaoVotoValorID = _situacaoVotoValorID,
                Solicitacao = _solicitacao,
                UFRegistroID = _ufRegistroID,
                VotacoesProcesso = _votacoes
            };
        }
    }
}