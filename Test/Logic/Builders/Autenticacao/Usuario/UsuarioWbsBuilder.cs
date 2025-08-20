namespace Test.Logic.Builders.Autenticacao.Usuario
{
    using System;
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Receituario.Credenciamento;
    internal class UsuarioWbsBuilder
    {
        private int _usuarioWbsID;
        private Guid _chaveAcesso;
        private string _cpfCnpj;
        private int? _pessoaID;
        private ESituacao _situacaoValorID;
        private Pessoa _pessoa;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;
        private readonly List<UsuarioWbsUrl> _urls = new List<UsuarioWbsUrl>();
        private readonly List<ReceitaAgroCredenciamento> _credenciados = new List<ReceitaAgroCredenciamento>();

        internal static UsuarioWbsBuilder CriarUmNovoUsuarioWbs()
        {
            return new UsuarioWbsBuilder();
        }

        internal UsuarioWbsBuilder ComUsuarioWbsID(int usuarioWbsID)
        {
            _usuarioWbsID = usuarioWbsID;
            return this;
        }

        internal UsuarioWbsBuilder ComChaveDeAcesso(Guid chaveAcesso)
        {
            _chaveAcesso = chaveAcesso;
            return this;
        }

        internal UsuarioWbsBuilder ComCpfCnpj(string cpfCnpj)
        {
            _cpfCnpj = cpfCnpj;
            return this;
        }

        internal UsuarioWbsBuilder ComPessoaID(int pessoaID)
        {
            _pessoaID = pessoaID;
            return this;
        }

        internal UsuarioWbsBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal UsuarioWbsBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal UsuarioWbsBuilder ComPessoa(Pessoa pessoa)
        {
            _pessoa = pessoa;
            _pessoaID = pessoa.PessoaID;
            _cpfCnpj = pessoa.CpfCnpj;
            return this;
        }

        internal UsuarioWbsBuilder ComSituacao(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal UsuarioWbsBuilder AdicionarUrl(UsuarioWbsUrl url)
        {
            _urls.Add(url);
            return this;
        }

        internal UsuarioWbsBuilder AdicionarCredenciado(ReceitaAgroCredenciamento receitaAgroCredenciamento)
        {
            _credenciados.Add(receitaAgroCredenciamento);
            return this;
        }

        internal UsuarioWbs Criar()
        {
            return new UsuarioWbs
            {
                UsuarioWbsID = _usuarioWbsID,
                ChaveAcesso = _chaveAcesso,
                CpfCnpj = _cpfCnpj,
                PessoaID = _pessoaID,
                Pessoa = _pessoa,
                SituacaoValorID = _situacaoValorID,
                Urls = _urls,
                Credenciados = _credenciados,
                DataCadastro = _dataCadastro,
                UsuarioCadastroID = _usuarioCadastroID
            };
        }
    }
}