namespace Test.Logic.Builders.Processo.Administrativo
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Processo.Administrativo;
    using System;

    internal class ProcessoAdmControleAssinaturaBuilder
    {
        private int _processoAdmControleAssinaturaID;
        private int _processoAdmDocumentoID;
        private int _usuarioDeveAssinarID;
        private ESituacao _situacaoValorID;
        //private bool assinou;
        private DateTime? _dataAssinatura;
        private ETipoAssinaturaDocumento _tipoAssinaturaValorID;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;
        private int? _usuarioAtualizacaoID;
        private DateTime? _dataAtualizacao;
        private int _areaCadastroID;
        private string _informacaoAssinatura;
        private Area _areaCadastro;

        internal static ProcessoAdmControleAssinaturaBuilder CriarUmNovoProcessoAdmControleAssinatura()
        {
            return new ProcessoAdmControleAssinaturaBuilder();
        }

        internal ProcessoAdmControleAssinaturaBuilder ComProcessoAdmControleAssinaturaID(int processoAdmControleAssinaturaID)
        {
            _processoAdmControleAssinaturaID = processoAdmControleAssinaturaID;
            return this;
        }

        internal ProcessoAdmControleAssinaturaBuilder ComProcessoAdmDocumentoID(int processoAdmDocumentoID)
        {
            _processoAdmDocumentoID = processoAdmDocumentoID;
            return this;
        }

        internal ProcessoAdmControleAssinaturaBuilder ComUsuarioDeveAssinarID(int usuarioDeveAssinarID)
        {
            _usuarioDeveAssinarID = usuarioDeveAssinarID;
            return this;
        }

        internal ProcessoAdmControleAssinaturaBuilder ComSituacaoValorID(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ProcessoAdmControleAssinaturaBuilder ComInformacaoAssinatura(string informacaoAssinatura)
        {
            _informacaoAssinatura = informacaoAssinatura;
            return this;
        }

        internal ProcessoAdmControleAssinaturaBuilder ComDataAssinatura(DateTime dataAssinatura)
        {
            _dataAssinatura = dataAssinatura;
            return this;
        }

        internal ProcessoAdmControleAssinaturaBuilder ComTipoAssinaturaValorID(ETipoAssinaturaDocumento tipoAssinaturaValorID)
        {
            _tipoAssinaturaValorID = tipoAssinaturaValorID;
            return this;
        }

        internal ProcessoAdmControleAssinaturaBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal ProcessoAdmControleAssinaturaBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal ProcessoAdmControleAssinaturaBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            _usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal ProcessoAdmControleAssinaturaBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            _dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal ProcessoAdmControleAssinaturaBuilder ComAreaCadastro(Area areaCadastro)
        {
            _areaCadastro = areaCadastro;
            _areaCadastroID = areaCadastro.AreaID;
            return this;
        }

        internal ProcessoAdmControleAssinatura Criar()
        {
            return new ProcessoAdmControleAssinatura
            {
                ProcessoAdmControleAssinaturaID = _processoAdmControleAssinaturaID,
                ProcessoAdmDocumentoID = _processoAdmDocumentoID,
                UsuarioDeveAssinarID = _usuarioDeveAssinarID,
                SituacaoValorID = _situacaoValorID,
                DataAssinatura = _dataAssinatura,
                TipoAssinaturaValorID = _tipoAssinaturaValorID,
                DataCadastro = _dataCadastro,
                UsuarioCadastroID = _usuarioCadastroID,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                DataAtualizacao = _dataAtualizacao,
                AreaCadastroID = _areaCadastroID,
                AreaCadastro = _areaCadastro,
                InformacaoAssinatura = _informacaoAssinatura

            };
        }
    }
}