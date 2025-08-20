namespace Test.Logic.Builders.Processo.Administrativo
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Entities.Cadastro;
    internal class ProcessoAdmInteressadoBuilder
    {
        private int _processoAdmInteressadoID;
        private int _processoAdministrativoID;
        private string _cpfCnpj;
        private string _nome;
        private string _email;
        private int? _pessoaID;
        private ESituacao _situacaoValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private int? _usuarioAtualizacaoID;
        private DateTime? _dataAtualizacao;
        private ProcessoAdministrativo _processoAdministrativo;
        private Usuario _usuarioCadastro;
        private Usuario _usuarioAtualizacao;
        private Pessoa _pessoa;

        internal static ProcessoAdmInteressadoBuilder CriarUmNovoProcessoAdmInteressado()
        {
            return new ProcessoAdmInteressadoBuilder();
        }

        internal ProcessoAdmInteressadoBuilder ComProcessoAdmInteressadoID(int processoAdmInteressadoID)
        {
            _processoAdmInteressadoID = processoAdmInteressadoID;
            return this;
        }

        internal ProcessoAdmInteressadoBuilder ComProcessoAdministrativoID(int processoAdministrativoID)
        {
            _processoAdministrativoID = processoAdministrativoID;
            return this;
        }

        internal ProcessoAdmInteressadoBuilder ComCpfCnpj(string cpfCnpj)
        {
            _cpfCnpj = cpfCnpj;
            return this;
        }

        internal ProcessoAdmInteressadoBuilder ComNome(string nome)
        {
            _nome = nome;
            return this;
        }

        internal ProcessoAdmInteressadoBuilder ComEmail(string email)
        {
            _email = email;
            return this;
        }

        internal ProcessoAdmInteressadoBuilder ComPessoaID(int pessoaID)
        {
            _pessoaID = pessoaID;
            return this;
        }

        internal ProcessoAdmInteressadoBuilder ComPessoa(Pessoa pessoa)
        {
            _pessoa = pessoa;
            _pessoaID = pessoa.PessoaID;
            return this;
        }

        internal ProcessoAdmInteressadoBuilder ComSituacao(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ProcessoAdmInteressadoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal ProcessoAdmInteressadoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal ProcessoAdmInteressadoBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            _usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal ProcessoAdmInteressadoBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            _dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal ProcessoAdmInteressadoBuilder ComProcessoAdministrativo(ProcessoAdministrativo processoAdministrativo)
        {
            _processoAdministrativo = processoAdministrativo;
            _processoAdministrativoID = processoAdministrativo.ProcessoAdministrativoID;
            return this;
        }

        internal ProcessoAdmInteressadoBuilder ComUsuarioCadastro(Usuario usuarioCadastro)
        {
            _usuarioCadastro = usuarioCadastro;
            _usuarioCadastroID = usuarioCadastro.UsuarioID;
            return this;
        }

        internal ProcessoAdmInteressadoBuilder ComUsuarioAtualizacao(Usuario usuarioAtualizacao)
        {
            _usuarioAtualizacao = usuarioAtualizacao;
            _usuarioAtualizacaoID = usuarioAtualizacao.UsuarioID;
            return this;
        }

        internal ProcessoAdmInteressado Criar()
        {
            return new ProcessoAdmInteressado
            {
                CpfCnpj = _cpfCnpj,
                DataAtualizacao = _dataAtualizacao,
                DataCadastro = _dataCadastro,
                Email = _email,
                Nome = _nome,
                PessoaID = _pessoaID,
                ProcessoAdmInteressadoID = _processoAdmInteressadoID,
                ProcessoAdministrativoID = _processoAdministrativoID,
                ProcessoAdministrativo = _processoAdministrativo,
                SituacaoValorID = _situacaoValorID,
                UsuarioAtualizacao = _usuarioAtualizacao,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                UsuarioCadastro = _usuarioCadastro,
                UsuarioCadastroID = _usuarioCadastroID,
                Pessoa = _pessoa
            };
        }
    }
}