namespace Test.Logic.Builders.Atendimento.Certidao.PF
{
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Atendimento.Certidao.PF;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using System;
    using System.Collections.Generic;

    internal class CertidaoAcervoTecnicoBuilder
    {
        private int _certidaoPessoaFisicaID;
        private int _certidaoAcervoTecnicoID;
        private int _artID;
        private string _numero;
        private string _tipo;
        private DateTime _dataRegistro;
        private DateTime? _dataBaixa;
        private string _formaRegistro;
        private string _participacaoTecnica;
        private int? _empresaContratadaID;
        private string _nomeEmpresaContratada;
        private string _cnpjEmpresaContratada;
        private string _numeroArtVinculada;
        private string _numeroArtSubstituida;
        private DateTime? _dataCelebracaoContratoObraServico;
        private string _finalidadeObraServico;
        private string _nomeProprietarioObraServico;
        private string _cpfCnpjProprietarioObraServico;
        private string _observacao;
        private string _informacoesComplementares;
        private EOrigemArt origemArtValorID;

        private string enderecoObra;
        private string bairroObra;
        private string cepObra;
        private string cidadeObra;
        private string uFObra;


        private CertidaoPessoaFisica _certidaoPessoaFisica;
        private Art _art;
        private EmpresaSistema _empresaContratada;
        private readonly List<CertidaoAcervoTecnicoContratante> _contratantes = new List<CertidaoAcervoTecnicoContratante>();

        internal static CertidaoAcervoTecnicoBuilder CriarUmaNovaCertidaoAcervoTecnico()
        {
            return new CertidaoAcervoTecnicoBuilder();
        }

        internal CertidaoAcervoTecnicoBuilder ComCertidaoPessoaFisicaID(int certidaoPessoaFisicaID)
        {
            _certidaoPessoaFisicaID = certidaoPessoaFisicaID;
            return this;
        }

        internal CertidaoAcervoTecnicoBuilder ComCertidaoPessoaFisica(CertidaoPessoaFisica certidaoPessoaFisica)
        {
            _certidaoPessoaFisica = certidaoPessoaFisica;
            _certidaoPessoaFisicaID = certidaoPessoaFisica.CertidaoPessoaFisicaID;
            return this;
        }

        internal CertidaoAcervoTecnicoBuilder ComCertidaoAcervoTecnicoID(int certidaoAcervoTecnicoID)
        {
            _certidaoAcervoTecnicoID = certidaoAcervoTecnicoID;
            return this;
        }

        internal CertidaoAcervoTecnicoBuilder ComArtID(int artID)
        {
            _artID = artID;
            return this;
        }

        internal CertidaoAcervoTecnicoBuilder ComArt(Art art)
        {
            _art = art;
            return this;
        }

        internal CertidaoAcervoTecnicoBuilder ComOrigemArtValorID(EOrigemArt origemArtValorID)
        {
            this.origemArtValorID = origemArtValorID;
            return this;
        }

        internal CertidaoAcervoTecnicoBuilder ComNumero(string numero)
        {
            _numero = numero;
            return this;
        }

        internal CertidaoAcervoTecnicoBuilder ComTipo(string tipo)
        {
            _tipo = tipo;
            return this;
        }

        internal CertidaoAcervoTecnicoBuilder ComDataRegistro(DateTime dataRegistro)
        {
            _dataRegistro = dataRegistro;
            return this;
        }

        internal CertidaoAcervoTecnicoBuilder ComDataBaixa(DateTime dataBaixa)
        {
            _dataBaixa = dataBaixa;
            return this;
        }

        internal CertidaoAcervoTecnicoBuilder ComFormaRegistro(string formaRegistro)
        {
            _formaRegistro = formaRegistro;
            return this;
        }

        internal CertidaoAcervoTecnicoBuilder ComParticipacaoTecnica(string participacaoTecnica)
        {
            _participacaoTecnica = participacaoTecnica;
            return this;
        }

        internal CertidaoAcervoTecnicoBuilder ComEmpresaContratadaID(int empresaContratadaID)
        {
            _empresaContratadaID = empresaContratadaID;
            return this;
        }

        internal CertidaoAcervoTecnicoBuilder ComEmpresaContratada(EmpresaSistema empresaContratada)
        {
            _empresaContratada = empresaContratada;
            _empresaContratadaID = empresaContratada.PessoaID;
            _nomeEmpresaContratada = empresaContratada.Nome;
            _cnpjEmpresaContratada = empresaContratada.CpfCnpj;
            return this;
        }

        internal CertidaoAcervoTecnicoBuilder ComCnpjEmpresaContratada(string cnpjEmpresaContratada)
        {
            _cnpjEmpresaContratada = cnpjEmpresaContratada;
            return this;
        }

