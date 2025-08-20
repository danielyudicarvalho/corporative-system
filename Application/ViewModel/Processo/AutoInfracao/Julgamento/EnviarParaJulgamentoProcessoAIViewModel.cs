namespace Application.ViewModel.Processo.AutoInfracao.Julgamento
{
    using Commons.Util.PDF;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;

    public class EnviarParaJulgamentoProcessoAIViewModel : BaseJulgamentoProcessoAIViewModel
    {
        public int? DefesaRecursoID { get; set; }
        public DocumentoPdf DocumentoRecurso { get; set; }

        [Display(Name = "Modalidade:")]
        public EModalidadeCurso? ModalidadeValorID { get; set; }

        [Display(Name = "Justificativa:")]
        public string Justificativa { get; set; }

        public void ConfigurarParaEnviarParaJulgamento(ProcessoAutoInfracaoViewModel processoAutoInfracaoViewModel, List<ProcessoAIInstanciaJulgadoraViewModel> instanciasProcesso)
        {
            MontarDropsInstancias(processoAutoInfracaoViewModel, instanciasProcesso);
            ProcessoAutoInfracaoID = processoAutoInfracaoViewModel.ProcessoAutoInfracaoID;
            NumeroProtocoloFormatado = processoAutoInfracaoViewModel.ProcessoAdministrativo.NumeroProtocoloFormatado;
            ProcessoAIInstanciaJulgadoraID = ProcessoAIInstanciaJulgadoraID ?? processoAutoInfracaoViewModel.ProcessoAIInstanciaJulgadoraID;
            ModalidadeValorID = processoAutoInfracaoViewModel.ModalidadeValorID;

            var ultimoJulgamento = processoAutoInfracaoViewModel.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).LastOrDefault();
            if (ultimoJulgamento == null || processoAutoInfracaoViewModel.RecursosComSituacao(ESituacaoProcessoAIRecurso.ATIVO).All(r => r.TipoInstanciaJulgadoraValorID != ultimoJulgamento.ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraProximaInstanciaValorID)) return;

            DefesaRecursoID = processoAutoInfracaoViewModel.RecursosComSituacao(ESituacaoProcessoAIRecurso.ATIVO).Last(r => r.TipoInstanciaJulgadoraValorID == ultimoJulgamento.ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraProximaInstanciaValorID).DefesaRecursoID;
        }
    }
}