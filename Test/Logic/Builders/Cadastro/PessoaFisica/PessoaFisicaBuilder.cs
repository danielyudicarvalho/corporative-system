namespace Test.Logic.Builders.Cadastro.PessoaFisica
{
    using Autenticacao.Usuario;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Entities.Fiscalizacao.Denuncia;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using System;
    using System.Collections.Generic;

    internal class PessoaFisicaBuilder
    {
        private string _rg;
        private EUF? _ufRG;
        private ETipoEstadoCivil? _tipoEstadoCivilID;
        private ETipoSexo? _tipoSexoID;
        private DateTime? _dataNascimento;
        private string _naturalidade;
        private int? _municipioNaturalidadeID;
        private int? _municipioEleitoralID;
        private string _nomePai;
        private string _nomeMae;
        private EPais? _paisNaturalidadeID;
        private EPais? _paisNacionalidadeID;
        private ETipoNecessidadeEspecial? _tipoNecessidadeEspecialValorID;
        private ETipoSanguineo? _tipoSanguineoValorID;
        private EFatorRH? _fatorRHValorID;
        private DateTime? _dataEmissaoRG;
        private int? _orgaoEmissorID;
        private string _numeroTituloEleitoral;
        private short? _zonaEleitoral;
        private short? _secaoEleitoral;
        private Municipio _municipio;
        private Municipio _municipioEleitoral;
        private OrgaoEmissor _orgaoEmissor;
        private Pessoa _pessoa;
        private readonly List<Usuario> _usuarios = new List<Usuario>();
        private readonly List<FichaVisita> _fichasDeVisitasFiscalizadas = new List<FichaVisita>();
        private readonly List<DenunciaFiscalizacao> _denuncias = new List<DenunciaFiscalizacao>();
        private readonly IList<PessoaArea> _pessoasAreas = new List<PessoaArea>();
        private readonly List<Colaborador> _colaboradores = new List<Colaborador>();
        private readonly List<ContaBancaria> _contasBancarias = new List<ContaBancaria>();
        private readonly List<ChavePix> _chavesPix = new List<ChavePix>();

        internal static PessoaFisicaBuilder CriarUmaNovaPessoaFisica()
        {
            return new PessoaFisicaBuilder();
        }

        internal PessoaFisicaBuilder ComRg(string rg)
        {
            _rg = rg;
            return this;
        }

        internal PessoaFisicaBuilder ComUfRG(EUF ufRG)
        {
            _ufRG = ufRG;
            return this;
        }

        internal PessoaFisicaBuilder ComEstadoCivil(ETipoEstadoCivil tipoEstadoCivilID)
        {
            _tipoEstadoCivilID = tipoEstadoCivilID;
            return this;
        }

        internal PessoaFisicaBuilder ComSexo(ETipoSexo tipoSexoID)
        {
            _tipoSexoID = tipoSexoID;
            return this;
        }

        internal PessoaFisicaBuilder ComDataNascimento(DateTime dataNascimento)
        {
            _dataNascimento = dataNascimento;
            return this;
        }

        internal PessoaFisicaBuilder ComNaturalidade(string naturalidade)
        {
            _naturalidade = naturalidade;
            return this;
        }

        internal PessoaFisicaBuilder ComMunicipioNaturalidadeID(int municipioNaturalidadeID)
        {
            _municipioNaturalidadeID = municipioNaturalidadeID;
            return this;
        }

        internal PessoaFisicaBuilder ComMunicipioNaturalidade(Municipio municipioNaturalidade)
        {
            _municipio = municipioNaturalidade;
            _municipioNaturalidadeID = municipioNaturalidade.MunicipioID;
            return this;
        }

        internal PessoaFisicaBuilder ComMunicipioEleitoralID(int municipioEleitoralID)
        {
            _municipioEleitoralID = municipioEleitoralID;
            return this;
        }

        internal PessoaFisicaBuilder ComMunicipioEleitoralID(Municipio municipioEleitoral)
        {
            _municipioEleitoral = municipioEleitoral;
            _municipioEleitoralID = municipioEleitoral.MunicipioID;
            return this;
        }

        internal PessoaFisicaBuilder ComNomePai(string nomePai)
        {
            _nomePai = nomePai;
            return this;
        }

        internal PessoaFisicaBuilder ComNomeMae(string nomeMae)
        {
            _nomeMae = nomeMae;
            return this;
        }

        internal PessoaFisicaBuilder ComPaisNaturalidade(EPais paisNaturalidadeID)
        {
            _paisNaturalidadeID = paisNaturalidadeID;
            return this;
        }

        internal PessoaFisicaBuilder ComPaisNacionalidade(EPais paisNacionalidadeID)
        {
            _paisNacionalidadeID = paisNacionalidadeID;
            return this;
        }

        internal PessoaFisicaBuilder ComTipoNecessidadeEspecial(ETipoNecessidadeEspecial tipoNecessidadeEspecialValorID)
        {
            _tipoNecessidadeEspecialValorID = tipoNecessidadeEspecialValorID;
            return this;
        }

        internal PessoaFisicaBuilder ComTipoSanguineo(ETipoSanguineo tipoSanguineoValorID)
        {
            _tipoSanguineoValorID = tipoSanguineoValorID;
            return this;
        }

        internal PessoaFisicaBuilder ComFatorRH(EFatorRH fatorRHValorID)
        {
            _fatorRHValorID = fatorRHValorID;
            return this;
        }

        internal PessoaFisicaBuilder ComDataEmissaoRG(DateTime dataEmissaoRG)
        {
            _dataEmissaoRG = dataEmissaoRG;
            return this;
        }

        internal PessoaFisicaBuilder ComOrgaoEmissorID(int orgaoEmissorID)
        {
            _orgaoEmissorID = orgaoEmissorID;
            return this;
        }

        internal PessoaFisicaBuilder ComOrgaoEmissor(OrgaoEmissor orgaoEmissor)
        {
            _orgaoEmissor = orgaoEmissor;
            _orgaoEmissorID = orgaoEmissor.OrgaoEmissorID;
            return this;
        }

        internal PessoaFisicaBuilder ComNumeroTituloEleitoral(string numeroTituloEleitoral)
        {
            _numeroTituloEleitoral = numeroTituloEleitoral;
            return this;
        }

        internal PessoaFisicaBuilder ComZonaEleitoral(short zonaEleitoral)
        {
            _zonaEleitoral = zonaEleitoral;
            return this;
        }

        internal PessoaFisicaBuilder ComSecaoEleitoral(short secaoEleitoral)
        {
            _secaoEleitoral = secaoEleitoral;
            return this;
        }

        public PessoaFisicaBuilder AdicionarPessoaArea(PessoaArea pessoaArea)
        {
            _pessoasAreas.Add(pessoaArea);
            return this;
        }

        internal PessoaFisicaBuilder ComUsuario()
        {
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(66)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComSenha("sdfsfafsdfdsfadsfs")
                .ComPessoaID(_pessoa?.PessoaID ?? 1)
                .ComEmail("teste@teste.com")
                .Criar();

            _usuarios.Add(usuario);

            return this;

        }

        internal PessoaFisicaBuilder AdicionarUsuario(Usuario usuario)
        {
            _usuarios.Add(usuario);
            return this;
        }

        internal PessoaFisicaBuilder AdicionarFichaVisita(FichaVisita fichaVisita)
        {
            _fichasDeVisitasFiscalizadas.Add(fichaVisita);
            return this;
        }

        internal PessoaFisicaBuilder AdicionarDenunciaFiscalizacao(DenunciaFiscalizacao denunciaFiscalizacao)
        {
            _denuncias.Add(denunciaFiscalizacao);
            return this;
        }

        internal PessoaFisicaBuilder ComPessoa(Pessoa pessoa)
        {
            _pessoa = pessoa;
            return this;
        }

        internal PessoaFisicaBuilder AdicionarColaborador(Colaborador colaborador)
        {
            _colaboradores.Add(colaborador);
            return this;
        }

        internal PessoaFisicaBuilder AdicionarContaBancaria(ContaBancaria contaBancaria)
        {
            _contasBancarias.Add(contaBancaria);
            return this;
        }

        internal PessoaFisicaBuilder AdicionarChavePix(ChavePix chavePix)
        {
            _chavesPix.Add(chavePix);
            return this;
        }

        internal PessoaFisica Criar()
        {
            var pessoaFisica = new PessoaFisica();
            if (_pessoa != null)
            {
                pessoaFisica.PessoaID = _pessoa.PessoaID;
                pessoaFisica.Nome = _pessoa.Nome;
                pessoaFisica.CpfCnpj = _pessoa.CpfCnpj;
                pessoaFisica.Email = _pessoa.Email;
                pessoaFisica.SituacaoValorID = _pessoa.SituacaoValorID;
                pessoaFisica.UsuarioCadastroID = _pessoa.UsuarioCadastroID;
                pessoaFisica.DataCadastro = _pessoa.DataCadastro;
                pessoaFisica.UsuarioAtualizacaoID = _pessoa.UsuarioAtualizacaoID;
                pessoaFisica.DataAtualizacao = _pessoa.DataAtualizacao;
                pessoaFisica.Solicitacoes = _pessoa.Solicitacoes;
                pessoaFisica.Enderecos = _pessoa.Enderecos;
                pessoaFisica.Telefones = _pessoa.Telefones;
                pessoaFisica.Tarefas = _pessoa.Tarefas;
                pessoaFisica.TitulosFinanceiro = _pessoa.TitulosFinanceiro;
                pessoaFisica.Restricoes = _pessoa.Restricoes;
                pessoaFisica.ResponsavelFichaVisita = _pessoa.ResponsavelFichaVisita;
                pessoaFisica.LogEmails = _pessoa.LogEmails;
            }

            pessoaFisica.RG = _rg;
            pessoaFisica.UFRG = _ufRG;
            pessoaFisica.TipoEstadoCivilID = _tipoEstadoCivilID;
            pessoaFisica.TipoSexoID = _tipoSexoID;
            pessoaFisica.DataNascimento = _dataNascimento;
            pessoaFisica.Naturalidade = _naturalidade;
            pessoaFisica.MunicipioNaturalidadeID = _municipioNaturalidadeID;
            pessoaFisica.MunicipioEleitoralID = _municipioEleitoralID;
            pessoaFisica.NomePai = _nomePai;
            pessoaFisica.NomeMae = _nomeMae;
            pessoaFisica.PaisNaturalidadeID = _paisNaturalidadeID;
            pessoaFisica.PaisNacionalidadeID = _paisNacionalidadeID;
            pessoaFisica.TipoNecessidadeEspecialValorID = _tipoNecessidadeEspecialValorID;
            pessoaFisica.TipoSanguineoValorID = _tipoSanguineoValorID;
            pessoaFisica.FatorRHValorID = _fatorRHValorID;
            pessoaFisica.DataEmissaoRG = _dataEmissaoRG;
            pessoaFisica.OrgaoEmissorID = _orgaoEmissorID;
            pessoaFisica.NumeroTituloEleitoral = _numeroTituloEleitoral;
            pessoaFisica.ZonaEleitoral = _zonaEleitoral;
            pessoaFisica.SecaoEleitoral = _secaoEleitoral;
            pessoaFisica.MunicipioNaturalidade = _municipio;
            pessoaFisica.MunicipioEleitoral = _municipioEleitoral;
            pessoaFisica.OrgaoEmissor = _orgaoEmissor;
            pessoaFisica.Usuarios = _usuarios;
            pessoaFisica.FichasDeVisitasFiscalizadas = _fichasDeVisitasFiscalizadas;
            pessoaFisica.Denuncias = _denuncias;
            pessoaFisica.PessoasAreas = _pessoasAreas;
            pessoaFisica.Colaboradores = _colaboradores;
            pessoaFisica.ContasBancarias = _contasBancarias;
            pessoaFisica.ChavesPix = _chavesPix;
            return pessoaFisica;
        }
    }
}