        internal CertidaoAcervoTecnicoBuilder ComNomeEmpresaContratada(string nomeEmpresaContratada)
        {
            _nomeEmpresaContratada = nomeEmpresaContratada;
            return this;
        }

        internal CertidaoAcervoTecnicoBuilder ComNumeroArtVinculada(string numeroArtVinculada)
        {
            _numeroArtVinculada = numeroArtVinculada;
            return this;
        }

        internal CertidaoAcervoTecnicoBuilder ComNumeroArtSubstituida(string numeroArtSubstituida)
        {
            _numeroArtSubstituida = numeroArtSubstituida;
            return this;
        }

        internal CertidaoAcervoTecnicoBuilder ComDataCelebracaoContratoObraServico(DateTime dataCelebracaoContratoObraServico)
        {
            _dataCelebracaoContratoObraServico = dataCelebracaoContratoObraServico;
            return this;
        }

        internal CertidaoAcervoTecnicoBuilder ComFinalidadeObraServico(string finalidadeObraServico)
        {
            _finalidadeObraServico = finalidadeObraServico;
            return this;
        }

        internal CertidaoAcervoTecnicoBuilder ComNomeProprietarioObraServico(string nomeProprietarioObraServico)
        {
            _nomeProprietarioObraServico = nomeProprietarioObraServico;
            return this;
        }

        internal CertidaoAcervoTecnicoBuilder ComCpfCnpjProprietarioObraServico(string cpfCnpjProprietarioObraServico)
        {
            _cpfCnpjProprietarioObraServico = cpfCnpjProprietarioObraServico;
            return this;
        }

        internal CertidaoAcervoTecnicoBuilder ComObservacao(string observacao)
        {
            _observacao = observacao;
            return this;
        }

        internal CertidaoAcervoTecnicoBuilder ComInformacoesComplementares(string informacoesComplementares)
        {
            _informacoesComplementares = informacoesComplementares;
            return this;
        }

        internal CertidaoAcervoTecnicoBuilder ComEnderecoObra(string enderecoObra)
        {
            this.enderecoObra = enderecoObra;
            return this;
        }

        internal CertidaoAcervoTecnicoBuilder ComBairroObra(string bairroObra)
        {
            this.bairroObra = bairroObra;
            return this;
        }

        internal CertidaoAcervoTecnicoBuilder ComCidadeObra(string cidadeObra)
        {
            this.cidadeObra = cidadeObra;
            return this;
        }

        internal CertidaoAcervoTecnicoBuilder ComCepObra(string cepObra)
        {
            this.cepObra = cepObra;
            return this;
        }

        internal CertidaoAcervoTecnicoBuilder ComUFObra(string uFObra)
        {
            this.uFObra = uFObra;
            return this;
        }

        internal CertidaoAcervoTecnicoBuilder AdicionarContratante(CertidaoAcervoTecnicoContratante contratante)
        {
            _contratantes.Add(contratante);
            return this;
        }

        internal CertidaoAcervoTecnico Criar()
        {
            return new CertidaoAcervoTecnico
            {
                Art = _art,
                ArtID = _artID,
                CertidaoAcervoTecnicoID = _certidaoAcervoTecnicoID,
                CertidaoPessoaFisica = _certidaoPessoaFisica,
                CertidaoPessoaFisicaID = _certidaoPessoaFisicaID,
                InformacoesComplementares = _informacoesComplementares,
                Contratantes = _contratantes,
                EmpresaContratada = _empresaContratada,
                CnpjEmpresaContratada = _cnpjEmpresaContratada,
                CpfCnpjProprietarioObraServico = _cpfCnpjProprietarioObraServico,
                DataBaixa = _dataBaixa,
                DataCelebracaoContratoObraServico = _dataCelebracaoContratoObraServico,
                DataRegistro = _dataRegistro,
                EmpresaContratadaID = _empresaContratadaID,
                FinalidadeObraServico = _finalidadeObraServico,
                FormaRegistro = _formaRegistro,
                NomeEmpresaContratada = _nomeEmpresaContratada,
                NomeProprietarioObraServico = _nomeProprietarioObraServico,
                Numero = _numero,
                NumeroArtSubstituida = _numeroArtSubstituida,
                NumeroArtVinculada = _numeroArtVinculada,
                Observacao = _observacao,
                ParticipacaoTecnica = _participacaoTecnica,
                Tipo = _tipo,
                OrigemArtValorID = origemArtValorID,
                EnderecoObra = enderecoObra,
                BairroObra = bairroObra,
                CepObra = cepObra,
                CidadeObra = cidadeObra,
                UFObra = uFObra,
                
            };
        }
    }
}