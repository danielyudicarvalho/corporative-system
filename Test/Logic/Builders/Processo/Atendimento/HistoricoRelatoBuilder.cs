namespace Test.Logic.Builders.Processo.Atendimento
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;

    internal class HistoricoRelatoBuilder
    {
        private int _historicoRelatoID;
        private int _areaResponsavelProcessoID;
        private int? _relatoID;
        private int? _diligenciaRelatoID;
        private int? _aprovacaoAdReferendumID;
        private int? _respostaRelatoCamaraID;
        private int? _respostaRelatoPlenarioID;
        private ESituacaoHistoricoRelato _situacaoValorID;
        private int? _historicoRelatoAnteriorID;
        private int? _historicoRelatoProximoID;
        private AreaResponsavelProcesso _areaResponsavelProcesso;
        private Relato _relato;
        private DiligenciaRelato _diligenciaRelato;
        private AprovacaoAdReferendum _aprovacaoAdReferendum;
        private RespostaRelatoCamara _respostaRelatoCamara;
        private RespostaRelatoPlenario _respostaRelatoPlenario;
        private HistoricoRelato _historicoRelatoAnterior;
        private HistoricoRelato _historicoRelatoProximo;

        internal static HistoricoRelatoBuilder CriarUmNovoHistorico()
        {
            return new HistoricoRelatoBuilder();
        }

        internal HistoricoRelatoBuilder ComHistoricoRelatoID(int historicoRelatoID)
        {
            _historicoRelatoID = historicoRelatoID;
            return this;
        }

        internal HistoricoRelatoBuilder ComAreaResponsavelProcessoID(int areaResponsavelProcessoID)
        {
            _areaResponsavelProcessoID = areaResponsavelProcessoID;
            return this;
        }

        internal HistoricoRelatoBuilder ComAreaResponsavelProcesso(AreaResponsavelProcesso areaResponsavelProcesso)
        {
            _areaResponsavelProcesso = areaResponsavelProcesso;
            _areaResponsavelProcessoID = areaResponsavelProcesso.AreaResponsavelProcessoID;
            return this;
        }

        internal HistoricoRelatoBuilder ComRelatoID(int relatoID)
        {
            _relatoID = relatoID;
            return this;
        }

        internal HistoricoRelatoBuilder ComRelato(Relato relato)
        {
            _relato = relato;
            _relatoID = relato.RelatoID;
            return this;
        }

        internal HistoricoRelatoBuilder ComDiligenciaRelatoID(int diligenciaRelatoID)
        {
            _diligenciaRelatoID = diligenciaRelatoID;
            return this;
        }

        internal HistoricoRelatoBuilder ComDiligenciaRelato(DiligenciaRelato diligenciaRelato)
        {
            _diligenciaRelato = diligenciaRelato;
            _diligenciaRelatoID = diligenciaRelato.DiligenciaRelatoID;
            return this;
        }

        internal HistoricoRelatoBuilder ComAprovacaoAdReferendumID(int aprovacaoAdReferendumID)
        {
            _aprovacaoAdReferendumID = aprovacaoAdReferendumID;
            return this;
        }

        internal HistoricoRelatoBuilder ComAprovacaoAdReferendum(AprovacaoAdReferendum aprovacaoAdReferendum)
        {
            _aprovacaoAdReferendum = aprovacaoAdReferendum;
            _aprovacaoAdReferendumID = aprovacaoAdReferendum.AprovacaoAdReferendumID;
            return this;
        }

        internal HistoricoRelatoBuilder ComRespostaRelatoCamaraID(int respostaRelatoCamaraID)
        {
            _respostaRelatoCamaraID = respostaRelatoCamaraID;
            return this;
        }

        internal HistoricoRelatoBuilder ComRespostaRelatoCamara(RespostaRelatoCamara respostaRelatoCamara)
        {
            _respostaRelatoCamara = respostaRelatoCamara;
            _respostaRelatoCamaraID = respostaRelatoCamara.RespostaRelatoCamaraID;
            return this;
        }

        internal HistoricoRelatoBuilder ComRespostaRelatoPlenarioID(int respostaRelatoPlenarioID)
        {
            _respostaRelatoPlenarioID = respostaRelatoPlenarioID;
            return this;
        }

        internal HistoricoRelatoBuilder ComRespostaRelatoPlenario(RespostaRelatoPlenario respostaRelatoPlenario)
        {
            _respostaRelatoPlenario = respostaRelatoPlenario;
            _respostaRelatoPlenarioID = respostaRelatoPlenario.RespostaRelatoPlenarioID;
            return this;
        }

        internal HistoricoRelatoBuilder ComSituacao(ESituacaoHistoricoRelato situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal HistoricoRelatoBuilder ComHistoricoRelatoAnteriorID(int historicoRelatoAnteriorID)
        {
            _historicoRelatoAnteriorID = historicoRelatoAnteriorID;
            return this;
        }

        internal HistoricoRelatoBuilder ComHistoricoRelatoAnterior(HistoricoRelato historicoRelatoAnterior)
        {
            _historicoRelatoAnterior = historicoRelatoAnterior;
            _historicoRelatoAnteriorID = historicoRelatoAnterior.HistoricoRelatoID;
            return this;
        }

        internal HistoricoRelatoBuilder ComHistoricoRelatoProximoID(int historicoRelatoProximoID)
        {
            _historicoRelatoProximoID = historicoRelatoProximoID;
            return this;
        }

        internal HistoricoRelatoBuilder ComHistoricoRelatoProximo(HistoricoRelato historicoRelatoProximo)
        {
            _historicoRelatoProximo = historicoRelatoProximo;
            _historicoRelatoProximoID = historicoRelatoProximo.HistoricoRelatoID;
            return this;
        }

        internal HistoricoRelato Criar()
        {
            return new HistoricoRelato
            {
                AprovacaoAdReferendum = _aprovacaoAdReferendum,
                AprovacaoAdReferendumID = _aprovacaoAdReferendumID,
                AreaResponsavelProcesso = _areaResponsavelProcesso,
                AreaResponsavelProcessoID = _areaResponsavelProcessoID,
                DiligenciaRelato = _diligenciaRelato,
                DiligenciaRelatoID = _diligenciaRelatoID,
                HistoricoRelatoAnterior = _historicoRelatoAnterior,
                HistoricoRelatoAnteriorID = _historicoRelatoAnteriorID,
                HistoricoRelatoID = _historicoRelatoID,
                HistoricoRelatoProximo = _historicoRelatoProximo,
                HistoricoRelatoProximoID = _historicoRelatoProximoID,
                Relato = _relato,
                RelatoID = _relatoID,
                RespostaRelatoCamara = _respostaRelatoCamara,
                RespostaRelatoCamaraID = _respostaRelatoCamaraID,
                RespostaRelatoPlenario = _respostaRelatoPlenario,
                RespostaRelatoPlenarioID = _respostaRelatoPlenarioID,
                SituacaoValorID = _situacaoValorID
            };
        }
       
    }
}