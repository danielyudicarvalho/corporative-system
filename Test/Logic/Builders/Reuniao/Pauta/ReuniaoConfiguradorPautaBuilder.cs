namespace Test.Logic.Builders.Reuniao.Pauta
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Reuniao;
    using Domain.Logic.Entities.Reuniao.Pauta;
    using System;
    using System.Collections.Generic;

    internal class ReuniaoConfiguradorPautaBuilder
    {
        private int _reuniaoConfiguradorPautaID;
        private int? _reuniaoConfiguradorPautaPaiID;
        private EFinalidadeReuniao _finalidadeValorID;
        private string _descricao;
        private int _sequencia;
        private bool _deveHaverVotacao;
        private ETipoVotacaoReuniao? _tipoVotacaoValorID;
        private ESituacaoReuniaoConfiguradorPauta _situacaoValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private ReuniaoConfiguradorPauta _configuradorPai;
        private readonly List<ReuniaoPautaItem> _pautas = new List<ReuniaoPautaItem>();
        private readonly List<ReuniaoConfiguradorPauta> _itensFilhos = new List<ReuniaoConfiguradorPauta>();

        internal static ReuniaoConfiguradorPautaBuilder CriarUmNovoConfiguradorDePauta()
        {
            return new ReuniaoConfiguradorPautaBuilder();
        }

        internal ReuniaoConfiguradorPautaBuilder ComReuniaoConfiguradorPautaID(int reuniaoConfiguradorPautaID)
        {
            _reuniaoConfiguradorPautaID = reuniaoConfiguradorPautaID;
            return this;
        }

        internal ReuniaoConfiguradorPautaBuilder ComReuniaoConfiguradorPautaPaiID(int reuniaoConfiguradorPautaPaiID)
        {
            _reuniaoConfiguradorPautaPaiID = reuniaoConfiguradorPautaPaiID;
            return this;
        }

        internal ReuniaoConfiguradorPautaBuilder ComConfiguradorPai(ReuniaoConfiguradorPauta configuradorPai)
        {
            _configuradorPai = configuradorPai;
            _reuniaoConfiguradorPautaPaiID = configuradorPai.ReuniaoConfiguradorPautaID;
            return this;
        }

        internal ReuniaoConfiguradorPautaBuilder ComFinalidade(EFinalidadeReuniao finalidadeValorID)
        {
            _finalidadeValorID = finalidadeValorID;
            return this;
        }

        internal ReuniaoConfiguradorPautaBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal ReuniaoConfiguradorPautaBuilder ComSequencia(int sequencia)
        {
            _sequencia = sequencia;
            return this;
        }

        internal ReuniaoConfiguradorPautaBuilder DevendoHaverVotacao()
        {
            _deveHaverVotacao = true;
            return this;
        }

        internal ReuniaoConfiguradorPautaBuilder ComTipoVotacao(ETipoVotacaoReuniao tipoVotacaoValorID)
        {
            _tipoVotacaoValorID = tipoVotacaoValorID;
            return this;
        }

        internal ReuniaoConfiguradorPautaBuilder ComSituacao(ESituacaoReuniaoConfiguradorPauta situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        public ReuniaoConfiguradorPautaBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        public ReuniaoConfiguradorPautaBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal ReuniaoConfiguradorPautaBuilder AdicionarPautaItem(ReuniaoPautaItem pautaItem)
        {
            _pautas.Add(pautaItem);
            return this;
        }

        internal ReuniaoConfiguradorPautaBuilder AdicionarItemFilho(ReuniaoConfiguradorPauta itemFilho)
        {
            _itensFilhos.Add(itemFilho);
            return this;
        }

        internal ReuniaoConfiguradorPauta Criar()
        {
            return new ReuniaoConfiguradorPauta
            {
                Descricao = _descricao,
                DeveHaverVotacao = _deveHaverVotacao,
                FinalidadeValorID = _finalidadeValorID,
                ReuniaoConfiguradorPautaID = _reuniaoConfiguradorPautaID,
                Sequencia = _sequencia,
                SituacaoValorID = _situacaoValorID,
                TipoVotacaoValorID = _tipoVotacaoValorID,
                ItensDePauta = _pautas,
                DataCadastro = _dataCadastro,
                UsuarioCadastroID = _usuarioCadastroID,
                ReuniaoConfiguradorPautaPaiID = _reuniaoConfiguradorPautaPaiID,
                ConfiguradorPai = _configuradorPai,
                ItensFilhos = _itensFilhos
            };
        }
    }
}