namespace Test.Logic.Builders.Diaria.Prestacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Diaria.PrestacaoConta;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using System;
    using System.Collections.Generic;

    internal class DiariaPrestacaoContaBuilder
    {
        private int _diariaPrestacaoContaID;
        private int _diariaSolicitacaoID;
        private long _protocoloID;
        private string _relatorioPrestacao;
        private int? _diariaPrestacaoContaAnaliseValidaID;
        private ESituacaoDiariaPrestacaoConta _situacaoValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private int? _usuarioAtualizacaoID;
        private DateTime? _dataAtualizacao;
        private DiariaSolicitacao _solicitacao;
        private Protocolo _protocolo;
        private DiariaPrestacaoContaAnalise _analiseValida;
        private readonly List<DiariaPrestacaoContaItem> _itens = new List<DiariaPrestacaoContaItem>();
        private readonly List<Anexo> _anexos = new List<Anexo>();
        private readonly List<DiariaPrestacaoContaAnalise> _analises = new List<DiariaPrestacaoContaAnalise>();

        internal static DiariaPrestacaoContaBuilder CriarUmaNovaPrestacaoDeContas()
        {
            return new DiariaPrestacaoContaBuilder();
        }

        internal DiariaPrestacaoContaBuilder ComDiariaPrestacaoContaID(int diariaPrestacaoContaID)
        {
            _diariaPrestacaoContaID = diariaPrestacaoContaID;
            return this;
        }

        internal DiariaPrestacaoContaBuilder ComDiariaSolicitacaoID(int diariaSolicitacaoID)
        {
            _diariaSolicitacaoID = diariaSolicitacaoID;
            return this;
        }

        internal DiariaPrestacaoContaBuilder ComSolicitacao(DiariaSolicitacao solicitacao)
        {
            _solicitacao = solicitacao;
            _diariaSolicitacaoID = solicitacao.DiariaSolicitacaoID;
            return this;
        }

        internal DiariaPrestacaoContaBuilder ComProtocoloID(long protocoloID)
        {
            _protocoloID = protocoloID;
            return this;
        }

        internal DiariaPrestacaoContaBuilder ComProtocolo(Protocolo protocolo)
        {
            _protocolo = protocolo;
            _protocoloID = protocolo.ProtocoloID;
            return this;
        }

        internal DiariaPrestacaoContaBuilder ComRelatorioPrestacao(string relatorioPrestacao)
        {
            _relatorioPrestacao = relatorioPrestacao;
            return this;
        }

        internal DiariaPrestacaoContaBuilder ComDiariaPrestacaoContaAnaliseValidaID(int diariaPrestacaoContaAnaliseValidaID)
        {
            _diariaPrestacaoContaAnaliseValidaID = diariaPrestacaoContaAnaliseValidaID;
            return this;
        }

        internal DiariaPrestacaoContaBuilder ComAnaliseValida(DiariaPrestacaoContaAnalise analiseValida)
        {
            _analiseValida = analiseValida;
            _diariaPrestacaoContaAnaliseValidaID = analiseValida.DiariaPrestacaoContaAnaliseID;
            return this;
        }

        internal DiariaPrestacaoContaBuilder ComSituacaoValorID(ESituacaoDiariaPrestacaoConta situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DiariaPrestacaoContaBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DiariaPrestacaoContaBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal DiariaPrestacaoContaBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            _usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal DiariaPrestacaoContaBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            _dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal DiariaPrestacaoContaBuilder AdicionarItem(DiariaPrestacaoContaItem item)
        {
            _itens.Add(item);
            return this;
        }

        internal DiariaPrestacaoContaBuilder AdicionarAnexo(Anexo anexo)
        {
            _anexos.Add(anexo);
            return this;
        }

        internal DiariaPrestacaoContaBuilder AdicionarAnalise(DiariaPrestacaoContaAnalise analise)
        {
            _analises.Add(analise);
            return this;
        }

        internal DiariaPrestacaoConta Criar()
        {
            return new DiariaPrestacaoConta
            {
                DiariaPrestacaoContaID = _diariaPrestacaoContaID,
                DiariaSolicitacaoID = _diariaSolicitacaoID,
                ProtocoloID = _protocoloID,
                RelatorioPrestacao = _relatorioPrestacao,
                SituacaoValorID = _situacaoValorID,
                UsuarioCadastroID = _usuarioCadastroID,
                DataCadastro = _dataCadastro,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                DataAtualizacao = _dataAtualizacao,
                Itens = _itens,
                Anexos = _anexos,
                Analises = _analises,
                DiariaPrestacaoContaAnaliseValidaID = _diariaPrestacaoContaAnaliseValidaID,
                Protocolo = _protocolo,
                AnaliseValida = _analiseValida,
                Solicitacao = _solicitacao
            };
        }
    }
}