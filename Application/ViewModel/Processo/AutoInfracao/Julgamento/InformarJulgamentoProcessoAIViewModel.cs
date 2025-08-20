namespace Application.ViewModel.Processo.AutoInfracao.Julgamento
{
    using Cadastro.Arquivo.Anexo;
    using Cadastro.ProfissionalSistema;
    using Commons.Util.PDF;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;

    public class InformarJulgamentoProcessoAIViewModel : BaseJulgamentoProcessoAIViewModel
    {
        public DocumentoPdf DocumentoRecurso { get; set; }
        public int? DefesaRecursoID { get; set; }

        [Display(Name = "Data do Envio para Instância"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataEnvioInstancia { get; set; }

        [Display(Name = "Relator do Processo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? RelatorProcessoID { get; set; }
        public List<ProfissionalSistemaViewModel> Relatores { get; set; } = new List<ProfissionalSistemaViewModel>();

        [Display(Name = "Data do Recebimento pelo Relator:")]
        public DateTime? DataRecebimentoRelator { get; set; }

        [Display(Name = "Data da Conclusão pelo Relator:")]
        public DateTime? DataConclusaoRelator { get; set; }

        [Display(Name = "Exercício da Sessão:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? ExercicioSessao { get; set; }

        [Display(Name = "Número da Sessão:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? NumeroSessao { get; set; }

        [Display(Name = "Tipo da Sessão:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ETipoSessao? TipoSessaoValorID { get; set; }

        [Display(Name = "Data da Decisão da Instância:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataDecisaoInstancia { get; set; }

        [Display(Name = "Situação da Penalidade:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ESituacaoPenalidadeInformarJulgamentoOuDecisao? SituacaoPenalidadeValorID { get; set; }

        [Display(Name = "Foi gerado ofício do julgamento?")]
        public bool GeradoOficioManual { get; set; }

        [Display(Name = "Número do AR:")]
        public string NumeroAR { get; set; }

        [Display(Name = "Data do Envio do AR:")]
        public DateTime? DataEnvioAR { get; set; }

        [Display(Name = "Data do Recebimento do AR:")]
        public DateTime? DataRecebimentoAR { get; set; }

        [Display(Name = "Motivo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? ProcessoMotivoID { get; set; }
        public IEnumerable<ProcessoMotivoViewModel> Motivos { get; set; } = new List<ProcessoMotivoViewModel>();

        public NovoAnexoViewModel Anexo { get; set; }

        public void ConfigurarParaInformarJulgamento(ProcessoAutoInfracaoViewModel processoAutoInfracaoViewModel, List<ProcessoAIInstanciaJulgadoraViewModel> instanciasProcesso, List<ProcessoMotivoViewModel> motivos, ProfissionalSistemaViewModel relator)
        {
            Motivos = motivos;
            MontarDropsInstancias(processoAutoInfracaoViewModel, instanciasProcesso);
            if (relator != null)
            {
                Relatores.Clear();
                Relatores.Add(relator);
            }

            ProcessoAutoInfracaoID = processoAutoInfracaoViewModel.ProcessoAutoInfracaoID;
            NumeroProtocoloFormatado = processoAutoInfracaoViewModel.ProcessoAdministrativo.NumeroProtocoloFormatado;

            var ultimoJulgamento = processoAutoInfracaoViewModel.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).LastOrDefault();
            if (ultimoJulgamento == null || processoAutoInfracaoViewModel.RecursosComSituacao(ESituacaoProcessoAIRecurso.ATIVO).All(r => r.TipoInstanciaJulgadoraValorID != ultimoJulgamento.ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraProximaInstanciaValorID)) return;

            DefesaRecursoID = processoAutoInfracaoViewModel.RecursosComSituacao(ESituacaoProcessoAIRecurso.ATIVO).Last(r => r.TipoInstanciaJulgadoraValorID == ultimoJulgamento.ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraProximaInstanciaValorID).DefesaRecursoID;
        }

        public string StyleDivProcessoMotivo => $"style=display:{(new[] { ESituacaoPenalidadeInformarJulgamentoOuDecisao.Arquivamento, ESituacaoPenalidadeInformarJulgamentoOuDecisao.Nulidade }.Contains(SituacaoPenalidadeValorID ?? 0) ? "block" : "none")};";
    }
}