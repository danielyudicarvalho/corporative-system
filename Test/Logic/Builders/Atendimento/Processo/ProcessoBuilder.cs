using System;

namespace Test.Logic.Builders.Atendimento.Processo
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using Domain.Logic.Entities.Processo.Administrativo;
    using System.Collections.Generic;

    internal class ProcessoBuilder
    {
        private int _processoID;
        private ESituacao? _situacaoVotoValorID;
        private ESituacaoProcessoAtendimento _situacaoValorID;
        private string _numeroRegistro;
        private EUFForaMS? _ufRegistroID;
        private Solicitacao _solicitacao;
        private CarteiraProfissionalSistema _carteiraProfissionalSistema;
        private DateTime dataCadastro;

        private int? processoAdministrativoID;

        private ProcessoAdministrativo processoAdministrativo;

        private readonly List<AnexoProcesso> _anexos = new List<AnexoProcesso>();
        private readonly List<AreaResponsavelProcesso> _areasResponsaveis = new List<AreaResponsavelProcesso>();
        private readonly List<HistoricoProcesso> _historico = new List<HistoricoProcesso>();
        private readonly List<VotacaoProcesso> _votacoesProcesso = new List<VotacaoProcesso>();

        internal static ProcessoBuilder CriarUmNovoProcesso()
        {
            return new ProcessoBuilder();
        }

        internal ProcessoBuilder ComProcessoID(int processoID)
        {
            _processoID = processoID;
            return this;
        }

        internal ProcessoBuilder ComSituacaoVoto(ESituacao situacaoVotoValorID)
        {
            _situacaoVotoValorID = situacaoVotoValorID;
            return this;
        }

        internal ProcessoBuilder ComSituacao(ESituacaoProcessoAtendimento situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ProcessoBuilder ComNumeroRegistro(string numeroRegistro)
        {
            _numeroRegistro = numeroRegistro;
            return this;
        }

        internal ProcessoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }


        internal ProcessoBuilder ComUfRegistroID(EUFForaMS ufRegistroID)
        {
            _ufRegistroID = ufRegistroID;
            return this;
        }

        internal ProcessoBuilder ComSolicitacao(Solicitacao solicitacao)
        {
            _solicitacao = solicitacao;
            return this;
        }

        internal ProcessoBuilder ComProcessoAdministrativo(ProcessoAdministrativo processoAdministrativo)
        {
            this.processoAdministrativo = processoAdministrativo;
            processoAdministrativoID = processoAdministrativo.ProcessoAdministrativoID;
            return this;
        }

        internal ProcessoBuilder ComCarteiraProfissionalSistema(CarteiraProfissionalSistema carteiraProfissionalSistema)
        {
            _carteiraProfissionalSistema = carteiraProfissionalSistema;
            return this;
        }

        internal ProcessoBuilder AdicionarAnexo(AnexoProcesso anexoProcesso)
        {
            _anexos.Add(anexoProcesso);
            return this;
        }

        internal ProcessoBuilder AdicionarAreaResponsavel(AreaResponsavelProcesso areaResponsavelProcesso)
        {
            _areasResponsaveis.Add(areaResponsavelProcesso);
            return this;
        }

        internal ProcessoBuilder AdicionarHistorico(HistoricoProcesso historicoProcesso)
        {
            _historico.Add(historicoProcesso);
            return this;
        }

        internal ProcessoBuilder AdicionarVotacao(VotacaoProcesso votacaoProcesso)
        {
            _votacoesProcesso.Add(votacaoProcesso);
            return this;
        }

        internal Processo Criar()
        {
            return new Processo
            {
                Anexos = _anexos,
                AreasResponsaveis = _areasResponsaveis,
                CarteiraProfissionalSistema = _carteiraProfissionalSistema,
                Historico = _historico,
                NumeroRegistro = _numeroRegistro,
                ProcessoID = _processoID,
                SituacaoValorID = _situacaoValorID,
                SituacaoVotoValorID = _situacaoVotoValorID,
                Solicitacao = _solicitacao,
                UFRegistroID = _ufRegistroID,
                VotacoesProcesso = _votacoesProcesso,
                ProcessoAdministrativo = processoAdministrativo,
                ProcessoAdministrativoID = processoAdministrativoID,
                DataCadastro = dataCadastro
            };
        }
    }
}