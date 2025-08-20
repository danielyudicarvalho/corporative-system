namespace Test.Logic.Builders.Art
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Cadastro;
    using System;
    using System.Collections.Generic;

    internal class ObraServicoArtBuilder
    {
        private int _contratanteArtID;
        private DateTime _dataCelebracaoContrato;
        private string _numeroContrato;
        private int? _convenioID;
        private decimal _custoObraValorContrato;
        private ETipoAcaoInstitucional? _tipoAcaoInstitucionalValorID;
        private string _numeroConvenio;
        private DateTime _dataInicio;
        private DateTime _previsaoTermino;
        private string _finalidade;
        private int? _codigoObraPublica;
        private string _nomeProprietario;
        private ETipoContratante _tipoProprietarioID;
        private string _cpfCnpjProprietario;
        private bool? _atividadeRealizadaEscritorioProfissional;
        private bool _ehAposteriori;
        private bool _ehPericiaJudicial;
        private int? _finalidadeArtID;
        private FinalidadeArt _finalidadeArt;
        private ContratanteArt _contratanteArt;
        private Convenio _convenio;
        private readonly List<EnderecoArt> _enderecos = new List<EnderecoArt>();

        internal static ObraServicoArtBuilder CriarUmaNovaObraServico()
        {
            return new ObraServicoArtBuilder();
        }

        internal ObraServicoArtBuilder ComContratanteArtID(int contratanteArtID)
        {
            _contratanteArtID = contratanteArtID;
            return this;
        }

        internal ObraServicoArtBuilder ComContratante(ContratanteArt contratanteArt)
        {
            _contratanteArt = contratanteArt;
            _contratanteArtID = contratanteArt.ContratanteArtID;
            return this;
        }

        internal ObraServicoArtBuilder ComDataCelebracaoContrato(DateTime dataCelebracaoContrato)
        {
            _dataCelebracaoContrato = dataCelebracaoContrato;
            return this;
        }

        internal ObraServicoArtBuilder ComNumeroContrato(string numeroContrato)
        {
            _numeroContrato = numeroContrato;
            return this;
        }

        internal ObraServicoArtBuilder ComConvenio(Convenio convenio)
        {
            _convenio = convenio;
            _convenioID = convenio.ConvenioID;
            return this;
        }

        internal ObraServicoArtBuilder ComCustoObraValorContrato(decimal custoObraValorContrato)
        {
            _custoObraValorContrato = custoObraValorContrato;
            return this;
        }

        internal ObraServicoArtBuilder ComTipoAcaoInstitucional(ETipoAcaoInstitucional tipoAcaoInstitucionalValorID)
        {
            _tipoAcaoInstitucionalValorID = tipoAcaoInstitucionalValorID;
            return this;
        }

        internal ObraServicoArtBuilder ComNumeroConvenio(string numeroConvenio)
        {
            _numeroConvenio = numeroConvenio;
            return this;
        }

        internal ObraServicoArtBuilder ComDataInicio(DateTime dataInicio)
        {
            _dataInicio = dataInicio;
            return this;
        }

        internal ObraServicoArtBuilder ComPrevisaoTermino(DateTime previsaoTermino)
        {
            _previsaoTermino = previsaoTermino;
            return this;
        }

        internal ObraServicoArtBuilder ComFinalidade(string finalidade)
        {
            _finalidade = finalidade;
            return this;
        }

        internal ObraServicoArtBuilder ComFinalidadeArtID(int finalidadeArtID)
        {
            _finalidadeArtID = finalidadeArtID;
            return this;
        }

        internal ObraServicoArtBuilder ComFinalidade(FinalidadeArt finalidadeArt)
        {
            _finalidadeArt = finalidadeArt;
            _finalidadeArtID = finalidadeArt.FinalidadeArtID;
            return this;
        }

        internal ObraServicoArtBuilder ComCodigoObraPublica(int codigoObraPublica)
        {
            _codigoObraPublica = codigoObraPublica;
            return this;
        }

        internal ObraServicoArtBuilder ComNomeProprietario(string nomeProprietario)
        {
            _nomeProprietario = nomeProprietario;
            return this;
        }

        internal ObraServicoArtBuilder ComTipoProprietario(ETipoContratante tipoProprietarioID)
        {
            _tipoProprietarioID = tipoProprietarioID;
            return this;
        }

        internal ObraServicoArtBuilder ComCpfCnpjProprietario(string cpfCnpjProprietario)
        {
            _cpfCnpjProprietario = cpfCnpjProprietario;
            return this;
        }

        internal ObraServicoArtBuilder ComAtividadeRealizadaEscritorioProfissional()
        {
            _atividadeRealizadaEscritorioProfissional = true;
            return this;
        }

        internal ObraServicoArtBuilder EhAposteriori()
        {
            _ehAposteriori = true;
            return this;
        }

        internal ObraServicoArtBuilder EhPericiaJudicial()
        {
            _ehPericiaJudicial = true;
            return this;
        }

        internal ObraServicoArtBuilder AdicionarEndereco(EnderecoArt enderecoArt)
        {
            _enderecos.Add(enderecoArt);
            return this;
        }

        internal ObraServicoArt Criar()
        {
            return new ObraServicoArt
            {
                ConvenioID = _convenioID,
                Convenio = _convenio,
                CustoObraValorContrato = _custoObraValorContrato,
                AtividadeRealizadaEscritorioProfissional = _atividadeRealizadaEscritorioProfissional,
                CodigoObraPublica = _codigoObraPublica,
                ContratanteArtID = _contratanteArtID,
                CpfCnpjProprietario = _cpfCnpjProprietario,
                DataCelebracaoContrato = _dataCelebracaoContrato,
                DataInicio = _dataInicio,
                EhAposteriori = _ehAposteriori,
                EhPericiaJudicial = _ehPericiaJudicial,
                Finalidade = _finalidade,
                NomeProprietario = _nomeProprietario,
                NumeroContrato = _numeroContrato,
                NumeroConvenio = _numeroConvenio,
                PrevisaoTermino = _previsaoTermino,
                TipoAcaoInstitucionalValorID = _tipoAcaoInstitucionalValorID,
                TipoProprietarioID = _tipoProprietarioID,
                ContratanteArt = _contratanteArt,
                Enderecos = _enderecos,
                FinalidadeArt = _finalidadeArt,
                FinalidadeArtID = _finalidadeArtID
            };
        }
    }
}