namespace Test.Logic.Builders.Fiscalizacao.Ficha
{
    using System;
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.Cadastro;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Domain.Logic.Entities.Cadastro.PF;

    internal class FichaVisitaBuilder
    {
        private int _fichaVisitaID;
        private int? _fiscalPessoaID;
        private int? _pessoaProprietarioID;
        private string _cpfCnpjProprietario;
        private string _nomeProprietario;
        private string _email;
        private string _caixaPostalProprietario;
        private string _cepCaixaPostalProprietario;
        private string _cpfCnpjContratante;
        private string _nomeContratante;
        private string _emailContratante;
        private int? _pessoaContratanteID;
        private string _caixaPostalContratante;
        private string _cepCaixaPostalContratante;
        private DateTime? _dataVisita;
        private ETipoLocalObraServico? _tipoLocalValorID;
        private int? _tipoLocalMotivoFiscalizacaoID;
        private bool? _ehPropriedadeRural;
        private string _nomePropriedadeRural;
        private string _enderecoPropriedadeRural;
        private string _cartorioNumeroCedulaRural;
        private decimal? _cartorioValorCedulaRural;
        private string _cartorioNomeLocal;
        private string _cartorioNumeroRegistroCedula;
        private string _cartorioNomeCartorio;
        private int? _cartorioMunicipioID;
        private DateTime? _cartorioDataEmissao;
        private DateTime? _cartorioDataValidade;
        private int? _cartorioInstituicaoFinanceiraID;
        private string _observacao;
        private string _justificativaArquivamento;
        private ESituacaoFichaVisita _situacaoValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private int? _usuarioAtualizacaoID;
        private DateTime? _dataAtualizacao;
        private int? _artID;
        private int? _fichaVisitaPaiID;
        private string _numeroFichaVisitaMobile;
        private DateTime? _dataCadastroMobile;
        private DateTime? _dataTransmissao;
        private int? _usuarioTransmissaoID;
        private Municipio _cartorioMunicipio;
        private Usuario _usuarioCadastro;
        private Usuario _usuarioAtualizacao;
        private Usuario _usuarioTransmissao;
        private Pessoa _pessoaProprietario;
        private Pessoa _pessoaContratante;
        private PessoaFisica _fiscal;
        private Banco _cartorioInstituicaoFinanceira;
        private Art _art;
        private FichaVisita _fichaVisitaPai;
        private MotivoFiscalizacao _localObraServicoMotivoFiscalizacao;

        private readonly List<EnderecoFiscalizacao> _enderecosProprietario = new List<EnderecoFiscalizacao>();
        private readonly List<EnderecoFiscalizacao> _enderecosContratante = new List<EnderecoFiscalizacao>();
        private readonly List<EnderecoFiscalizacao> _enderecosObraServico = new List<EnderecoFiscalizacao>();


        internal static FichaVisitaBuilder CriarNovaFichaVisita()
        {
            return new FichaVisitaBuilder();
        }

        internal FichaVisitaBuilder ComFichaVisitaID(int fichaVisitaID)
        {
            this._fichaVisitaID = fichaVisitaID;
            return this;
        }

        internal FichaVisitaBuilder ComFiscalPessoaID(int? fiscalPessoaID)
        {
            this._fiscalPessoaID = fiscalPessoaID;
            return this;
        }

        internal FichaVisitaBuilder ComPessoaProprietarioID(int? pessoaProprietarioID)
        {
            this._pessoaProprietarioID = pessoaProprietarioID;
            return this;
        }

        internal FichaVisitaBuilder ComCpfCnpjProprietario(string cpfCnpjProprietario)
        {
            this._cpfCnpjProprietario = cpfCnpjProprietario;
            return this;
        }
        internal FichaVisitaBuilder ComNomeProprietario(string nomeProprietario)
        {
            this._nomeProprietario = nomeProprietario;
            return this;
        }

        internal FichaVisitaBuilder ComEmail(string email)
        {
            this._email = email;
            return this;
        }

        internal FichaVisitaBuilder ComCaixaPostalProprietario(string caixaPostalProprietario)
        {
            this._caixaPostalProprietario = caixaPostalProprietario;
            return this;
        }

        internal FichaVisitaBuilder ComCepCaixaPostalProprietario(string cepCaixaPostalProprietario)
        {
            this._cepCaixaPostalProprietario = cepCaixaPostalProprietario;
            return this;
        }

