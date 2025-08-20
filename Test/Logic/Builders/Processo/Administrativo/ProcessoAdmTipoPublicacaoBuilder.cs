using Domain.Logic.Entities.Processo.Administrativo.TipoPublicacao;

namespace Test.Logic.Builders.Processo.Administrativo
{
    using System;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;

    internal class ProcessoAdmTipoPublicacaoBuilder
    {
        private int _processoAdmTipoPublicacaoID;
        private int _processoAdministrativoID;
        private int _areaCadastroID;
        private ESituacaoProcessoAdmTipoPublicacao _situacaoValorID;
        private int _tipoPublicacaoProcessoAdmID;
        private int _usuarioCadastroID;
        private int? _usuarioAtualizacaoID;
        private DateTime _dataCadastro;
        private DateTime? _dataAtualizacao;
        private ProcessoAdministrativo _processoAdministrativo;
        private Area _areaCadastro;
        private TipoPublicacaoProcessoAdm _tipoPublicacaoProcessoAdm;

        internal static ProcessoAdmTipoPublicacaoBuilder CriarUmNovoProcessoAdmTipoPublicacao()
        {
            return new ProcessoAdmTipoPublicacaoBuilder();
        }

        internal ProcessoAdmTipoPublicacaoBuilder ComProcessoAdmTipoPublicacaoID(int processoAdmTipoPublicacaoID)
        {
            _processoAdmTipoPublicacaoID = processoAdmTipoPublicacaoID;
            return this;
        }

        internal ProcessoAdmTipoPublicacaoBuilder ComProcessoAdministrativoID(int processoAdministrativoID)
        {
            _processoAdministrativoID = processoAdministrativoID;
            return this;
        }

        internal ProcessoAdmTipoPublicacaoBuilder ComProcessoAdministrativo(ProcessoAdministrativo processoAdministrativo)
        {
            _processoAdministrativo = processoAdministrativo;
            _processoAdministrativoID = processoAdministrativo.ProcessoAdministrativoID;
            return this;
        }

        internal ProcessoAdmTipoPublicacaoBuilder ComSituacao(ESituacaoProcessoAdmTipoPublicacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ProcessoAdmTipoPublicacaoBuilder ComTipoPublicacaoProcessoAdmID(int tipoPublicacaoProcessoAdmID)
        {
            _tipoPublicacaoProcessoAdmID = tipoPublicacaoProcessoAdmID;
            return this;
        }

        internal ProcessoAdmTipoPublicacaoBuilder ComTipoPublicacaoProcessoAdm(TipoPublicacaoProcessoAdm tipoPublicacaoProcessoAdm)
        {
            _tipoPublicacaoProcessoAdm = tipoPublicacaoProcessoAdm;
            _tipoPublicacaoProcessoAdmID = tipoPublicacaoProcessoAdm.TipoPublicacaoProcessoAdmID;
            return this;
        }

        internal ProcessoAdmTipoPublicacaoBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            _usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal ProcessoAdmTipoPublicacaoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal ProcessoAdmTipoPublicacaoBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            _dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal ProcessoAdmTipoPublicacaoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal ProcessoAdmTipoPublicacaoBuilder ComAreaCadastroID(int areaCadastroID)
        {
            _areaCadastroID = areaCadastroID;
            return this;
        }

        internal ProcessoAdmTipoPublicacaoBuilder ComAreaCadastro(Area areaCadastro)
        {
            _areaCadastro = areaCadastro;
            _areaCadastroID = areaCadastro.AreaID;
            return this;
        }

        internal ProcessoAdmTipoPublicacao Criar()
        {
            return new ProcessoAdmTipoPublicacao
            {
                TipoPublicacaoProcessoAdm = _tipoPublicacaoProcessoAdm,
                DataAtualizacao = _dataAtualizacao,
                DataCadastro = _dataCadastro,
                ProcessoAdmTipoPublicacaoID = _processoAdmTipoPublicacaoID,
                ProcessoAdministrativo = _processoAdministrativo,
                ProcessoAdministrativoID = _processoAdministrativoID,
                SituacaoValorID = _situacaoValorID,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                TipoPublicacaoProcessoAdmID = _tipoPublicacaoProcessoAdmID,
                UsuarioCadastroID = _usuarioCadastroID,
                AreaCadastroID = _areaCadastroID,
                AreaCadastro = _areaCadastro
            };
        }
    }
}