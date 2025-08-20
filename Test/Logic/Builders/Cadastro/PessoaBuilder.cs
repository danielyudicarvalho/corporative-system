namespace Test.Logic.Builders.Cadastro
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Financeiro;
    using Endereco;
    using System.Collections.Generic;

    internal class PessoaBuilder
    {
        private int _pessoaID;
        private string _nome;
        private string _cpfCnpj;
        private string _email;
        private ESituacaoPessoa _situacaoValorID;
        private int _usuarioCadastroID;
        private readonly List<Domain.Logic.Entities.Cadastro.Endereco> _enderecos = new List<Domain.Logic.Entities.Cadastro.Endereco>();
        private readonly List<Telefone> _telefones = new List<Telefone>();
        private readonly List<ContaBancaria> _contasBancarias = new List<ContaBancaria>();
        private readonly List<ChavePix> _chavesPix = new List<ChavePix>();

        internal static PessoaBuilder CriarUmaNovaPessoa()
        {
            return new PessoaBuilder();
        }

        internal PessoaBuilder ComPessoaID(int pessoaID)
        {
            _pessoaID = pessoaID;
            return this;
        }

        internal PessoaBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal PessoaBuilder ComNome(string nome)
        {
            _nome = nome;
            return this;
        }

        internal PessoaBuilder ComCpfCnpj(string cpfCnpj)
        {
            _cpfCnpj = cpfCnpj;
            return this;
        }

        internal PessoaBuilder ComEmail(string email)
        {
            _email = email;
            return this;
        }

        internal PessoaBuilder ComSituacao(ESituacaoPessoa situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal PessoaBuilder AdicionarEndereco(Domain.Logic.Entities.Cadastro.Endereco endereco)
        {
            _enderecos.Add(endereco);
            return this;
        }

        internal PessoaBuilder AdicionarTelefone(Telefone telefone)
        {
            _telefones.Add(telefone);
            return this;
        }

        internal PessoaBuilder AdicionarContaBancaria(ContaBancaria contaBancaria)
        {
            _contasBancarias.Add(contaBancaria);
            return this;
        }

        internal PessoaBuilder ComEnderecoDeCorrespondecia()
        {
            var enderecoDeCorrespondencia = EnderecoBuilder
                .CriarUmNovoEndereco()
                .ComSituacao(ESituacaoEndereco.ATIVO)
                .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
                .ComNumero("1")
                .ComMunicipioID(12)
                .ComBairro("Teste")
                .ComLogradouro("Teste")
                .ComCep("99999999")
                .ComSituacao(ESituacaoEndereco.ATIVO)
                .Criar();

            _enderecos.Add(enderecoDeCorrespondencia);
            return this;
        }

        internal PessoaBuilder ComTelefoneCelular()
        {
            var telefoneCelular = TelefoneBuilder
               .CriarUmNovoTelefone()
                .ComNumero("99999999")
                .ComDDD(ECodigoDDD._67.Descricao())
                .ComOperadora(EOperadora.CLARO)
                .ComTipoTelefone(ETipoTelefone.CELULAR)
                .ComSituacao(ESituacaoTelefone.ATIVO)
                .Criar();

            _telefones.Add(telefoneCelular);
            return this;
        }

        internal PessoaBuilder AdicionarChavePix(ChavePix chavePix)
        {
            _chavesPix.Add(chavePix);
            return this;
        }

        internal Pessoa Criar()
        {
            return new Pessoa
            {
                PessoaID = _pessoaID,
                Nome = _nome,
                CpfCnpj = _cpfCnpj,
                Email = _email,
                SituacaoValorID = _situacaoValorID,
                Enderecos = _enderecos,
                UsuarioCadastroID = _usuarioCadastroID,
                ContasBancarias = _contasBancarias,
                Telefones = _telefones,
                ChavesPix = _chavesPix
            };
        }
    }
}