        internal FichaVisitaBuilder ComCpfCnpjContratante(string cpfCnpjContratante)
        {
            this._cpfCnpjContratante = cpfCnpjContratante;
            return this;
        }

        internal FichaVisitaBuilder ComNomeContratante(string nomeContratante)
        {
            this._nomeContratante = nomeContratante;
            return this;
        }

        internal FichaVisitaBuilder ComEmailContratante(string emailContratante)
        {
            this._emailContratante = emailContratante;
            return this;
        }

        internal FichaVisitaBuilder ComPessoaContratanteID(int? pessoaContratanteID)
        {
            this._pessoaContratanteID = pessoaContratanteID;
            return this;
        }

        internal FichaVisitaBuilder ComCaixaPostalContratante(string caixaPostalContratante)
        {
            this._caixaPostalContratante = caixaPostalContratante;
            return this;
        }

        internal FichaVisitaBuilder ComCepCaixaPostalContratante(string cepCaixaPostalContratante)
        {
            this._cepCaixaPostalContratante = cepCaixaPostalContratante;
            return this;
        }

        internal FichaVisitaBuilder ComDataVisita(DateTime? dataVisita)
        {
            this._dataVisita = dataVisita;
            return this;
        }

        internal FichaVisitaBuilder ComTipoLocalValorID(ETipoLocalObraServico? tipoLocalValorID)
        {
            this._tipoLocalValorID = tipoLocalValorID;
            return this;
        }

        internal FichaVisitaBuilder ComTipoLocalMotivoFiscalizacaoID(int? tipoLocalMotivoFiscalizacaoID)
        {
            this._tipoLocalMotivoFiscalizacaoID = tipoLocalMotivoFiscalizacaoID;
            return this;
        }

        internal FichaVisitaBuilder ComEhPropriedadeRural(bool? ehPropriedadeRural)
        {
            this._ehPropriedadeRural = ehPropriedadeRural;
            return this;
        }

        internal FichaVisitaBuilder ComNomePropriedadeRural(string nomePropriedadeRural)
        {
            this._nomePropriedadeRural = nomePropriedadeRural;
            return this;
        }

        internal FichaVisitaBuilder ComEnderecoPropriedadeRural(string enderecoPropriedadeRural)
        {
            this._enderecoPropriedadeRural = enderecoPropriedadeRural;
            return this;
        }

        internal FichaVisitaBuilder ComCartorioNumeroCedulaRural(string cartorioNumeroCedulaRural)
        {
            this._cartorioNumeroCedulaRural = cartorioNumeroCedulaRural;
            return this;
        }

        internal FichaVisitaBuilder ComCartorioValorCedulaRural(decimal? cartorioValorCedulaRural)
        {
            this._cartorioValorCedulaRural = cartorioValorCedulaRural;
            return this;
        }

        internal FichaVisitaBuilder ComCartorioNomeLocal(string cartorioNomeLocal)
        {
            this._cartorioNomeLocal = cartorioNomeLocal;
            return this;
        }

        internal FichaVisitaBuilder ComCartorioNumeroRegistroCedula(string cartorioNumeroRegistroCedula)
        {
            this._cartorioNumeroRegistroCedula = cartorioNumeroRegistroCedula;
            return this;
        }

        internal FichaVisitaBuilder ComCartorioNomeCartorio(string cartorioNomeCartorio)
        {
            this._cartorioNomeCartorio = cartorioNomeCartorio;
            return this;
        }

        internal FichaVisitaBuilder ComCartorioMunicipioID(int? cartorioMunicipioID)
        {
            this._cartorioMunicipioID = cartorioMunicipioID;
            return this;
        }

        internal FichaVisitaBuilder ComCartorioDataEmissao(DateTime? cartorioDataEmissao)
        {
            this._cartorioDataEmissao = cartorioDataEmissao;
            return this;
        }

        internal FichaVisitaBuilder ComCartorioDataValidade(DateTime? cartorioDataValidade)
        {
            this._cartorioDataValidade = cartorioDataValidade;
            return this;
        }

        internal FichaVisitaBuilder ComCartorioInstituicaoFinanceiraID(int? cartorioInstituicaoFinanceiraID)
        {
            this._cartorioInstituicaoFinanceiraID = cartorioInstituicaoFinanceiraID;
            return this;
        }

        internal FichaVisitaBuilder ComObservacao(string observacao)
        {
            this._observacao = observacao;
            return this;
        }

