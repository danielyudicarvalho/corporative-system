using System;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Processo.Administrativo;

namespace Test.Logic.Builders.Processo.Administrativo
{
    internal class ProcessoAdmMonitorBuilder
    {
        private int processoAdmMonitorID;
        private int processoAdministrativoID;
        private int usuarioID;
        private ESituacao situacaoValorID;
        private int usuarioCadastroID;
        private DateTime dataCadastro;
        private Usuario usuario;

        internal static ProcessoAdmMonitorBuilder CriarUmNovoProcessoAdmMonitorBuilder()
        {
            return new ProcessoAdmMonitorBuilder();
        }

        internal ProcessoAdmMonitorBuilder ComProcessoAdmMonitorID(int processoAdmMonitorID)
        {
            this.processoAdmMonitorID = processoAdmMonitorID;
            return this;
        }

        internal ProcessoAdmMonitorBuilder ComProcessoAdministrativoID(int processoAdministrativoID)
        {
            this.processoAdministrativoID = processoAdministrativoID;
            return this;
        }

        internal ProcessoAdmMonitorBuilder ComUsuarioID(int usuarioID)
        {
            this.usuarioID = usuarioID;
            return this;
        }

        internal ProcessoAdmMonitorBuilder ComUsuario(Usuario usuario)
        {
            this.usuario = usuario;
            usuarioID = usuario.UsuarioID;
            return this;
        }

        internal ProcessoAdmMonitorBuilder ComSituacaoValorID(ESituacao situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        internal ProcessoAdmMonitorBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal ProcessoAdmMonitorBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        internal ProcessoAdmMonitor Criar()
        {
            return new ProcessoAdmMonitor
            {
                ProcessoAdmMonitorID =  processoAdmMonitorID,
                ProcessoAdministrativoID = processoAdministrativoID,
                UsuarioID =  usuarioID,
                SituacaoValorID = situacaoValorID,
                UsuarioCadastroID = usuarioCadastroID,
                DataCadastro = dataCadastro,
                Usuario = usuario
            };
        }

    }
}
