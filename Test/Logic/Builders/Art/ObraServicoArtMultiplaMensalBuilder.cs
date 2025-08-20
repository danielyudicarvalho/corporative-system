namespace Test.Logic.Builders.Art
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Cadastro;
    using System;

    internal class ObraServicoArtMultiplaMensalBuilder
    {
        private int _contratanteArtID;
        private ETipoDocumento _tipoDocumentoValorID;
        private string _numeroDocumento;
        private string _numeroConvenio;
        private int? _convenioID;
        private decimal _valorContrato;
        private decimal? _valorArtIndividual;
        private DateTime _dataInicio;
        private DateTime _previsaoTermino;
        private ETipoAcaoInstitucional? _tipoAcaoInstitucionalValorID;
        private Convenio _convenio;
        private ContratanteArt _contratante;

        internal static ObraServicoArtMultiplaMensalBuilder CriarUmaNovaArtDeObraServico()
        {
            return new ObraServicoArtMultiplaMensalBuilder();
        }

        internal ObraServicoArtMultiplaMensalBuilder ComContratanteArtID(int contratanteArtID)
        {
            _contratanteArtID = contratanteArtID;
            return this;
        }

        internal ObraServicoArtMultiplaMensalBuilder ComContratante(ContratanteArt contratante)
        {
            _contratante = contratante;
            _contratanteArtID = contratante.ContratanteArtID;
            return this;
        }

        internal ObraServicoArtMultiplaMensalBuilder ComTipoDocumento(ETipoDocumento tipoDocumentoValorID)
        {
            _tipoDocumentoValorID = tipoDocumentoValorID;
            return this;
        }

        internal ObraServicoArtMultiplaMensalBuilder ComNumeroDocumento(string numeroDocumento)
        {
            _numeroDocumento = numeroDocumento;
            return this;
        }

        internal ObraServicoArtMultiplaMensalBuilder ComNumeroConvenio(string numeroConvenio)
        {
            _numeroConvenio = numeroConvenio;
            return this;
        }

        internal ObraServicoArtMultiplaMensalBuilder ComValorContrato(decimal valorContrato)
        {
            _valorContrato = valorContrato;
            return this;
        }

        internal ObraServicoArtMultiplaMensalBuilder ComValorArtIndividual(decimal valorArtIndividual)
        {
            _valorArtIndividual = valorArtIndividual;
            return this;
        }

        internal ObraServicoArtMultiplaMensalBuilder ComDataInicio(DateTime dataInicio)
        {
            _dataInicio = dataInicio;
            return this;
        }

        internal ObraServicoArtMultiplaMensalBuilder ComPrevisaoTermino(DateTime previsaoTermino)
        {
            _previsaoTermino = previsaoTermino;
            return this;
        }

        internal ObraServicoArtMultiplaMensalBuilder ComTipoAcaoInstitucional(ETipoAcaoInstitucional tipoAcaoInstitucionalValorID)
        {
            _tipoAcaoInstitucionalValorID = tipoAcaoInstitucionalValorID;
            return this;
        }

        internal ObraServicoArtMultiplaMensalBuilder ComConvenio(Convenio convenio)
        {
            _convenio = convenio;
            _numeroConvenio = convenio.Numero;
            _convenioID = convenio.ConvenioID;
            return this;
        }

        internal ObraServicoArtMultiplaMensal Criar()
        {
            return new ObraServicoArtMultiplaMensal
            {
                ContratanteArtID = _contratanteArtID,
                DataInicio = _dataInicio,
                PrevisaoTermino = _previsaoTermino,
                Convenio = _convenio,
                ConvenioID = _convenioID,
                NumeroConvenio = _numeroConvenio,
                NumeroDocumento = _numeroDocumento,
                TipoAcaoInstitucionalValorID = _tipoAcaoInstitucionalValorID,
                TipoDocumentoValorID = _tipoDocumentoValorID,
                ValorArtIndividual = _valorArtIndividual,
                ValorContrato = _valorContrato,
                ContratanteArt = _contratante
            };
        }
    }
}