namespace Test.Logic.Builders.Processo.Atendimento
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using System;
    using System.Collections.Generic;

    internal class AreaResponsavelProcessoBuilder
    {
        private int _areaResponsavelProcessoID;
        private int _processoID;
        private int _areaID;
        private ESituacaoAreaResponsavelProcessoAtendimento? _situacaoValorID;
        private string _relato;
        private int? _tituloProfissionalID;
        private int? _areaResponsavelProcessoPaiID;
        private AreaResponsavelProcesso _areaResponsavelProcessoPai;
        private TituloProfissional _tituloProfissional;
        private Area _area;
        private Processo _processo;
        private readonly List<HistoricoRelato> _historicos = new List<HistoricoRelato>();
        private readonly List<VotacaoProcesso> _votacoes = new List<VotacaoProcesso>();

        internal static AreaResponsavelProcessoBuilder CriarUmaNovaAreaResponsavel()
        {
            return new AreaResponsavelProcessoBuilder();
        }

        internal AreaResponsavelProcessoBuilder ComAreaResponsavelProcessoID(int areaResponsavelProcessoID)
        {
            _areaResponsavelProcessoID = areaResponsavelProcessoID;
            return this;
        }

        internal AreaResponsavelProcessoBuilder ComProcessoID(int processoID)
        {
            _processoID = processoID;
            return this;
        }

        internal AreaResponsavelProcessoBuilder ComProcesso(Processo processo)
        {
            _processo = processo;
            _processoID = processo.ProcessoID;
            return this;
        }

        internal AreaResponsavelProcessoBuilder ComAreaID(int areaID)
        {
            _areaID = areaID;
            return this;
        }

        internal AreaResponsavelProcessoBuilder ComArea(Area area)
        {
            _area = area;
            _areaID = area.AreaID;
            return this;
        }

        internal AreaResponsavelProcessoBuilder ComSituacao(ESituacaoAreaResponsavelProcessoAtendimento situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal AreaResponsavelProcessoBuilder ComRelato(string relato)
        {
            _relato = relato;
            return this;
        }

        internal AreaResponsavelProcessoBuilder ComTituloProfissionalID(int tituloProfissionalID)
        {
            _tituloProfissionalID = tituloProfissionalID;
            return this;
        }

        internal AreaResponsavelProcessoBuilder ComTituloProfissional(TituloProfissional tituloProfissional)
        {
            _tituloProfissional = tituloProfissional;
            _tituloProfissionalID = tituloProfissional.TituloProfissionalID;
            return this;
        }

        internal AreaResponsavelProcessoBuilder ComAreaResponsavelProcessoPaiID(int areaResponsavelProcessoPaiID)
        {
            _areaResponsavelProcessoPaiID = areaResponsavelProcessoPaiID;
            return this;
        }

        internal AreaResponsavelProcessoBuilder ComAreaResponsavelProcessoPai(AreaResponsavelProcesso areaResponsavelProcessoPai)
        {
            _areaResponsavelProcessoPai = areaResponsavelProcessoPai;
            _areaResponsavelProcessoPaiID = areaResponsavelProcessoPai.AreaResponsavelProcessoID;
            return this;
        }

        internal AreaResponsavelProcessoBuilder AdicionarHistorico(HistoricoRelato historico)
        {
            _historicos.Add(historico);
            return this;
        }

        internal AreaResponsavelProcessoBuilder AdicionarVotacao(VotacaoProcesso votacao)
        {
            _votacoes.Add(votacao);
            return this;
        }

        internal AreaResponsavelProcesso Criar()
        {
            return new AreaResponsavelProcesso
            {
                Area = _area,
                AreaID = _areaID,
                AreaResponsavelProcessoID = _areaResponsavelProcessoID,
                AreaResponsavelProcessoPai = _areaResponsavelProcessoPai,
                AreaResponsavelProcessoPaiID = _areaResponsavelProcessoPaiID,
                Historico = _historicos,
                Processo = _processo,
                ProcessoID = _processoID,
                Relato = _relato,
                SituacaoValorID = _situacaoValorID,
                TituloProfissional = _tituloProfissional,
                TituloProfissionalID = _tituloProfissionalID,
                VotacoesArea = _votacoes
            };
        }

        internal object AdicionarHistorico(object p)
        {
            throw new NotImplementedException();
        }
    }
}