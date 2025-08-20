namespace Test.Logic.Builders.Processo.Atendimento
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using System.Collections.Generic;

    internal class RelatoBuilder
    {
        private int _relatoID;
        private string _descricaoRelato;
        private string _voto;
        private ESituacaoRelato? _situacaoRelatoValorID;
        private bool? _aprovacaoAdReferendum;
        private int? _pessoaAreaID;
        private PessoaArea _pessoaArea;
        private RelatoPessoaFisica _relatoPessoaFisica;
        private RelatoPessoaJuridica _relatoPessoaJuridica;
        private readonly List<RestricaoRelato> _restricoes = new List<RestricaoRelato>();
        private readonly List<HistoricoRelato> _historicos = new List<HistoricoRelato>();

        internal static RelatoBuilder CriarUmNovoRelato()
        {
            return new RelatoBuilder();
        }

        internal RelatoBuilder ComRelatoID(int relatoID)
        {
            _relatoID = relatoID;
            return this;
        }

        internal RelatoBuilder ComDescricaoRelato(string descricaoRelato)
        {
            _descricaoRelato = descricaoRelato;
            return this;
        }

        internal RelatoBuilder ComVoto(string voto)
        {
            _voto = voto;
            return this;
        }

        internal RelatoBuilder ComSituacaoRelato(ESituacaoRelato situacaoRelatoValorID)
        {
            _situacaoRelatoValorID = situacaoRelatoValorID;
            return this;
        }

        internal RelatoBuilder NecessitandoDeAprovacaoAdReferendum()
        {
            _aprovacaoAdReferendum = true;
            return this;
        }

        internal RelatoBuilder ComPessoaAreaID(int pessoaAreaID)
        {
            _pessoaAreaID = pessoaAreaID;
            return this;
        }

        internal RelatoBuilder ComPessoaArea(PessoaArea pessoaArea)
        {
            _pessoaArea = pessoaArea;
            _pessoaAreaID = pessoaArea.PessoaAreaID;
            return this;
        }

        internal RelatoBuilder ComRelatoPessoaFisica(RelatoPessoaFisica relatoPessoaFisica)
        {
            _relatoPessoaFisica = relatoPessoaFisica;
            return this;
        }

        internal RelatoBuilder ComRelatoPessoaJuridica(RelatoPessoaJuridica relatoPessoaJuridica)
        {
            _relatoPessoaJuridica = relatoPessoaJuridica;
            return this;
        }

        internal RelatoBuilder AdicionarHistorico(HistoricoRelato historico)
        {
            _historicos.Add(historico);
            return this;
        }

        internal RelatoBuilder AdicionarRestricao(RestricaoRelato restricao)
        {
            _restricoes.Add(restricao);
            return this;
        }

        internal Relato Criar()
        {
            return new Relato
            {
                AprovacaoAdReferendum = _aprovacaoAdReferendum,
                DescricaoRelato = _descricaoRelato,
                Historicos = _historicos,
                PessoaArea = _pessoaArea,
                PessoaAreaID = _pessoaAreaID,
                RelatoID = _relatoID,
                RelatoPessoaFisica = _relatoPessoaFisica,
                RelatoPessoaJuridica = _relatoPessoaJuridica,
                Restricoes = _restricoes,
                SituacaoRelatoValorID = _situacaoRelatoValorID,
                Voto = _voto
            };
        }
    }
}