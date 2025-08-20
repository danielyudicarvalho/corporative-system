namespace Test.Logic.Builders.Atendimento.Solicitacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using System;

    internal class SolicitacaoItemBuilder
    {
        private int _solicitacaoItemID;
        private int _solicitacaoID;
        private ETipoAnexoServico _tipoAnexoValorID;
        private int? _solicitacaoItemRegistroID;
        private int? _solicitacaoPessoaJuridicaItemID;
        private int? _solicitacaoPFExclusaoResponsabilidadeID;
        private string _observacao;
        private bool _reapresentar;
        private ESituacao _situacaoValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private DateTime? _dataAtualizacao;
        private int? _usuarioAtualizacaoID;
        private SolicitacaoPessoaJuridicaItem _solicitacaoPessoaJuridicaItem;
        private SolicitacaoItemRegistro _solicitacaoItemRegistro;
        private Solicitacao _solicitacao;
        private SolicitacaoPFExclusaoResponsabilidade _solicitacaoPFExclusaoResponsabilidade;
        private SumarioAnexo _sumarioAnexo;
        private Anexo _anexo;
        private bool _anexoValido;

        internal static SolicitacaoItemBuilder CriarUmaNovaSolicitacaoItem()
        {
            return new SolicitacaoItemBuilder();
        }

        internal SolicitacaoItemBuilder ComSolicitacaoItemID(int solicitacaoItemID)
        {
            _solicitacaoItemID = solicitacaoItemID;
            return this;
        }

        internal SolicitacaoItemBuilder ComSolicitacaoID(int solicitacaoID)
        {
            _solicitacaoID = solicitacaoID;
            return this;
        }

        internal SolicitacaoItemBuilder ComSolicitacao(Solicitacao solicitacao)
        {
            _solicitacao = solicitacao;
            _solicitacaoID = solicitacao.SolicitacaoID;
            return this;
        }

        internal SolicitacaoItemBuilder ComTipoAnexo(ETipoAnexoServico tipoAnexoValorID)
        {
            _tipoAnexoValorID = tipoAnexoValorID;
            return this;
        }

        internal SolicitacaoItemBuilder ComSolicitacaoItemRegistroID(int solicitacaoItemRegistroID)
        {
            _solicitacaoItemRegistroID = solicitacaoItemRegistroID;
            return this;
        }

        internal SolicitacaoItemBuilder ComSolicitacaoItemRegistro(SolicitacaoItemRegistro solicitacaoItemRegistro)
        {
            _solicitacaoItemRegistro = solicitacaoItemRegistro;
            _solicitacaoItemRegistroID = solicitacaoItemRegistro.SolicitacaoItemRegistroID;
            return this;
        }

        internal SolicitacaoItemBuilder ComSolicitacaoPessoaJuridicaItemID(int solicitacaoPessoaJuridicaItemID)
        {
            _solicitacaoPessoaJuridicaItemID = solicitacaoPessoaJuridicaItemID;
            return this;
        }

        internal SolicitacaoItemBuilder ComSolicitacaoPessoaJuridicaItem(SolicitacaoPessoaJuridicaItem solicitacaoPessoaJuridicaItem)
        {
            _solicitacaoPessoaJuridicaItem = solicitacaoPessoaJuridicaItem;
            _solicitacaoPessoaJuridicaItemID = solicitacaoPessoaJuridicaItem.SolicitacaoPessoaJuridicaItemID;
            return this;
        }

        internal SolicitacaoItemBuilder ComSolicitacaoPFExclusaoResponsabilidadeID(int solicitacaoPFExclusaoResponsabilidadeID)
        {
            _solicitacaoPFExclusaoResponsabilidadeID = solicitacaoPFExclusaoResponsabilidadeID;
            return this;
        }

        internal SolicitacaoItemBuilder ComSolicitacaoPFExclusaoResponsabilidade(SolicitacaoPFExclusaoResponsabilidade solicitacaoPFExclusaoResponsabilidade)
        {
            _solicitacaoPFExclusaoResponsabilidade = solicitacaoPFExclusaoResponsabilidade;
            _solicitacaoPFExclusaoResponsabilidadeID = solicitacaoPFExclusaoResponsabilidade.SolicitacaoPFExclusaoResponsabilidadeID;
            return this;
        }

        internal SolicitacaoItemBuilder ComObservacao(string observacao)
        {
            _observacao = observacao;
            return this;
        }

        internal SolicitacaoItemBuilder SendoDeReapresentacao()
        {
            _reapresentar = true;
            return this;
        }

        internal SolicitacaoItemBuilder ComSituacao(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal SolicitacaoItemBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal SolicitacaoItemBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal SolicitacaoItemBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            _usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal SolicitacaoItemBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            _dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal SolicitacaoItemBuilder ComSumarioAnexo(SumarioAnexo sumarioAnexo)
        {
            _sumarioAnexo = sumarioAnexo;
            return this;
        }

        internal SolicitacaoItemBuilder ComAnexo(Anexo anexo)
        {
            _anexo = anexo;
            return this;
        }

        internal SolicitacaoItemBuilder ComAnexoValido()
        {
            _anexoValido = true;
            return this;
        }

        internal SolicitacaoItem Criar()
        {
            return new SolicitacaoItem
            {
                SituacaoValorID = _situacaoValorID,
                SolicitacaoItemRegistroID = _solicitacaoItemRegistroID,
                SolicitacaoID = _solicitacaoID,
                SolicitacaoPessoaJuridicaItemID = _solicitacaoPessoaJuridicaItemID,
                SolicitacaoPFExclusaoResponsabilidadeID = _solicitacaoPFExclusaoResponsabilidadeID,
                UsuarioCadastroID = _usuarioCadastroID,
                DataAtualizacao = _dataAtualizacao,
                DataCadastro = _dataCadastro,
                Observacao = _observacao,
                Reapresentar = _reapresentar,
                Solicitacao = _solicitacao,
                SolicitacaoItemID = _solicitacaoItemID,
                SolicitacaoItemRegistro = _solicitacaoItemRegistro,
                SolicitacaoPFExclusaoResponsabilidade = _solicitacaoPFExclusaoResponsabilidade,
                SolicitacaoPessoaJuridicaItem = _solicitacaoPessoaJuridicaItem,
                TipoAnexoValorID = _tipoAnexoValorID,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                SumarioAnexo = _sumarioAnexo,
                Anexo = _anexo,
                AnexoValido = _anexoValido
            };
        }
    }
}