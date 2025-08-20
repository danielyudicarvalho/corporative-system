namespace Test.Logic.Builders.Cadastro.Postagem
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.Correios;
    using Domain.Logic.Entities.Cadastro.Postagem;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using Domain.Logic.Entities.Postagem;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Domain.Logic.Entities.Processo.Administrativo.Postagem;
    using System;
    using System.Collections.Generic;

    internal class ControlePostagemBuilder
    {
        private int _controlePostagemID;
        private string _numeroAR;
        private int? _autoInfracaoID;
        private int? _processoAdmPostagemID;
        public int? _processoAdmDocumentoID;
        public int? _processoAdmDocumentoDevolucaoARRecebidoID;
        private DateTime _dataCadastroAR;
        private int _usuarioCadastroARID;
        private DateTime? _dataPostagem;
        private int? _usuarioPostagemID;
        private DateTime? _dataRecebimento;
        private int? _usuarioRecebimentoID;
        private DateTime? _dataDevolucao;
        private int? _usuarioDevolucaoID;
        private int? _relatorioPostagemID;
        private string _logradouro;
        private string _numero;
        private string _cep;
        private string _bairro;
        private int? _municipioID;
        private string _complemento;
        private bool _maoPropria;
        private string _nome;
        private string _caixaPostal;
        private RelatorioPostagem _relatorioPostagem;
        private ProcessoAdmPostagem _processoAdmPostagem;
        private ProcessoAdmDocumento _processoAdmDocumento;
        private ProcessoAdmDocumento _processoAdmDocumentoDevolucaoARRecebido;
        private AutoInfracao _autoInfracao;
        private Municipio _municipio;
        private Usuario _usuarioPostagem;
        private Usuario _usuarioRecebimento;
        private Usuario _usuarioDevolucao;
        private readonly List<MotivoDevolucaoAR> _motivosDevolucaoAR = new List<MotivoDevolucaoAR>();

        internal static ControlePostagemBuilder CriarUmNovoControlePostagem()
        {
            return new ControlePostagemBuilder();
        }

        internal ControlePostagemBuilder ComControlePostagemID(int controlePostagemID)
        {
            _controlePostagemID = controlePostagemID;
            return this;
        }

        internal ControlePostagemBuilder ComNumeroAR(string numeroAR)
        {
            _numeroAR = numeroAR;
            return this;
        }

        internal ControlePostagemBuilder ComAutoInfracaoID(int autoInfracaoID)
        {
            _autoInfracaoID = autoInfracaoID;
            return this;
        }

        internal ControlePostagemBuilder ComAutoInfracao(AutoInfracao autoInfracao)
        {
            _autoInfracao = autoInfracao;
            _autoInfracaoID = autoInfracao.AutoInfracaoID;
            return this;
        }

        internal ControlePostagemBuilder ComProcessoAdmPostagemID(int processoAdmPostagemID)
        {
            _processoAdmPostagemID = processoAdmPostagemID;
            return this;
        }

        internal ControlePostagemBuilder ComProcessoAdmPostagem(ProcessoAdmPostagem processoAdmPostagem)
        {
            _processoAdmPostagem = processoAdmPostagem;
            _processoAdmPostagemID = processoAdmPostagem.ProcessoAdmPostagemID;
            return this;
        }

        internal ControlePostagemBuilder ComDataCadastroAR(DateTime dataCadastroAR)
        {
            _dataCadastroAR = dataCadastroAR;
            return this;
        }

        internal ControlePostagemBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroARID = usuarioCadastroID;
            return this;
        }

        internal ControlePostagemBuilder ComDataPostagem(DateTime dataPostagem)
        {
            _dataPostagem = dataPostagem;
            return this;
        }

        internal ControlePostagemBuilder ComUsuarioPostagemID(int usuarioPostagemID)
        {
            _usuarioPostagemID = usuarioPostagemID;
            return this;
        }

        internal ControlePostagemBuilder ComUsuarioPostagem(Usuario usuarioPostagem)
        {
            _usuarioPostagem = usuarioPostagem;
            _usuarioPostagemID = usuarioPostagem.UsuarioID;
            return this;
        }

        internal ControlePostagemBuilder ComDataRecebimento(DateTime dataRecebimento)
        {
            _dataRecebimento = dataRecebimento;
            return this;
        }

        internal ControlePostagemBuilder ComUsuarioRecebimentoID(int usuarioRecebimentoID)
        {
            _usuarioRecebimentoID = usuarioRecebimentoID;
            return this;
        }

        internal ControlePostagemBuilder ComUsuarioRecebimento(Usuario usuarioRecebimento)
        {
            _usuarioRecebimento = usuarioRecebimento;
            _usuarioRecebimentoID = usuarioRecebimento.UsuarioID;
            return this;
        }

        internal ControlePostagemBuilder ComDataDevolucao(DateTime dataDevolucao)
        {
            _dataDevolucao = dataDevolucao;
            return this;
        }

        internal ControlePostagemBuilder ComUsuarioDevolucaoID(int usuarioDevolucaoID)
        {
            _usuarioDevolucaoID = usuarioDevolucaoID;
            return this;
        }

        internal ControlePostagemBuilder ComUsuarioDevolucao(Usuario usuarioDevolucao)
        {
            _usuarioDevolucao = usuarioDevolucao;
            _usuarioDevolucaoID = usuarioDevolucao.UsuarioID;
            return this;
        }

        internal ControlePostagemBuilder ComRelatorioPostagemID(int relatorioPostagemID)
        {
            _relatorioPostagemID = relatorioPostagemID;
            return this;
        }

        internal ControlePostagemBuilder ComRelatorioPostagem(RelatorioPostagem relatorioPostagem)
        {
            _relatorioPostagem = relatorioPostagem;
            _relatorioPostagemID = relatorioPostagem.RelatorioPostagemID;
            return this;
        }

        internal ControlePostagemBuilder ComLogradouro(string logradouro)
        {
            _logradouro = logradouro;
            return this;
        }

        internal ControlePostagemBuilder ComNumero(string numero)
        {
            _numero = numero;
            return this;
        }

        internal ControlePostagemBuilder ComCep(string cep)
        {
            _cep = cep;
            return this;
        }

        internal ControlePostagemBuilder ComBairro(string bairro)
        {
            _bairro = bairro;
            return this;
        }

        internal ControlePostagemBuilder ComMunicipioID(int municipioID)
        {
            _municipioID = municipioID;
            return this;
        }

        internal ControlePostagemBuilder ComMunicipio(Municipio municipio)
        {
            _municipio = municipio;
            _municipioID = municipio.MunicipioID;
            return this;
        }

        internal ControlePostagemBuilder ComComplemento(string complemento)
        {
            _complemento = complemento;
            return this;
        }

        internal ControlePostagemBuilder ComMaoPropria()
        {
            _maoPropria = true;
            return this;
        }

        internal ControlePostagemBuilder ComNome(string nome)
        {
            _nome = nome;
            return this;
        }

        internal ControlePostagemBuilder ComCaixaPostal(string caixaPostal)
        {
            _caixaPostal = caixaPostal;
            return this;
        }

        internal ControlePostagemBuilder ComProcessoAdmDocumentoID(int processoAdmDocumentoID)
        {
            _processoAdmDocumentoID = processoAdmDocumentoID;
            return this;
        }

        internal ControlePostagemBuilder ComProcessoAdmDocumento(ProcessoAdmDocumento processoAdmDocumento)
        {
            _processoAdmDocumento = processoAdmDocumento;
            _processoAdmDocumentoID = processoAdmDocumento.ProcessoAdmDocumentoID;
            return this;
        }

        internal ControlePostagemBuilder ComProcessoAdmDocumentoDevolucaoARRecebidoID(int processoAdmDocumentoDevolucaoARRecebidoID)
        {
            _processoAdmDocumentoDevolucaoARRecebidoID = processoAdmDocumentoDevolucaoARRecebidoID;
            return this;
        }

        internal ControlePostagemBuilder ComProcessoAdmDocumentoDevolucaoARRecebido(ProcessoAdmDocumento processoAdmDocumentoDevolucaoARRecebido)
        {
            _processoAdmDocumentoDevolucaoARRecebido = processoAdmDocumentoDevolucaoARRecebido;
            _processoAdmDocumentoDevolucaoARRecebidoID = processoAdmDocumentoDevolucaoARRecebido.ProcessoAdmDocumentoID;
            return this;
        }

        internal ControlePostagemBuilder AdicionarMotivoDevolucaoAR(MotivoDevolucaoAR motivoDevolucaoAr)
        {
            _motivosDevolucaoAR.Add(motivoDevolucaoAr);
            return this;
        }

        internal ControlePostagem Criar()
        {
            return new ControlePostagem
            {
                AutoInfracao = _autoInfracao,
                AutoInfracaoID = _autoInfracaoID,
                Bairro = _bairro,
                CaixaPostal = _caixaPostal,
                Cep = _cep,
                Complemento = _complemento,
                ControlePostagemID = _controlePostagemID,
                DataCadastroAR = _dataCadastroAR,
                DataDevolucao = _dataDevolucao,
                DataPostagem = _dataPostagem,
                DataRecebimento = _dataRecebimento,
                Logradouro = _logradouro,
                MaoPropria = _maoPropria,
                MotivosDevolucaoAR = _motivosDevolucaoAR,
                Municipio = _municipio,
                MunicipioID = _municipioID,
                Nome = _nome,
                Numero = _numero,
                NumeroAR = _numeroAR,
                ProcessoAdmDocumento = _processoAdmDocumento,
                ProcessoAdmDocumentoID = _processoAdmDocumentoID,
                ProcessoAdmDocumentoDevolucaoARRecebido = _processoAdmDocumentoDevolucaoARRecebido,
                ProcessoAdmDocumentoDevolucaoARRecebidoID = _processoAdmDocumentoDevolucaoARRecebidoID,
                ProcessoAdmPostagem = _processoAdmPostagem,
                ProcessoAdmPostagemID = _processoAdmPostagemID,
                RelatorioPostagem = _relatorioPostagem,
                RelatorioPostagemID = _relatorioPostagemID,
                UsuarioCadastro = _usuarioDevolucao,
                UsuarioCadastroARID = _usuarioCadastroARID,
                UsuarioDevolucao = _usuarioDevolucao,
                UsuarioDevolucaoID = _usuarioDevolucaoID,
                UsuarioPostagem = _usuarioPostagem,
                UsuarioPostagemID = _usuarioPostagemID,
                UsuarioRecebimento = _usuarioRecebimento,
                UsuarioRecebimentoID = _usuarioRecebimentoID
            };
        }
    }
}