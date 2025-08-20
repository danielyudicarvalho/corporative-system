namespace Test.Logic.Builders.Diaria.Solicitacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Diaria.DeslocamentoTerrestre;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using System;
    using System.Collections.Generic;

    internal class DiariaSolicitacaoRoteiroBuilder
    {
        private int _diariaSolicitacaoRoteiroID;
        private int _diariaSolicitacaoID;
        private int _numero;
        private DateTime? _dataPrevisaoVoo;
        private DateTime _dataHoraInicio;
        private int _municipioOrigemID;
        private DateTime _dataHoraFim;
        private int _municipioDestinoID;
        private bool _comDeslocamentoTerrestre;
        private int? _diariaDeslocamentoTerrestreID;
        private EMeioTransporte _meioTransporteValorID;
        private string _justificativa;
        private bool _auxilioTraslado;
        private bool _retorno;
        private bool _cancelado;
        private ESituacaoDiariaSolicitacaoRoteiro _situacaoValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private DiariaSolicitacao _solicitacao;
        private Municipio _municipioOrigem;
        private Municipio _municipioDestino;
        private DiariaDeslocamentoTerrestre _deslocamentoTerrestre;
        private readonly List<DiariaSolicitacaoRoteiroCalculo> _calculos = new List<DiariaSolicitacaoRoteiroCalculo>();

        internal static DiariaSolicitacaoRoteiroBuilder CriarUmaNovaDiariaSolicitacaoRoteiro()
        {
            return new DiariaSolicitacaoRoteiroBuilder();
        }

        internal DiariaSolicitacaoRoteiroBuilder ComDiariaSolicitacaoRoteiroID(int diariaSolicitacaoRoteiroID)
        {
            _diariaSolicitacaoRoteiroID = diariaSolicitacaoRoteiroID;
            return this;
        }

        internal DiariaSolicitacaoRoteiroBuilder ComDiariaSolicitacaoID(int diariaSolicitacaoID)
        {
            _diariaSolicitacaoID = diariaSolicitacaoID;
            return this;
        }

        internal DiariaSolicitacaoRoteiroBuilder ComNumero(int numero)
        {
            _numero = numero;
            return this;
        }

        internal DiariaSolicitacaoRoteiroBuilder ComSolicitacao(DiariaSolicitacao solicitacao)
        {
            _solicitacao = solicitacao;
            _diariaSolicitacaoID = solicitacao.DiariaSolicitacaoID;
            return this;
        }

        internal DiariaSolicitacaoRoteiroBuilder ComDataPrevisaoVoo(DateTime dataPrevisaoVoo)
        {
            _dataPrevisaoVoo = dataPrevisaoVoo;
            return this;
        }

        internal DiariaSolicitacaoRoteiroBuilder ComDataHoraInicio(DateTime dataHoraInicio)
        {
            _dataHoraInicio = dataHoraInicio;
            return this;
        }

        internal DiariaSolicitacaoRoteiroBuilder ComMunicipioOrigemID(int municipioOrigemID)
        {
            _municipioOrigemID = municipioOrigemID;
            return this;
        }

        internal DiariaSolicitacaoRoteiroBuilder ComMunicipioOrigem(Municipio municipioOrigem)
        {
            _municipioOrigem = municipioOrigem;
            _municipioOrigemID = municipioOrigem.MunicipioID;
            return this;
        }

        internal DiariaSolicitacaoRoteiroBuilder ComDataHoraFim(DateTime dataHoraFim)
        {
            _dataHoraFim = dataHoraFim;
            return this;
        }

        internal DiariaSolicitacaoRoteiroBuilder ComMunicipioDestinoID(int municipioDestinoID)
        {
            _municipioDestinoID = municipioDestinoID;
            return this;
        }

        internal DiariaSolicitacaoRoteiroBuilder ComMunicipioDestino(Municipio municipioDestino)
        {
            _municipioDestino = municipioDestino;
            _municipioDestinoID = municipioDestino.MunicipioID;
            return this;
        }

        internal DiariaSolicitacaoRoteiroBuilder ComDiariaDeslocamentoTerrestreID(int diariaDeslocamentoTerrestreID)
        {
            _diariaDeslocamentoTerrestreID = diariaDeslocamentoTerrestreID;
            return this;
        }

        internal DiariaSolicitacaoRoteiroBuilder ComDeslocamentoTerrestre(DiariaDeslocamentoTerrestre deslocamentoTerrestre)
        {
            _deslocamentoTerrestre = deslocamentoTerrestre;
            _diariaDeslocamentoTerrestreID = deslocamentoTerrestre.DiariaDeslocamentoTerrestreID;
            return this;
        }

        internal DiariaSolicitacaoRoteiroBuilder ComMeioTransporte(EMeioTransporte meioTransporteValorID)
        {
            _meioTransporteValorID = meioTransporteValorID;
            return this;
        }

        internal DiariaSolicitacaoRoteiroBuilder ComJustificativa(string justificativa)
        {
            _justificativa = justificativa;
            return this;
        }

        internal DiariaSolicitacaoRoteiroBuilder ComAuxilioTraslado()
        {
            _auxilioTraslado = true;
            return this;
        }

        internal DiariaSolicitacaoRoteiroBuilder ComRetorno()
        {
            _retorno = true;
            return this;
        }

        internal DiariaSolicitacaoRoteiroBuilder SendoCancelado()
        {
            _cancelado = true;
            return this;
        }

        internal DiariaSolicitacaoRoteiroBuilder ComSituacao(ESituacaoDiariaSolicitacaoRoteiro situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DiariaSolicitacaoRoteiroBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DiariaSolicitacaoRoteiroBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal DiariaSolicitacaoRoteiroBuilder ComDeslocamentoTerrestre()
        {
            _comDeslocamentoTerrestre = true;
            return this;
        }

        internal DiariaSolicitacaoRoteiroBuilder AdicionarCalculo(DiariaSolicitacaoRoteiroCalculo calculo)
        {
            _calculos.Add(calculo);
            return this;
        }

        internal DiariaSolicitacaoRoteiro Criar()
        {
            return new DiariaSolicitacaoRoteiro
            {
                AuxilioTraslado = _auxilioTraslado,
                Cancelado = _cancelado,
                ComDeslocamentoTerrestre = _comDeslocamentoTerrestre,
                DataCadastro = _dataCadastro,
                DataHoraFim = _dataHoraFim,
                DataHoraInicio = _dataHoraInicio,
                DataPrevisaoVoo = _dataPrevisaoVoo,
                DeslocamentoTerrestre = _deslocamentoTerrestre,
                DiariaDeslocamentoTerrestreID = _diariaDeslocamentoTerrestreID,
                DiariaSolicitacaoID = _diariaSolicitacaoID,
                DiariaSolicitacaoRoteiroID = _diariaSolicitacaoRoteiroID,
                Justificativa = _justificativa,
                MeioTransporteValorID = _meioTransporteValorID,
                MunicipioDestino = _municipioDestino,
                MunicipioDestinoID = _municipioDestinoID,
                MunicipioOrigem = _municipioOrigem,
                MunicipioOrigemID = _municipioOrigemID,
                Numero = _numero,
                Retorno = _retorno,
                SituacaoValorID = _situacaoValorID,
                Solicitacao = _solicitacao,
                UsuarioCadastroID = _usuarioCadastroID,
                Calculos = _calculos
            };
        }
    }
}