namespace Test.Logic.Builders.Diaria.Cotacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Diaria;
    using Domain.Logic.Entities.Diaria.Cotacao;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using System;
    using System.Collections.Generic;

    internal class DiariaCotacaoBuilder
    {
        private int _diariaCotacaoID;
        private int _diariaSolicitacaoID;
        private string _descricao;
        private string _opcao;
        private int? _diariaMotivoID;
        private string _justificativa;
        private int? _diariaCotacaoAnteriorID;
        private ESituacaoDiariaCotacao _situacaoValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private int? _usuarioAtualizacaoID;
        private DateTime? _dataAtualizacao;
        private DiariaSolicitacao _solicitacao;
        private DiariaMotivo _motivo;
        private DiariaCotacao _cotacaoAnterior;
        private readonly List<DiariaCotacaoPassagem> _passagens = new List<DiariaCotacaoPassagem>();
        private readonly List<DiariaCotacaoHistorico> _historicos = new List<DiariaCotacaoHistorico>();
        private readonly List<SumarioAnexo> _anexos = new List<SumarioAnexo>();

        internal static DiariaCotacaoBuilder CriarUmaNovaDiariaCotacao()
        {
            return new DiariaCotacaoBuilder();
        }

        internal DiariaCotacaoBuilder ComDiariaCotacaoID(int diariaCotacaoID)
        {
            _diariaCotacaoID = diariaCotacaoID;
            return this;
        }

        internal DiariaCotacaoBuilder ComDiariaSolicitacaoID(int diariaSolicitacaoID)
        {
            _diariaSolicitacaoID = diariaSolicitacaoID;
            return this;
        }

        internal DiariaCotacaoBuilder ComSolicitacao(DiariaSolicitacao solicitacao)
        {
            _solicitacao = solicitacao;
            _diariaSolicitacaoID = solicitacao.DiariaSolicitacaoID;
            return this;
        }

        internal DiariaCotacaoBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal DiariaCotacaoBuilder ComOpcao(string opcao)
        {
            _opcao = opcao;
            return this;
        }

        internal DiariaCotacaoBuilder ComDiariaMotivoID(int diariaMotivoID)
        {
            _diariaMotivoID = diariaMotivoID;
            return this;
        }

        internal DiariaCotacaoBuilder ComMotivo(DiariaMotivo motivo)
        {
            _motivo = motivo;
            _diariaMotivoID = motivo.DiariaMotivoID;
            return this;
        }

        internal DiariaCotacaoBuilder ComJustificativa(string justificativa)
        {
            _justificativa = justificativa;
            return this;
        }

        internal DiariaCotacaoBuilder ComDiariaCotacaoAnteriorID(int diariaCotacaoAnteriorID)
        {
            _diariaCotacaoAnteriorID = diariaCotacaoAnteriorID;
            return this;
        }

        internal DiariaCotacaoBuilder ComCotacaoAnterior(DiariaCotacao cotacaoAnterior)
        {
            _cotacaoAnterior = cotacaoAnterior;
            _diariaCotacaoAnteriorID = cotacaoAnterior.DiariaCotacaoID;
            return this;
        }

        internal DiariaCotacaoBuilder ComSituacao(ESituacaoDiariaCotacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DiariaCotacaoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DiariaCotacaoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal DiariaCotacaoBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            _usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal DiariaCotacaoBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            _dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal DiariaCotacaoBuilder AdicionarPassagem(DiariaCotacaoPassagem passagem)
        {
            _passagens.Add(passagem);
            return this;
        }

        internal DiariaCotacaoBuilder AdicionarHistorico(DiariaCotacaoHistorico historico)
        {
            _historicos.Add(historico);
            return this;
        }

        internal DiariaCotacaoBuilder AdicionarAnexo(SumarioAnexo anexo)
        {
            _anexos.Add(anexo);
            return this;
        }

        internal DiariaCotacao Criar()
        {
            return new DiariaCotacao
            {
                SituacaoValorID = _situacaoValorID,
                Anexos = _anexos,
                DataAtualizacao = _dataAtualizacao,
                DataCadastro = _dataCadastro,
                Descricao = _descricao,
                DiariaCotacaoID = _diariaCotacaoID,
                DiariaMotivoID = _diariaMotivoID,
                DiariaSolicitacaoID = _diariaSolicitacaoID,
                Historicos = _historicos,
                Justificativa = _justificativa,
                Motivo = _motivo,
                Opcao = _opcao,
                Passagens = _passagens,
                Solicitacao = _solicitacao,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                UsuarioCadastroID = _usuarioCadastroID,
                CotacaoAnterior = _cotacaoAnterior,
                DiariaCotacaoAnteriorID = _diariaCotacaoAnteriorID
            };
        }
    }
}