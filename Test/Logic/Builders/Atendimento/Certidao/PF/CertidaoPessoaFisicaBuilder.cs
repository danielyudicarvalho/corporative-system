namespace Test.Logic.Builders.Atendimento.Certidao.PF
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Atendimento.Certidao.PF;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using System;
    using System.Collections.Generic;
    using System.Collections.Specialized;

    internal class CertidaoPessoaFisicaBuilder
    {
        private int _certidaoPessoaFisicaID;
        private Guid _numero;
        private ETipoCertidaoPF _tipoCertidaoPFValorID;
        private int _profissionalPessoaID;
        private string _nome;
        private string _rg;
        private EUF _ufRgID;
        private string _numeroRegistro;
        private string _numeroVisto;
        private string _registroNacionalProfissional;
        private EUF _ufRegistroValorID;
        private string _titulo;
        private string _endereco;
        private string _informacoesComplementares;
        private int? _seloInicial;
        private int? _seloFinal;
        private DateTime? _dataValidade;
        private DateTime? dataRegistro;
        private ESituacaoCertidaoPessoaFisica _situacaoValorID;
        private int? _processoID;
        private int? sumarioAnexoID;
        private ETipoSelo tipoSeloValorID;
        private ProfissionalSistema _profissionalSistema;
        private Processo _processo;
        private readonly List<CertidaoAcervoTecnico> _cats = new List<CertidaoAcervoTecnico>();
        private readonly List<TituloCertidaoPessoaFisica> _titulos = new List<TituloCertidaoPessoaFisica>();
        private readonly IList<ProcessoAdmDocumento> documentosAtestado = new List<ProcessoAdmDocumento>();

        internal static CertidaoPessoaFisicaBuilder CriarUmaNovaCertidaoPessoaFisica()
        {
            return new CertidaoPessoaFisicaBuilder();
        }

        internal CertidaoPessoaFisicaBuilder ComCertidaoPessoaFisicaID(int certidaoPessoaFisicaID)
        {
            _certidaoPessoaFisicaID = certidaoPessoaFisicaID;
            return this;
        }

        internal CertidaoPessoaFisicaBuilder ComNumero(Guid numero)
        {
            _numero = numero;
            return this;
        }

        internal CertidaoPessoaFisicaBuilder ComTipoCertidao(ETipoCertidaoPF tipoCertidaoPFValorID)
        {
            _tipoCertidaoPFValorID = tipoCertidaoPFValorID;
            return this;
        }

        internal CertidaoPessoaFisicaBuilder ComProfissionalPessoaID(int profissionalPessoaID)
        {
            _profissionalPessoaID = profissionalPessoaID;
            return this;
        }

        internal CertidaoPessoaFisicaBuilder ComProfissionalSistema(ProfissionalSistema profissionalSistema)
        {
            _profissionalSistema = profissionalSistema;
            _profissionalPessoaID = profissionalSistema.PessoaID;
            return this;
        }

        internal CertidaoPessoaFisicaBuilder ComNome(string nome)
        {
            _nome = nome;
            return this;
        }

        internal CertidaoPessoaFisicaBuilder ComRg(string rg)
        {
            _rg = rg;
            return this;
        }

        internal CertidaoPessoaFisicaBuilder ComUfRgID(EUF ufRgID)
        {
            _ufRgID = ufRgID;
            return this;
        }

        internal CertidaoPessoaFisicaBuilder ComNumeroRegistro(string numeroRegistro)
        {
            _numeroRegistro = numeroRegistro;
            return this;
        }

        internal CertidaoPessoaFisicaBuilder ComNumeroVisto(string numeroVisto)
        {
            _numeroVisto = numeroVisto;
            return this;
        }

        internal CertidaoPessoaFisicaBuilder ComRegistroNacionalProfissional(string registroNacionalProfissional)
        {
            _registroNacionalProfissional = registroNacionalProfissional;
            return this;
        }

        internal CertidaoPessoaFisicaBuilder ComUfRegistro(EUF ufRegistroValorID)
        {
            _ufRegistroValorID = ufRegistroValorID;
            return this;
        }

        internal CertidaoPessoaFisicaBuilder ComTitulo(string titulo)
        {
            _titulo = titulo;
            return this;
        }

        internal CertidaoPessoaFisicaBuilder ComEndereco(string endereco)
        {
            _endereco = endereco;
            return this;
        }

        internal CertidaoPessoaFisicaBuilder ComInformacoesComplementares(string informacoesComplementares)
        {
            _informacoesComplementares = informacoesComplementares;
            return this;
        }

        internal CertidaoPessoaFisicaBuilder ComSeloInicial(int seloInicial)
        {
            _seloInicial = seloInicial;
            return this;
        }

        internal CertidaoPessoaFisicaBuilder ComSeloFinal(int seloFinal)
        {
            _seloFinal = seloFinal;
            return this;
        }

        internal CertidaoPessoaFisicaBuilder ComSumarioAnexoID(int sumarioAnexoID)
        {
            this.sumarioAnexoID = sumarioAnexoID;
            return this;
        }

        internal CertidaoPessoaFisicaBuilder ComDataValidade(DateTime dataValidade)
        {
            _dataValidade = dataValidade;
            return this;
        }
        internal CertidaoPessoaFisicaBuilder ComDataRegistro(DateTime dataRegistro)
        {
            this.dataRegistro = dataRegistro;
            return this;
        }


        internal CertidaoPessoaFisicaBuilder ComSituacao(ESituacaoCertidaoPessoaFisica situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal CertidaoPessoaFisicaBuilder ComProcessoID(int processoID)
        {
            _processoID = processoID;
            return this;
        }

        internal CertidaoPessoaFisicaBuilder ComTipoSeloValorID(ETipoSelo tipoSeloValorID)
        {
            this.tipoSeloValorID = tipoSeloValorID;
            return this;
        }

        internal CertidaoPessoaFisicaBuilder ComProcesso(Processo processo)
        {
            _processoID = processo.ProcessoID;
            _processo = processo;
            return this;
        }

        internal CertidaoPessoaFisicaBuilder AdicionarCat(CertidaoAcervoTecnico certidaoAcervoTecnico)
        {
            _cats.Add(certidaoAcervoTecnico);
            return this;
        }

        internal CertidaoPessoaFisicaBuilder AdicionarTitulo(TituloCertidaoPessoaFisica tituloCertidaoPessoaFisica)
        {
            _titulos.Add(tituloCertidaoPessoaFisica);
            return this;
        }

        internal CertidaoPessoaFisicaBuilder AdicionarDocumento(ProcessoAdmDocumento documento)
        {
            documentosAtestado.Add(documento);
            return this;
        }

        internal CertidaoPessoaFisica Criar()
        {
            return new CertidaoPessoaFisica
            {
                Cats = _cats,
                CertidaoPessoaFisicaID = _certidaoPessoaFisicaID,
                DataValidade = _dataValidade,
                Endereco = _endereco,
                InformacoesComplementares = _informacoesComplementares,
                Nome = _nome,
                Numero = _numero,
                NumeroRegistro = _numeroRegistro,
                NumeroVisto = _numeroVisto,
                Processo = _processo,
                ProcessoID = _processoID,
                ProfissionalPessoaID = _profissionalPessoaID,
                ProfissionalSistema = _profissionalSistema,
                RegistroNacionalProfissional = _registroNacionalProfissional,
                RG = _rg,
                SeloFinal = _seloFinal,
                SeloInicial = _seloInicial,
                SituacaoValorID = _situacaoValorID,
                TipoCertidaoPFValorID = _tipoCertidaoPFValorID,
                Titulo = _titulo,
                Titulos = _titulos,
                UFRegistroValorID = _ufRegistroValorID,
                UFRgID = _ufRgID,
                SumarioAnexoID =sumarioAnexoID,
                TipoSeloValorID = tipoSeloValorID,
                DocumentosAtestado = documentosAtestado,
                DataRegistro = dataRegistro,
            };
        }
    }
}