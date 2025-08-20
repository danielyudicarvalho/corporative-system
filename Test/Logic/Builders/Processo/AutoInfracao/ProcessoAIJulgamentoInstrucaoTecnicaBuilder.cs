namespace Test.Logic.Builders.Processo.AutoInfracao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Processo;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using System;

    internal class ProcessoAIJulgamentoInstrucaoTecnicaBuilder
    {
        private int _processoAIJulgamentoInstrucaoTecnicaID;
        private int _processoAIJulgamentoID;
        private int _analistaTecnicoPessoaID;
        private string _fundamentacao;
        private string _sugestaoVoto;
        private int? _processoAdmDocumentoID;
        private ESituacaoProcessoAIJulgamentoInstrucaoTecnica _situacaoValorID;
        private ESituacaoPenalidadeComSituacaoRelato? _situacaoPenalidadeValorID;
        private int? _motivoPenalidadeID;
        private string _justificativaPenalidade;
        private DateTime? _dataConclusao;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private ProcessoAIJulgamento _julgamento;
        private ProfissionalSistema _analistaTecnico;
        private ProcessoAdmDocumento _documento;
        private ProcessoMotivo _motivoPenalidade;

        internal static ProcessoAIJulgamentoInstrucaoTecnicaBuilder CriarUmaNovaInstrucaoTecnica()
        {
            return new ProcessoAIJulgamentoInstrucaoTecnicaBuilder();
        }

        internal ProcessoAIJulgamentoInstrucaoTecnicaBuilder ComProcessoAIJulgamentoInstrucaoTecnicaID(int processoAIJulgamentoInstrucaoTecnicaID)
        {
            _processoAIJulgamentoInstrucaoTecnicaID = processoAIJulgamentoInstrucaoTecnicaID;
            return this;
        }

        internal ProcessoAIJulgamentoInstrucaoTecnicaBuilder ComProcessoAIJulgamentoID(int processoAIJulgamentoID)
        {
            _processoAIJulgamentoID = processoAIJulgamentoID;
            return this;
        }

        internal ProcessoAIJulgamentoInstrucaoTecnicaBuilder ComJulgamento(ProcessoAIJulgamento julgamento)
        {
            _julgamento = julgamento;
            _processoAIJulgamentoID = julgamento.ProcessoAIJulgamentoID;
            return this;
        }

        internal ProcessoAIJulgamentoInstrucaoTecnicaBuilder ComAnalistaTecnicoPessoaID(int analistaTecnicoPessoaID)
        {
            _analistaTecnicoPessoaID = analistaTecnicoPessoaID;
            return this;
        }

        internal ProcessoAIJulgamentoInstrucaoTecnicaBuilder ComAnalistaTecnico(ProfissionalSistema analistaTecnico)
        {
            _analistaTecnico = analistaTecnico;
            _analistaTecnicoPessoaID = analistaTecnico.PessoaID;
            return this;
        }

        internal ProcessoAIJulgamentoInstrucaoTecnicaBuilder ComFundamentacao(string fundamentacao)
        {
            _fundamentacao = fundamentacao;
            return this;
        }

        internal ProcessoAIJulgamentoInstrucaoTecnicaBuilder ComSugestaoVoto(string sugestaoVoto)
        {
            _sugestaoVoto = sugestaoVoto;
            return this;
        }

        internal ProcessoAIJulgamentoInstrucaoTecnicaBuilder ComProcessoAdmDocumentoID(int processoAdmDocumentoID)
        {
            _processoAdmDocumentoID = processoAdmDocumentoID;
            return this;
        }

        internal ProcessoAIJulgamentoInstrucaoTecnicaBuilder ComDocumento(ProcessoAdmDocumento documento)
        {
            _documento = documento;
            return this;
        }

        internal ProcessoAIJulgamentoInstrucaoTecnicaBuilder ComSituacao(ESituacaoProcessoAIJulgamentoInstrucaoTecnica situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ProcessoAIJulgamentoInstrucaoTecnicaBuilder ComSituacaoPenalidade(ESituacaoPenalidadeComSituacaoRelato situacaoPenalidadeValorID)
        {
            _situacaoPenalidadeValorID = situacaoPenalidadeValorID;
            return this;
        }

        internal ProcessoAIJulgamentoInstrucaoTecnicaBuilder ComMotivoPenalidadeID(int motivoPenalidadeID)
        {
            _motivoPenalidadeID = motivoPenalidadeID;
            return this;
        }

        internal ProcessoAIJulgamentoInstrucaoTecnicaBuilder ComMotivoPenalidade(ProcessoMotivo motivoPenalidade)
        {
            _motivoPenalidade = motivoPenalidade;
            return this;
        }

        internal ProcessoAIJulgamentoInstrucaoTecnicaBuilder ComJustificativaPenalidade(string justificativaPenalidade)
        {
            _justificativaPenalidade = justificativaPenalidade;
            return this;
        }

        internal ProcessoAIJulgamentoInstrucaoTecnicaBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal ProcessoAIJulgamentoInstrucaoTecnicaBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal ProcessoAIJulgamentoInstrucaoTecnicaBuilder ComDataConclusao(DateTime dataConclusao)
        {
            _dataConclusao = dataConclusao;
            return this;
        }

        internal ProcessoAIJulgamentoInstrucaoTecnica Criar()
        {
            return new ProcessoAIJulgamentoInstrucaoTecnica
            {
                SituacaoPenalidadeValorID = _situacaoPenalidadeValorID,
                AnalistaTecnico = _analistaTecnico,
                AnalistaTecnicoPessoaID = _analistaTecnicoPessoaID,
                DataCadastro = _dataCadastro,
                Documento = _documento,
                Fundamentacao = _fundamentacao,
                Julgamento = _julgamento,
                JustificativaPenalidade = _justificativaPenalidade,
                MotivoPenalidade = _motivoPenalidade,
                MotivoPenalidadeID = _motivoPenalidadeID,
                ProcessoAIJulgamentoID = _processoAIJulgamentoID,
                ProcessoAIJulgamentoInstrucaoTecnicaID = _processoAIJulgamentoInstrucaoTecnicaID,
                ProcessoAdmDocumentoID = _processoAdmDocumentoID,
                SugestaoVoto = _sugestaoVoto,
                UsuarioCadastroID = _usuarioCadastroID,
                DataConclusao = _dataConclusao,
                SituacaoValorID = _situacaoValorID
            };
        }
    }
}