namespace Test.Logic.Builders.Diaria.Solicitacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria;
    using Domain.Logic.Entities.Diaria.AlcadaAprovacao;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using System;

    internal class DiariaSolicitacaoAprovacaoBuilder
    {
        private int _diariaSolicitacaoAprovacaoID;
        private int _diariaSolicitacaoID;
        private int _diariaAlcadaAprovacaoAprovadorID;
        private ESituacaoDiariaSolicitacaoAprovacao _situacaoDecisaoValorID;
        private int _usuarioDecisaoID;
        private DateTime _dataDecisao;
        private int? _diariaMotivoRejeicaoID;
        private string _justificativaRejeicaoCorrecao;
        private DiariaSolicitacao _solicitacao;
        private DiariaAlcadaAprovacaoAprovador _aprovador;
        private Usuario _usuarioDecisao;
        private DiariaMotivo _motivoRejeicao;

        internal static DiariaSolicitacaoAprovacaoBuilder CriarUmaNovaDiariaSolicitacaoAprovacao()
        {
            return new DiariaSolicitacaoAprovacaoBuilder();
        }

        internal DiariaSolicitacaoAprovacaoBuilder ComDiariaSolicitacaoAprovacaoID(int diariaSolicitacaoAprovacaoID)
        {
            _diariaSolicitacaoAprovacaoID = diariaSolicitacaoAprovacaoID;
            return this;
        }

        internal DiariaSolicitacaoAprovacaoBuilder ComDiariaSolicitacaoID(int diariaSolicitacaoID)
        {
            _diariaSolicitacaoID = diariaSolicitacaoID;
            return this;
        }

        internal DiariaSolicitacaoAprovacaoBuilder ComSolicitacao(DiariaSolicitacao solicitacao)
        {
            _solicitacao = solicitacao;
            _diariaSolicitacaoID = solicitacao.DiariaSolicitacaoID;
            return this;
        }

        internal DiariaSolicitacaoAprovacaoBuilder ComDiariaAlcadaAprovacaoAprovadorID(int diariaAlcadaAprovacaoAprovadorID)
        {
            _diariaAlcadaAprovacaoAprovadorID = diariaAlcadaAprovacaoAprovadorID;
            return this;
        }

        internal DiariaSolicitacaoAprovacaoBuilder ComAprovador(DiariaAlcadaAprovacaoAprovador aprovador)
        {
            _aprovador = aprovador;
            _diariaAlcadaAprovacaoAprovadorID = aprovador.DiariaAlcadaAprovacaoAprovadorID;
            return this;
        }

        internal DiariaSolicitacaoAprovacaoBuilder ComSituacaoDecisao(ESituacaoDiariaSolicitacaoAprovacao situacaoDecisaoValorID)
        {
            _situacaoDecisaoValorID = situacaoDecisaoValorID;
            return this;
        }

        internal DiariaSolicitacaoAprovacaoBuilder ComUsuarioDecisaoID(int usuarioDecisaoID)
        {
            _usuarioDecisaoID = usuarioDecisaoID;
            return this;
        }

        internal DiariaSolicitacaoAprovacaoBuilder ComUsuarioDecisao(Usuario usuarioDecisao)
        {
            _usuarioDecisao = usuarioDecisao;
            _usuarioDecisaoID = usuarioDecisao.UsuarioID;
            return this;
        }

        internal DiariaSolicitacaoAprovacaoBuilder ComDataDecisao(DateTime dataDecisao)
        {
            _dataDecisao = dataDecisao;
            return this;
        }

        internal DiariaSolicitacaoAprovacaoBuilder ComDiariaMotivoRejeicaoID(int diariaMotivoRejeicaoID)
        {
            _diariaMotivoRejeicaoID = diariaMotivoRejeicaoID;
            return this;
        }

        internal DiariaSolicitacaoAprovacaoBuilder ComMotivoRejeicao(DiariaMotivo motivoRejeicao)
        {
            _motivoRejeicao = motivoRejeicao;
            _diariaMotivoRejeicaoID = motivoRejeicao.DiariaMotivoID;
            return this;
        }

        internal DiariaSolicitacaoAprovacaoBuilder ComJustificativaRejeicaoCorrecao(string justificativaRejeicaoCorrecao)
        {
            _justificativaRejeicaoCorrecao = justificativaRejeicaoCorrecao;
            return this;
        }

        internal DiariaSolicitacaoAprovacao Criar()
        {
            return new DiariaSolicitacaoAprovacao
            {
                Aprovador = _aprovador,
                DataDecisao = _dataDecisao,
                DiariaAlcadaAprovacaoAprovadorID = _diariaAlcadaAprovacaoAprovadorID,
                DiariaMotivoRejeicaoID = _diariaMotivoRejeicaoID,
                DiariaSolicitacaoAprovacaoID = _diariaSolicitacaoAprovacaoID,
                DiariaSolicitacaoID = _diariaSolicitacaoID,
                JustificativaRejeicaoCorrecao = _justificativaRejeicaoCorrecao,
                MotivoRejeicao = _motivoRejeicao,
                SituacaoDecisaoValorID = _situacaoDecisaoValorID,
                Solicitacao = _solicitacao,
                UsuarioDecisao = _usuarioDecisao,
                UsuarioDecisaoID = _usuarioDecisaoID

            };
        }
    }
}