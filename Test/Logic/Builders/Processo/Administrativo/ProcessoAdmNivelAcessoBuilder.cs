namespace Test.Logic.Builders.Processo.Administrativo
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.Administrativo;

    internal class ProcessoAdmNivelAcessoBuilder
    {
        private int _processoAdmNivelAcessoID;
        private int _processoAdministrativoID;
        private int _usuarioID;
        private ESituacao _situacaoValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private int? _usuarioAtualizacaoID;
        private DateTime? _dataAtualizacao;
        private ProcessoAdministrativo _processoAdministrativo;
        private Usuario _usuarioCadastro;
        private Usuario _usuarioAtualizacao;
        private Usuario _usuario;

        internal static ProcessoAdmNivelAcessoBuilder CriarUmProcessoAdmNivelAcesso()
        {
            return new ProcessoAdmNivelAcessoBuilder();
        }

        internal ProcessoAdmNivelAcessoBuilder ComProcessoAdmNivelAcessoID(int processoAdmNivelAcessoID)
        {
            _processoAdmNivelAcessoID = processoAdmNivelAcessoID;
            return this;
        }

        internal ProcessoAdmNivelAcessoBuilder ComProcessoAdministrativoID(int processoAdministrativoID)
        {
            _processoAdministrativoID = processoAdministrativoID;
            return this;
        }

        internal ProcessoAdmNivelAcessoBuilder ComUsuarioID(int usuarioID)
        {
            _usuarioID = usuarioID;
            return this;
        }

        internal ProcessoAdmNivelAcessoBuilder ComSituacao(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ProcessoAdmNivelAcessoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal ProcessoAdmNivelAcessoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal ProcessoAdmNivelAcessoBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            _usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal ProcessoAdmNivelAcessoBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            _dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal ProcessoAdmNivelAcessoBuilder ComProcessoAdministrativo(ProcessoAdministrativo processoAdministrativo)
        {
            _processoAdministrativo = processoAdministrativo;
            _processoAdministrativoID = processoAdministrativo.ProcessoAdministrativoID;
            return this;
        }

        internal ProcessoAdmNivelAcessoBuilder ComUsuarioCadastro(Usuario usuarioCadastro)
        {
            _usuarioCadastro = usuarioCadastro;
            _usuarioCadastroID = usuarioCadastro.UsuarioID;
            return this;
        }

        internal ProcessoAdmNivelAcessoBuilder ComUsuarioAtualizacao(Usuario usuarioAtualizacao)
        {
            _usuarioAtualizacao = usuarioAtualizacao;
            _usuarioAtualizacaoID = usuarioAtualizacao.UsuarioID;
            return this;
        }

        internal ProcessoAdmNivelAcessoBuilder ComUsuario(Usuario usuario)
        {
            _usuario = usuario;
            _usuarioID = _usuario.UsuarioID;
            return this;
        }

        internal ProcessoAdmNivelAcesso Criar()
        {
            return new ProcessoAdmNivelAcesso
            {
                UsuarioID = _usuarioID,
                ProcessoAdministrativo = _processoAdministrativo,
                DataAtualizacao = _dataAtualizacao,
                DataCadastro = _dataCadastro,
                ProcessoAdmNivelAcessoID = _processoAdmNivelAcessoID,
                ProcessoAdministrativoID = _processoAdministrativoID,
                SituacaoValorID = _situacaoValorID,
                UsuarioAtualizacao = _usuarioAtualizacao,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                UsuarioCadastro = _usuarioCadastro,
                UsuarioCadastroID = _usuarioCadastroID,
                Usuario = _usuario
            };
        }
    }
}