using System;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Processo.Administrativo.Relacionado;

namespace Test.Logic.Builders.Processo.Administrativo
{
    internal class ProcessoAdmRelacionadoBuilder
    {
        private int processoAdmRelacionadoID;
        private int processoAdministrativoID;
        private int processoAdministrativoRelacionadoID;
        private int areaCadastroID;
        private ESituacao situacaoValorID;
        private int usuarioCadastroID;
        private DateTime dataCadastro;
        private int? usuarioAtualizacaoID;
        private DateTime? dataAtualizacao;

        internal static ProcessoAdmRelacionadoBuilder CriarUmNovoProcessoRelacionado()
        {
            return new ProcessoAdmRelacionadoBuilder();
        }

        internal ProcessoAdmRelacionadoBuilder ComProcessoAdministrativoRelacionadoID(int processoAdministrativoRelacionadoID)
        {
            this.processoAdministrativoRelacionadoID = processoAdministrativoRelacionadoID;
            return this;
        }

        internal ProcessoAdmRelacionadoBuilder ComProcessoAdmRelacionadoID(int processoAdmRelacionadoID)
        {
            this.processoAdmRelacionadoID = processoAdmRelacionadoID;
            return this;
        }

        internal ProcessoAdmRelacionadoBuilder ComProcessoAdministrativoID(int processoAdministrativoID)
        {
            this.processoAdministrativoID = processoAdministrativoID;
            return this;
        }

        internal ProcessoAdmRelacionadoBuilder ComSituacaoValorID(ESituacao situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        internal ProcessoAdmRelacionadoBuilder ComAreaCadastroID(int  areaCadastroID)
        {
            this.areaCadastroID = areaCadastroID;
            return this;
        }

        internal ProcessoAdmRelacionadoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal ProcessoAdmRelacionadoBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            this.usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal ProcessoAdmRelacionadoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }


        internal ProcessoAdmRelacionadoBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            this.dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal ProcessoAdmRelacionado Criar()
        {
            return new ProcessoAdmRelacionado
            {
                ProcessoAdministrativoRelacionadoID = processoAdministrativoRelacionadoID,
                ProcessoAdmRelacionadoID = processoAdmRelacionadoID,
                ProcessoAdministrativoID = processoAdministrativoID,
                AreaCadastroID = areaCadastroID,
                SituacaoValorID = situacaoValorID,
                UsuarioCadastroID = usuarioCadastroID,
                UsuarioAtualizacaoID = usuarioAtualizacaoID,
                DataCadastro = dataCadastro,
                DataAtualizacao = dataAtualizacao
            };
        }
    }
}
