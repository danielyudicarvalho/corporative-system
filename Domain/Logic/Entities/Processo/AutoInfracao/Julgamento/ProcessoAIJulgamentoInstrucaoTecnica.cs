namespace Domain.Logic.Entities.Processo.AutoInfracao.Julgamento
{
    using Administrativo.Documento;
    using Architecture;
    using Autenticacao;
    using Cadastro.PF.Profissional;
    using ConstantTypes;
    using ConstantTypes.Processo.Administrativo;
    using ConstantTypes.Processo.AutoInfracao;
    using System;
    using System.Linq;
    using static System.DateTime;

    public class ProcessoAIJulgamentoInstrucaoTecnica : BaseEntity
    {
        public const ETipoAssinaturaDocumento TipoAssinatura = ETipoAssinaturaDocumento.LOGIN__SENHA;

        public ProcessoAIJulgamentoInstrucaoTecnica() { }

        public ProcessoAIJulgamentoInstrucaoTecnica(int analistaTecnicoPessoaID, int processoAIJulgamentoID, int usuarioID)
        {
            ProcessoAIJulgamentoID = processoAIJulgamentoID;
            AnalistaTecnicoPessoaID = analistaTecnicoPessoaID;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
            SituacaoValorID = ESituacaoProcessoAIJulgamentoInstrucaoTecnica.PENDENTE;
        }

        public int ProcessoAIJulgamentoInstrucaoTecnicaID { get; set; }
        public int ProcessoAIJulgamentoID { get; set; }
        public int AnalistaTecnicoPessoaID { get; set; }
        public string Fundamentacao { get; set; }
        public string SugestaoVoto { get; set; }
        public int? ProcessoAdmDocumentoID { get; set; }
        public ESituacaoProcessoAIJulgamentoInstrucaoTecnica SituacaoValorID { get; set; }
        public ESituacaoPenalidadeComSituacaoRelato? SituacaoPenalidadeValorID { get; set; }
        public int? MotivoPenalidadeID { get; set; }
        public string JustificativaPenalidade { get; set; }
        public DateTime? DataConclusao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual ProcessoAIJulgamento Julgamento { get; set; }
        public virtual ProfissionalSistema AnalistaTecnico { get; set; }
        public virtual ProcessoAdmDocumento Documento { get; set; }
        public virtual ProcessoMotivo MotivoPenalidade { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        internal bool SituacaoDaPenalidadeEhDiligenciaOuDeclararSeImpedido => new[] { ESituacaoPenalidadeComSituacaoRelato.DILIGÊNCIA, ESituacaoPenalidadeComSituacaoRelato.DECLARAR___SE_IMPEDIDO }.Contains(SituacaoPenalidadeValorID ?? 0);

        internal void VerificaSeInstrucaoTecnicaFoiAssinada()
        {
            if (Documento == null)
            {
                AdicionarQuebraDeRegra("A instrução técnica não foi informada!");
                return;
            }

            Documento.VerificaSeEstaComSituacao(ESituacaoProcessoAdmDocumento.ATIVO);
            Documento.VerificaSeDocumentoFoiAssinado();

            if (Documento.EhValido) return;
            AdicionarQuebrasDeRegra(Documento.ObterMensagens());
        }

        public override bool EstadoValido()
        {
            if (AnalistaTecnicoPessoaID <= 0)
                AdicionarQuebraDeRegra("Informe o analista técnico!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");

            return EhValido;
        }

        internal void Instruir(bool enviandoParaRelato, ProcessoAIJulgamentoInstrucaoTecnica instrucaoTecnicaTela, int usuarioID)
        {
            SituacaoPenalidadeValorID = instrucaoTecnicaTela.SituacaoPenalidadeValorID;

            if (SituacaoDaPenalidadeEhDiligenciaOuDeclararSeImpedido)
            {
                Fundamentacao = null;
                SugestaoVoto = null;
                JustificativaPenalidade = instrucaoTecnicaTela.JustificativaPenalidade;
            }
            else
            {
                Fundamentacao = instrucaoTecnicaTela.Fundamentacao;
                SugestaoVoto = instrucaoTecnicaTela.SugestaoVoto;
                JustificativaPenalidade = null;
            }

            if (new[] { ESituacaoPenalidadeComSituacaoRelato.ARQUIVAMENTO, ESituacaoPenalidadeComSituacaoRelato.NULIDADE }.Contains(SituacaoPenalidadeValorID ?? 0))
            {
                MotivoPenalidade = instrucaoTecnicaTela.MotivoPenalidade;
                MotivoPenalidadeID = instrucaoTecnicaTela.MotivoPenalidadeID;
            }
            else
                MotivoPenalidadeID = null;

            if (!enviandoParaRelato) return;

            if (SituacaoDaPenalidadeEhDiligenciaOuDeclararSeImpedido)
                SituacaoValorID = ESituacaoProcessoAIJulgamentoInstrucaoTecnica.FINALIZADA;

            DataConclusao = Now;
            EstadoValidoInstruir();
        }

        internal ESituacaoProcessoAutoInfracao ObterSituacaoProcessoAIDeAcordoComInstrucao()
        {
            return SituacaoPenalidadeValorID == ESituacaoPenalidadeComSituacaoRelato.DILIGÊNCIA ? ESituacaoProcessoAutoInfracao.AGUARDANDO_RESPOSTA_DILIGÊNCIA :
                SituacaoPenalidadeValorID == ESituacaoPenalidadeComSituacaoRelato.DECLARAR___SE_IMPEDIDO ? ESituacaoProcessoAutoInfracao.IMPEDIMENTO_OU_SUSPEIÇÃO :
                ESituacaoProcessoAutoInfracao.AGUARDANDO_ASSINATURA_DA_INSTRUÇÃO;
        }

        private void EstadoValidoInstruir()
        {
            if (!DataConclusao.HasValue || DataConclusao == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de conclusão!");

            if (!SituacaoDaPenalidadeEhDiligenciaOuDeclararSeImpedido)
            {
                if (string.IsNullOrWhiteSpace(Fundamentacao))
                    AdicionarQuebraDeRegra("Obrigatório informar a fundamentação!");

                if (string.IsNullOrWhiteSpace(SugestaoVoto))
                    AdicionarQuebraDeRegra("Obrigatório informar a sugestão de voto!");
            }
            else if (SituacaoValorID != ESituacaoProcessoAIJulgamentoInstrucaoTecnica.FINALIZADA)
                AdicionarQuebraDeRegra("A situação da instrução técnica deve ser alterada para finalizada!");

            switch (SituacaoPenalidadeValorID)
            {
                case ESituacaoPenalidadeComSituacaoRelato.GRAU_MÁXIMO:
                case ESituacaoPenalidadeComSituacaoRelato.MANTER_EM_GRAU_MÍNIMO:
                    break;
                case ESituacaoPenalidadeComSituacaoRelato.NULIDADE:
                case ESituacaoPenalidadeComSituacaoRelato.ARQUIVAMENTO:
                    if (!MotivoPenalidadeID.HasValue || MotivoPenalidade == null)
                        AdicionarQuebraDeRegra("Obrigatório informar o motivo!");
                    else
                    {
                        MotivoPenalidade.VerificaSeEstaAtivoESituacaoRelatoJulgamentoEhValida(SituacaoPenalidadeValorID ?? 0);
                        if (!MotivoPenalidade.EhValido) AdicionarQuebrasDeRegra(MotivoPenalidade.ObterMensagens());
                    }
                    break;
                case ESituacaoPenalidadeComSituacaoRelato.DECLARAR___SE_IMPEDIDO:
                case ESituacaoPenalidadeComSituacaoRelato.DILIGÊNCIA:
                    if (string.IsNullOrWhiteSpace(JustificativaPenalidade))
                        AdicionarQuebraDeRegra("Obrigatório informar a justificativa!");
                    break;
                default:
                    AdicionarQuebraDeRegra("Obrigatório informar a situação da instrução!");
                    break;
            }
        }
    }
}