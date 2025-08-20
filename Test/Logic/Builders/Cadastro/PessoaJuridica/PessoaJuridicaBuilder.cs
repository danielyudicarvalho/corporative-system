namespace Test.Logic.Builders.Cadastro.PessoaJuridica
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using Endereco;
    using System.Collections.Generic;

    internal class PessoaJuridicaBuilder
    {
        private int _pessoaID;
        private string _nome;
        private string _cpfCnpj;
        private string _email;
        private string _razaoSocial;
        private ESituacaoPessoa _situacaoValorID;
        private ETipoEmpresa _tipoEmpresaValorID;
        private Pessoa _pessoa;
        private readonly List<Endereco> _enderecoes = new List<Endereco>();
        private readonly List<Telefone> _telefones = new List<Telefone>();
        private readonly List<GrupoAcesso> _grupoAcessos = new List<GrupoAcesso>();
        private readonly List<EntidadeClasseModalidade> _modalidades = new List<EntidadeClasseModalidade>();

        internal static PessoaJuridicaBuilder CriarUmaNovaPessoaJuridica()
        {
            return new PessoaJuridicaBuilder();
        }

        internal PessoaJuridicaBuilder ComPessoaID(int pessoaID)
        {
            _pessoaID = pessoaID;
            return this;
        }

        internal PessoaJuridicaBuilder ComNome(string nome)
        {
            _nome = nome;
            return this;
        }

        internal PessoaJuridicaBuilder ComCnpj(string cpfCnpj)
        {
            _cpfCnpj = cpfCnpj;
            return this;
        }

        internal PessoaJuridicaBuilder ComEmail(string email)
        {
            _email = email;
            return this;
        }

        internal PessoaJuridicaBuilder ComRazaoSocial(string razaoSocial)
        {
            _razaoSocial = razaoSocial;
            return this;
        }

        internal PessoaJuridicaBuilder ComSituacao(ESituacaoPessoa situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal PessoaJuridicaBuilder ComTipoEmpresa(ETipoEmpresa tipoEmpresaValorID)
        {
            _tipoEmpresaValorID = tipoEmpresaValorID;
            return this;
        }

        internal PessoaJuridicaBuilder AdicionarEndereco(Endereco endereco)
        {
            _enderecoes.Add(endereco);
            return this;
        }

        internal PessoaJuridicaBuilder ComEnderecoDeCorrespondecia()
        {
            var enderecoDeCorrespondencia = EnderecoBuilder
                .CriarUmNovoEndereco()
                .ComSituacao(ESituacaoEndereco.ATIVO)
                .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
                .ComBairro("Teste")
                .ComLogradouro("Teste")
                .ComCep("99999999")
                .Criar();

            _enderecoes.Add(enderecoDeCorrespondencia);
            return this;
        }

        internal PessoaJuridicaBuilder AdicionarTelefone(Telefone telefone)
        {
            _telefones.Add(telefone);
            return this;
        }

        internal PessoaJuridicaBuilder ComPessoa(Pessoa pessoa)
        {
            _pessoa = pessoa;
            return this;
        }

        internal PessoaJuridicaBuilder AdicionarGrupoAcesso(GrupoAcesso grupoAcesso)
        {
            _grupoAcessos.Add(grupoAcesso);
            return this;
        }

        internal PessoaJuridicaBuilder AdicionarEntidadeClasseModalidade(EntidadeClasseModalidade entidadeClasseModalidade)
        {
            _modalidades.Add(entidadeClasseModalidade);
            return this;
        }

        internal PessoaJuridica Criar()
        {
            var pessoaJuridica = new PessoaJuridica();
            if (_pessoa != null)
            {
                pessoaJuridica.PessoaID = _pessoa.PessoaID;
                pessoaJuridica.Nome = _pessoa.Nome;
                pessoaJuridica.CpfCnpj = _pessoa.CpfCnpj;
                pessoaJuridica.Email = _pessoa.Email;
                pessoaJuridica.SituacaoValorID = _pessoa.SituacaoValorID;
                pessoaJuridica.UsuarioCadastroID = _pessoa.UsuarioCadastroID;
                pessoaJuridica.DataCadastro = _pessoa.DataCadastro;
                pessoaJuridica.UsuarioAtualizacaoID = _pessoa.UsuarioAtualizacaoID;
                pessoaJuridica.DataAtualizacao = _pessoa.DataAtualizacao;
                pessoaJuridica.Solicitacoes = _pessoa.Solicitacoes;
                pessoaJuridica.Enderecos = _pessoa.Enderecos;
                pessoaJuridica.Telefones = _pessoa.Telefones;
                pessoaJuridica.Tarefas = _pessoa.Tarefas;
                pessoaJuridica.TitulosFinanceiro = _pessoa.TitulosFinanceiro;
                pessoaJuridica.Restricoes = _pessoa.Restricoes;
                pessoaJuridica.ResponsavelFichaVisita = _pessoa.ResponsavelFichaVisita;
                pessoaJuridica.LogEmails = _pessoa.LogEmails;
            }
            else
            {
                pessoaJuridica.PessoaID = _pessoaID;
                pessoaJuridica.Nome = _nome;
                pessoaJuridica.CpfCnpj = _cpfCnpj;
                pessoaJuridica.Email = _email;
                pessoaJuridica.SituacaoValorID = _situacaoValorID;
                pessoaJuridica.Enderecos = _enderecoes;
                pessoaJuridica.Telefones = _telefones;
            }

            pessoaJuridica.GrupoAcessos = _grupoAcessos;
            pessoaJuridica.Modalidades = _modalidades;
            pessoaJuridica.RazaoSocial = _razaoSocial;
            pessoaJuridica.TipoEmpresaValorID = _tipoEmpresaValorID;
            return pessoaJuridica;
        }
    }
}