        //internal FichaVisitaBuilder ComTipoJustificativaArquivamentoValorID(ETipoJustificativaArquivamento? tipoJustificativaArquivamentoValorID)
        //{
        //    this._tipoJustificativaArquivamentoValorID = tipoJustificativaArquivamentoValorID;
        //    return this;
        //}

        internal FichaVisitaBuilder ComJustificativaArquivamento(string justificativaArquivamento)
        {
            this._justificativaArquivamento = justificativaArquivamento;
            return this;
        }

        internal FichaVisitaBuilder ComSituacaoValorID(ESituacaoFichaVisita situacaoValorID)
        {
            this._situacaoValorID = situacaoValorID;
            return this;
        }

        internal FichaVisitaBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this._usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal FichaVisitaBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this._dataCadastro = dataCadastro;
            return this;
        }

        internal FichaVisitaBuilder ComUsuarioAtualizacaoID(int? usuarioAtualizacaoID)
        {
            this._usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal FichaVisitaBuilder ComDataAtualizacao(DateTime? dataAtualizacao)
        {
            this._dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal FichaVisitaBuilder ComArtID(int? artID)
        {
            this._artID = artID;
            return this;
        }

        internal FichaVisitaBuilder ComFichaVisitaPaiID(int? fichaVisitaPaiID)
        {
            this._fichaVisitaPaiID = fichaVisitaPaiID;
            return this;
        }

        internal FichaVisitaBuilder ComNumeroFichaVisitaMobile(string numeroFichaVisitaMobile)
        {
            this._numeroFichaVisitaMobile = numeroFichaVisitaMobile;
            return this;
        }

        internal FichaVisitaBuilder ComDataCadastroMobile(DateTime? dataCadastroMobile)
        {
            this._dataCadastroMobile = dataCadastroMobile;
            return this;
        }

        internal FichaVisitaBuilder ComDataTransmissao(DateTime? dataTransmissao)
        {
            this._dataTransmissao = dataTransmissao;
            return this;
        }

        internal FichaVisitaBuilder ComUsuarioTransmissaoID(int? usuarioTransmissaoID)
        {
            this._usuarioTransmissaoID = usuarioTransmissaoID;
            return this;
        }

        internal FichaVisitaBuilder ComCartorioMunicipio(Municipio cartorioMunicipio)
        {
            this._cartorioMunicipio = cartorioMunicipio;
            return this;
        }

        internal FichaVisitaBuilder ComUsuarioCadastro(Usuario usuarioCadastro)
        {
            this._usuarioCadastro = usuarioCadastro;
            return this;
        }

        internal FichaVisitaBuilder ComUsuarioAtualizacao(Usuario usuarioAtualizacao)
        {
            this._usuarioAtualizacao = usuarioAtualizacao;
            return this;
        }

        internal FichaVisitaBuilder ComUsuarioTransmissao(Usuario usuarioTransmissao)
        {
            this._usuarioTransmissao = usuarioTransmissao;
            return this;
        }

        internal FichaVisitaBuilder ComPessoaProprietario(Pessoa pessoaProprietario)
        {
            this._pessoaProprietario = pessoaProprietario;
            return this;
        }

        internal FichaVisitaBuilder ComPessoaContratante(Pessoa pessoaContratante)
        {
            this._pessoaContratante = pessoaContratante;
            return this;
        }

        internal FichaVisitaBuilder ComFiscal(PessoaFisica fiscal)
        {
            this._fiscal = fiscal;
            return this;
        }

        internal FichaVisitaBuilder ComCartorioInstituicaoFinanceira(Banco cartorioInstituicaoFinanceira)
        {
            this._cartorioInstituicaoFinanceira = cartorioInstituicaoFinanceira;
            return this;
        }

        internal FichaVisitaBuilder ComArt(Art art)
        {
            this._art = art;
            return this;
        }

        internal FichaVisitaBuilder ComFichaVisitaPai(FichaVisita fichaVisitaPai)
        {
            this._fichaVisitaPai = fichaVisitaPai;
            return this;
        }

        internal FichaVisitaBuilder ComLocalObraServicoMotivoFiscalizacao(MotivoFiscalizacao localObraServicoMotivoFiscalizacao)
        {
            this._localObraServicoMotivoFiscalizacao = localObraServicoMotivoFiscalizacao;
            return this;
        }

        internal FichaVisitaBuilder ComEnderecosObraServicoSemCoordenada()
        {
            _enderecosObraServico.Add(CriarEndereco());
            return this;
        }

        internal FichaVisitaBuilder ComEnderecosObraServicoComCoordenada()
        {
            var endereco = CriarEndereco();
            endereco.AdicionarCoordenadaDD(-20.5917461M, -56.7892095M);
            _enderecosObraServico.Add(endereco);
            return this;
        }

        internal FichaVisitaBuilder ComEnderecosContratante()
        {
            _enderecosContratante.Add(CriarEndereco());
            return this;
        }

        internal FichaVisitaBuilder ComEnderecosProprietario()
        {
            _enderecosProprietario.Add(CriarEndereco());
            return this;
        }

        private EnderecoFiscalizacao CriarEndereco()
        {
            var enereco = EnderecoFiscalizacaoBuilder.CriarUmNovoEndereco()
                .ComMunicipioID(15)
                .ComBairro("Teste")
                .ComLogradouro("Teste")
                .ComCep("99999999")
                .ComNumero("151")
                .Criar();

            return enereco;
        }

        internal FichaVisita Criar()
        {
            return new FichaVisita
            {
                FichaVisitaID = _fichaVisitaID,
                FiscalPessoaID = _fiscalPessoaID,
                PessoaProprietarioID = _pessoaProprietarioID,
                CpfCnpjProprietario = _cpfCnpjProprietario,
                NomeProprietario = _nomeProprietario,
                Email = _email,
                CaixaPostalProprietario = _caixaPostalProprietario,
                CepCaixaPostalProprietario = _cepCaixaPostalProprietario,
                CpfCnpjContratante = _cpfCnpjContratante,
                NomeContratante = _nomeContratante,
                EmailContratante = _emailContratante,
                PessoaContratanteID = _pessoaContratanteID,
                CaixaPostalContratante = _caixaPostalContratante,
                CepCaixaPostalContratante = _cepCaixaPostalContratante,
                DataVisita = _dataVisita,
                TipoLocalValorID = _tipoLocalValorID,
                TipoLocalMotivoFiscalizacaoID = _tipoLocalMotivoFiscalizacaoID,
                EhPropriedadeRural = _ehPropriedadeRural,
                NomePropriedadeRural = _nomePropriedadeRural,
                EnderecoPropriedadeRural = _enderecoPropriedadeRural,
                CartorioNumeroCedulaRural = _cartorioNumeroCedulaRural,
                CartorioValorCedulaRural = _cartorioValorCedulaRural,
                CartorioNomeLocal = _cartorioNomeLocal,
                CartorioNumeroRegistroCedula = _cartorioNumeroRegistroCedula,
                CartorioNomeCartorio = _cartorioNomeCartorio,
                CartorioMunicipioID = _cartorioMunicipioID,
                CartorioDataEmissao = _cartorioDataEmissao,
                CartorioDataValidade = _cartorioDataValidade,
                CartorioInstituicaoFinanceiraID = _cartorioInstituicaoFinanceiraID,
                Observacao = _observacao,
                JustificativaArquivamento = _justificativaArquivamento,
                SituacaoValorID = _situacaoValorID,
                UsuarioCadastroID = _usuarioCadastroID,
                DataCadastro = _dataCadastro,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                DataAtualizacao = _dataAtualizacao,
                ArtID = _artID,
                FichaVisitaPaiID = _fichaVisitaPaiID,
                NumeroFichaVisitaMobile = _numeroFichaVisitaMobile,
                DataCadastroMobile = _dataCadastroMobile,
                DataTransmissao = _dataTransmissao,
                UsuarioTransmissaoID = _usuarioTransmissaoID,
                CartorioMunicipio = _cartorioMunicipio,
                UsuarioCadastro = _usuarioCadastro,
                UsuarioAtualizacao = _usuarioAtualizacao,
                UsuarioTransmissao = _usuarioTransmissao,
                PessoaProprietario = _pessoaProprietario,
                PessoaContratante = _pessoaContratante,
                Fiscal = _fiscal,
                CartorioInstituicaoFinanceira = _cartorioInstituicaoFinanceira,
                Art = _art,
                FichaVisitaPai = _fichaVisitaPai,
                LocalObraServicoMotivoFiscalizacao = _localObraServicoMotivoFiscalizacao,
                EnderecosObraServico = _enderecosObraServico,
                EnderecosContratante = _enderecosContratante,
                EnderecosProprietario = _enderecosProprietario

            };
        }
    }
}
