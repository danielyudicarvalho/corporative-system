namespace Test.Logic.Builders.Diaria.Solicitacao
{
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using System;

    internal class DiariaSolicitacaoAnexoBuilder
    {
        private int _diariaSolicitacaoAnexoID;
        private int _diariaSolicitacaoID;
        private int _sumarioAnexoID;
        private int _ordem;
        private ETipoAnexoSolicitacaoDiaria _tipoAnexoValorID;
        private ETipoAssinaturaDocumento? _tipoAssinaturaValorID;
        private int? _usuarioDeveAssinarID;
        private bool _cancelado;
        private ESituacaoDiariaSolicitacaoSumarioAnexo _situacaoValorID;
        private int processoAdmDocumentoID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private DiariaSolicitacao _solicitacao;
        private SumarioAnexo _sumarioAnexo;
        private Anexo _anexo;
        private Usuario _usuarioDeveAssinar;
        
        private ProcessoAdmDocumento documento;

        internal static DiariaSolicitacaoAnexoBuilder CriarUmaNovaDiariaSolicitacaoAnexo()
        {
            return new DiariaSolicitacaoAnexoBuilder();
        }

        internal DiariaSolicitacaoAnexoBuilder ComDiariaSolicitacaoSumarioAnexoID(int diariaSolicitacaoSumarioAnexoID)
        {
            _diariaSolicitacaoAnexoID = diariaSolicitacaoSumarioAnexoID;
            return this;
        }

        internal DiariaSolicitacaoAnexoBuilder ComDiariaSolicitacaoID(int diariaSolicitacaoID)
        {
            _diariaSolicitacaoID = diariaSolicitacaoID;
            return this;
        }

        internal DiariaSolicitacaoAnexoBuilder ComSolicitacao(DiariaSolicitacao solicitacao)
        {
            _solicitacao = solicitacao;
            _diariaSolicitacaoID = solicitacao.DiariaSolicitacaoID;
            return this;
        }

        internal DiariaSolicitacaoAnexoBuilder ComSumarioAnexoID(int sumarioAnexoID)
        {
            _sumarioAnexoID = sumarioAnexoID;
            return this;
        }

        internal DiariaSolicitacaoAnexoBuilder ComSumarioAnexo(SumarioAnexo sumarioAnexo)
        {
            _sumarioAnexo = sumarioAnexo;
            _sumarioAnexoID = sumarioAnexo.SumarioAnexoID;
            return this;
        }

        internal DiariaSolicitacaoAnexoBuilder ComAnexo(Anexo anexo)
        {
            _anexo = anexo;
            return this;
        }

        internal DiariaSolicitacaoAnexoBuilder ComOrdem(int ordem)
        {
            _ordem = ordem;
            return this;
        }

        internal DiariaSolicitacaoAnexoBuilder ComoTipoAnexoSolicitacaoDiaria(ETipoAnexoSolicitacaoDiaria tipoAnexoValorID)
        {
            _tipoAnexoValorID = tipoAnexoValorID;
            return this;
        }

        internal DiariaSolicitacaoAnexoBuilder ComTipoAssinaturaDocumento(ETipoAssinaturaDocumento tipoAssinaturaValorID)
        {
            _tipoAssinaturaValorID = tipoAssinaturaValorID;
            return this;
        }

        internal DiariaSolicitacaoAnexoBuilder SendoCancelado()
        {
            _cancelado = true;
            return this;
        }

        internal DiariaSolicitacaoAnexoBuilder ComUsuarioDeveAssinarID(int usuarioDeveAssinarID)
        {
            _usuarioDeveAssinarID = usuarioDeveAssinarID;
            return this;
        }

        internal DiariaSolicitacaoAnexoBuilder ComUsuarioDeveAssinar(Usuario usuarioDeveAssinar)
        {
            _usuarioDeveAssinar = usuarioDeveAssinar;
            _usuarioDeveAssinarID = usuarioDeveAssinar.UsuarioID;
            return this;
        }

        internal DiariaSolicitacaoAnexoBuilder ComSituacao(ESituacaoDiariaSolicitacaoSumarioAnexo situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DiariaSolicitacaoAnexoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DiariaSolicitacaoAnexoBuilder ComProcessoAdmDocumentoID(int processoAdmDocumentoID)
        {
            this.processoAdmDocumentoID = processoAdmDocumentoID;
            return this;
        }

        internal DiariaSolicitacaoAnexoBuilder ComProcessoAdmDocumento(ProcessoAdmDocumento processoAdmDocumento)
        {
            documento = processoAdmDocumento;
            processoAdmDocumentoID = processoAdmDocumento.ProcessoAdmDocumentoID;
            return this;
        }

        internal DiariaSolicitacaoAnexoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal DiariaSolicitacaoAnexo Criar()
        {
            return new DiariaSolicitacaoAnexo
            {
                Anexo = _anexo,
                Cancelado = _cancelado,
                DataCadastro = _dataCadastro,
                DiariaSolicitacaoID = _diariaSolicitacaoID,
                DiariaSolicitacaoAnexoID = _diariaSolicitacaoAnexoID,
                Ordem = _ordem,
                SituacaoValorID = _situacaoValorID,
                Solicitacao = _solicitacao,
                SumarioAnexo = _sumarioAnexo,
                SumarioAnexoID = _sumarioAnexoID,
                TipoAnexoValorID = _tipoAnexoValorID,
                TipoAssinaturaValorID = _tipoAssinaturaValorID,
                UsuarioCadastroID = _usuarioCadastroID,
                UsuarioDeveAssinar = _usuarioDeveAssinar,
                UsuarioDeveAssinarID = _usuarioDeveAssinarID,
                ProcessoAdmDocumento =  documento,
                ProcessoAdmDocumentoID = processoAdmDocumentoID
                
            };
        }
    }
}