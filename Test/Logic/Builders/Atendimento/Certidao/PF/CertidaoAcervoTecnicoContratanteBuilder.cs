namespace Test.Logic.Builders.Atendimento.Certidao.PF
{
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Atendimento.Certidao.PF;
    using System;
    using System.Collections.Generic;
    internal class CertidaoAcervoTecnicoContratanteBuilder
    {
        private int _certidaoAcervoTecnicoContratanteID;
        private int _certidaoAcervoTecnicoID;
        private int _contratanteArtID;
        private string _nomeContratante;
        private string _cpfCnpjContratante;
        private string _tipoContratante;
        private string _numeroContrato;
        private decimal? _custoObraValorContrato;
        private string _acaoInstitucional;
        private DateTime _dataInicio;
        private DateTime? _previsaoTermino;
        private CertidaoAcervoTecnico _certidaoAcervoTecnico;
        private ContratanteArt _contratanteArt;
        private readonly List<CertidaoAcervoTecnicoContratanteAtividade> _atividades = new List<CertidaoAcervoTecnicoContratanteAtividade>();

        internal static CertidaoAcervoTecnicoContratanteBuilder CriarUmaNovaCertidaoAcervoTecnicoContratante()
        {
            return new CertidaoAcervoTecnicoContratanteBuilder();
        }

        internal CertidaoAcervoTecnicoContratanteBuilder ComCertidaoAcervoTecnicoContratanteID(int certidaoAcervoTecnicoContratanteID)
        {
            _certidaoAcervoTecnicoContratanteID = certidaoAcervoTecnicoContratanteID;
            return this;
        }

        internal CertidaoAcervoTecnicoContratanteBuilder ComCertidaoAcervoTecnicoID(int certidaoAcervoTecnicoID)
        {
            _certidaoAcervoTecnicoID = certidaoAcervoTecnicoID;
            return this;
        }

        internal CertidaoAcervoTecnicoContratanteBuilder ComCertidaoAcervoTecnico(CertidaoAcervoTecnico certidaoAcervoTecnico)
        {
            _certidaoAcervoTecnico = certidaoAcervoTecnico;
            _certidaoAcervoTecnicoID = certidaoAcervoTecnico.CertidaoAcervoTecnicoID;
            return this;
        }

        internal CertidaoAcervoTecnicoContratanteBuilder ComContratanteArtID(int contratanteArtID)
        {
            _contratanteArtID = contratanteArtID;
            return this;
        }

        internal CertidaoAcervoTecnicoContratanteBuilder ComContratanteArt(ContratanteArt contratanteArt)
        {
            _contratanteArt = contratanteArt;
            _contratanteArtID = contratanteArt.ContratanteArtID;
            return this;
        }

        internal CertidaoAcervoTecnicoContratanteBuilder ComNomeContratante(string nomeContratante)
        {
            _nomeContratante = nomeContratante;
            return this;
        }

        internal CertidaoAcervoTecnicoContratanteBuilder ComCpfCnpjContratante(string cpfCnpjContratante)
        {
            _cpfCnpjContratante = cpfCnpjContratante;
            return this;
        }

        internal CertidaoAcervoTecnicoContratanteBuilder ComTipoContratante(string tipoContratante)
        {
            _tipoContratante = tipoContratante;
            return this;
        }

        internal CertidaoAcervoTecnicoContratanteBuilder ComNumeroContrato(string numeroContrato)
        {
            _numeroContrato = numeroContrato;
            return this;
        }

        internal CertidaoAcervoTecnicoContratanteBuilder ComCustoObraValorContrato(decimal custoObraValorContrato)
        {
            _custoObraValorContrato = custoObraValorContrato;
            return this;
        }

        internal CertidaoAcervoTecnicoContratanteBuilder ComAcaoInstitucional(string acaoInstitucional)
        {
            _acaoInstitucional = acaoInstitucional;
            return this;
        }

        internal CertidaoAcervoTecnicoContratanteBuilder ComDataInicio(DateTime dataInicio)
        {
            _dataInicio = dataInicio;
            return this;
        }

        internal CertidaoAcervoTecnicoContratanteBuilder ComPrevisaoTermino(DateTime previsaoTermino)
        {
            _previsaoTermino = previsaoTermino;
            return this;
        }

        internal CertidaoAcervoTecnicoContratanteBuilder AdicionarAtividade(CertidaoAcervoTecnicoContratanteAtividade acervoTecnicoContratanteAtividade)
        {
            _atividades.Add(acervoTecnicoContratanteAtividade);
            return this;
        }

        internal CertidaoAcervoTecnicoContratante Criar()
        {
            return new CertidaoAcervoTecnicoContratante
            {
                CertidaoAcervoTecnicoID = _certidaoAcervoTecnicoID,
                ContratanteArtID = _contratanteArtID,
                ContratanteArt = _contratanteArt,
                CertidaoAcervoTecnico = _certidaoAcervoTecnico,
                CertidaoAcervoTecnicoContratanteID = _certidaoAcervoTecnicoContratanteID,
                CpfCnpjContratante = _cpfCnpjContratante,
                NomeContratante = _nomeContratante,
                TipoContratante = _tipoContratante,
                Atividades = _atividades,
                AcaoInstitucional = _acaoInstitucional,
                CustoObraValorContrato = _custoObraValorContrato,
                DataInicio = _dataInicio,
                NumeroContrato = _numeroContrato,
                PrevisaoTermino = _previsaoTermino,
            };
        }
    }
}