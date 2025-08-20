namespace Test.Logic.Builders.Processo.AutoInfracao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Processo;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using System;

    internal class ProcessoAIJulgamentoRelatorBuilder
    {
        private int _processoAIJulgamentoRelatorID;
        private int _processoAIJulgamentoID;
        private int _relatorPessoaID;
        private int? _processoAdmDocumentoID;
        private ESituacaoPenalidade? _situacaoPenalidadeValorID;
        private string _texto;
        private ETipoTextoRelatoProcessoAutoInfracao? _tipoTextoValorID;
        private int? _processoMotivoID;
        private ESituacaoProcessoAIJulgamentoRelator? _situacaoValorID;
        private string _justificativaAlterarSituacao;
        private int? _processoMotivoAlterarSituacaoID;
        private int? _usuarioAlterarSituacaoID;
        private DateTime? _dataAlterarSituacao;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private string _fundamentacao;
        private string _voto;
        private string _justificativa;
        private DateTime? _dataConclusao;
        private ProfissionalSistema _relator;
        private ProcessoAIJulgamento _julgamento;
        private ProcessoAdmDocumento _processoAdmDocumento;
        private Usuario _usuarioCadastro;
        private Usuario _usuarioSituacao;
        private ProcessoMotivo _motivoPenalidade;
        private ProcessoMotivo _motivoSituacao;

        internal static ProcessoAIJulgamentoRelatorBuilder CriarUmNovoProcessoAIJulgamentoRelator()
        {
            return new ProcessoAIJulgamentoRelatorBuilder();
        }

        internal ProcessoAIJulgamentoRelatorBuilder ComProcessoAIJulgamentoRelatorID(int processoAIJulgamentoRelatorID)
        {
            _processoAIJulgamentoRelatorID = processoAIJulgamentoRelatorID;
            return this;
        }

        internal ProcessoAIJulgamentoRelatorBuilder ComProcessoAIJulgamentoID(int processoAIJulgamentoID)
        {
            _processoAIJulgamentoID = processoAIJulgamentoID;
            return this;
        }

        internal ProcessoAIJulgamentoRelatorBuilder ComRelatorPessoaID(int relatorPessoaID)
        {
            _relatorPessoaID = relatorPessoaID;
            return this;
        }

        internal ProcessoAIJulgamentoRelatorBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal ProcessoAIJulgamentoRelatorBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal ProcessoAIJulgamentoRelatorBuilder ComRelator(ProfissionalSistema relator)
        {
            _relator = relator;
            _relatorPessoaID = relator.PessoaID;
            return this;
        }

        internal ProcessoAIJulgamentoRelatorBuilder ComJulgamento(ProcessoAIJulgamento julgamento)
        {
            _julgamento = julgamento;
            _processoAIJulgamentoID = julgamento.ProcessoAIJulgamentoID;
            return this;
        }

        internal ProcessoAIJulgamentoRelatorBuilder ComUsuarioCadastro(Usuario usuarioCadastro)
        {
            _usuarioCadastro = usuarioCadastro;
            return this;
        }

        internal ProcessoAIJulgamentoRelatorBuilder ComProcessoAdmDocumentoID(int processoAdmDocumentoID)
        {
            _processoAdmDocumentoID = processoAdmDocumentoID;
            return this;
        }

        internal ProcessoAIJulgamentoRelatorBuilder ComProcessoAdmDocumento(ProcessoAdmDocumento processoAdmDocumento)
        {
            _processoAdmDocumento = processoAdmDocumento;
            _processoAdmDocumentoID = processoAdmDocumento.ProcessoAdmDocumentoID;
            return this;
        }

        internal ProcessoAIJulgamentoRelatorBuilder ComSituacaoPenalidade(ESituacaoPenalidade situacaoPenalidadeValorID)
        {
            _situacaoPenalidadeValorID = situacaoPenalidadeValorID;
            return this;
        }

        internal ProcessoAIJulgamentoRelatorBuilder ComTexto(string texto)
        {
            _texto = texto;
            return this;
        }

        internal ProcessoAIJulgamentoRelatorBuilder ComTipoTexto(ETipoTextoRelatoProcessoAutoInfracao tipoTextoValorID)
        {
            _tipoTextoValorID = tipoTextoValorID;
            return this;
        }

        internal ProcessoAIJulgamentoRelatorBuilder ProcessoMotivoID(int processoMotivoID)
        {
            _processoMotivoID = processoMotivoID;
            return this;
        }

        internal ProcessoAIJulgamentoRelatorBuilder MotivoPenalidade(ProcessoMotivo motivoPenalidade)
        {
            _motivoPenalidade = motivoPenalidade;
            _processoMotivoID = motivoPenalidade.ProcessoMotivoID;
            return this;
        }

        internal ProcessoAIJulgamentoRelatorBuilder ProcessoMotivoAlterarSituacaoID(int processoMotivoAlterarSituacaoID)
        {
            _processoMotivoAlterarSituacaoID = processoMotivoAlterarSituacaoID;
            return this;
        }

        internal ProcessoAIJulgamentoRelatorBuilder MotivoAlterarSituacao(ProcessoMotivo motivoAlterarSituacao)
        {
            _motivoSituacao = motivoAlterarSituacao;
            _processoMotivoAlterarSituacaoID = motivoAlterarSituacao.ProcessoMotivoID;
            return this;
        }

        internal ProcessoAIJulgamentoRelatorBuilder ComSituacao(ESituacaoProcessoAIJulgamentoRelator situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ProcessoAIJulgamentoRelatorBuilder ComJustificativaAlterarSituacao(string justificativaAlterarSituacao)
        {
            _justificativaAlterarSituacao = justificativaAlterarSituacao;
            return this;
        }

        internal ProcessoAIJulgamentoRelatorBuilder ComDataAlterarSituacao(DateTime dataAlterarSituacao)
        {
            _dataAlterarSituacao = dataAlterarSituacao;
            return this;
        }

        internal ProcessoAIJulgamentoRelatorBuilder UsuarioAlterarSituacaoID(int usuarioAlterarSituacaoID)
        {
            _usuarioAlterarSituacaoID = usuarioAlterarSituacaoID;
            return this;
        }

        internal ProcessoAIJulgamentoRelatorBuilder UsuarioAlterarSituacao(Usuario usuarioAlterarSituacao)
        {
            _usuarioSituacao = usuarioAlterarSituacao;
            _usuarioAlterarSituacaoID = usuarioAlterarSituacao.UsuarioID;
            return this;
        }

        internal ProcessoAIJulgamentoRelatorBuilder ComFundamentacao(string fundamentacao)
        {
            _fundamentacao = fundamentacao;
            return this;
        }

        internal ProcessoAIJulgamentoRelatorBuilder ComVoto(string voto)
        {
            _voto = voto;
            return this;
        }

        internal ProcessoAIJulgamentoRelatorBuilder ComJustificativa(string justificativa)
        {
            _justificativa = justificativa;
            return this;
        }

        internal ProcessoAIJulgamentoRelatorBuilder ComDataConclusao(DateTime dataConclusao)
        {
            _dataConclusao = dataConclusao;
            return this;
        }

        internal ProcessoAIJulgamentoRelator Criar()
        {
            return new ProcessoAIJulgamentoRelator
            {
                ProcessoAIJulgamentoRelatorID = _processoAIJulgamentoRelatorID,
                ProcessoAIJulgamentoID = _processoAIJulgamentoID,
                RelatorPessoaID = _relatorPessoaID,
                UsuarioCadastroID = _usuarioCadastroID,
                DataCadastro = _dataCadastro,
                Relator = _relator,
                Julgamento = _julgamento,
                UsuarioCadastro = _usuarioCadastro,
                Documento = _processoAdmDocumento,
                ProcessoAdmDocumentoID = _processoAdmDocumentoID,
                SituacaoPenalidadeValorID = _situacaoPenalidadeValorID,
                Texto = _texto,
                TipoTextoValorID = _tipoTextoValorID,
                DataAlterarSituacao = _dataAlterarSituacao,
                JustificativaAlterarSituacao = _justificativaAlterarSituacao,
                MotivoPenalidade = _motivoPenalidade,
                MotivoAlterarSituacao = _motivoSituacao,
                ProcessoMotivoID = _processoMotivoID,
                ProcessoMotivoAlterarSituacaoID = _processoMotivoAlterarSituacaoID,
                SituacaoValorID = _situacaoValorID,
                UsuarioAlterarSituacao = _usuarioSituacao,
                UsuarioAlterarSituacaoID = _usuarioAlterarSituacaoID,
                DataConclusao = _dataConclusao,
                Voto = _voto,
                Fundamentacao = _fundamentacao,
                Justificativa = _justificativa
            };
        }
    }
}