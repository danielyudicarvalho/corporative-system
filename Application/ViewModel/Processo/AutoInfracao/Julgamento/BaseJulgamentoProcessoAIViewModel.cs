namespace Application.ViewModel.Processo.AutoInfracao.Julgamento
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web.Mvc;

    public abstract class BaseJulgamentoProcessoAIViewModel : BaseInformarJulgamentoOuDecisaoViewModel
    {
        public int ProcessoAutoInfracaoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }

        [Display(Name = "Instância Julgadora:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? ProcessoAIInstanciaJulgadoraID { get; set; }
        public List<ProcessoAIInstanciaJulgadoraViewModel> Instancias { get; set; } = new List<ProcessoAIInstanciaJulgadoraViewModel>();

        [Display(Name = "Nível Instância:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? NivelInstanciaValorID { get; set; }
        public List<SelectListItem> NivelInstanciasValor { get; set; } = new List<SelectListItem>();

        protected void MontarDropsInstancias(ProcessoAutoInfracaoViewModel processoAutoInfracaoViewModel, List<ProcessoAIInstanciaJulgadoraViewModel> instanciasProcesso)
        {
            var ultimoJulgamento = processoAutoInfracaoViewModel.JulgamentosComSituacao(ESituacaoProcessoAIJulgamento.ATIVO).LastOrDefault();
            switch (ultimoJulgamento?.ProcessoAIInstanciaJulgadora?.TipoInstanciaJulgadoraValorID)
            {
                case ETipoInstanciaJulgadora.Plenário_do_CREA___MS:
                    MontarDropsParaUltimaInstancia(ultimoJulgamento, instanciasProcesso);
                    break;
                case ETipoInstanciaJulgadora.Câmara:
                    MontarDropsSegundaInstancia(instanciasProcesso);
                    break;
                default:
                    MontarDropsParaPrimeiraInstancia(instanciasProcesso);
                    break;
            }
        }

        private void MontarDropsParaUltimaInstancia(ProcessoAIJulgamentoViewModel ultimoJulgamento, IEnumerable<ProcessoAIInstanciaJulgadoraViewModel> instanciasProcesso)
        {
            NivelInstanciasValor.Clear();
            switch (ultimoJulgamento.NivelInstanciaValorID)
            {
                case ENivelInstanciaProcesso.Primeira_Instância:
                    NivelInstanciasValor.Add(new SelectListItem { Text = ENivelInstanciaProcesso.Segunda_Instância.Descricao(), Value = ((int)ENivelInstanciaProcesso.Segunda_Instância).ToString() });
                    break;
                case ENivelInstanciaProcesso.Segunda_Instância:
                    NivelInstanciasValor.Add(new SelectListItem { Text = ENivelInstanciaProcesso.Terceira_Instância.Descricao(), Value = ((int)ENivelInstanciaProcesso.Terceira_Instância).ToString() });
                    break;
            }

            Instancias = instanciasProcesso.Where(t => t.TipoInstanciaJulgadoraValorID == ETipoInstanciaJulgadora.Plenário_do_CONFEA).OrderBy(x => x.Descricao).ToList();
        }
        private void MontarDropsSegundaInstancia(IEnumerable<ProcessoAIInstanciaJulgadoraViewModel> instanciasProcesso)
        {
            NivelInstanciasValor.Clear();
            NivelInstanciasValor.Add(new SelectListItem { Text = ENivelInstanciaProcesso.Segunda_Instância.Descricao(), Value = ((int)ENivelInstanciaProcesso.Segunda_Instância).ToString() });
            Instancias = instanciasProcesso.Where(t => t.TipoInstanciaJulgadoraValorID == ETipoInstanciaJulgadora.Plenário_do_CREA___MS).OrderBy(x => x.Descricao).ToList();
        }
        private void MontarDropsParaPrimeiraInstancia(IEnumerable<ProcessoAIInstanciaJulgadoraViewModel> instanciasProcesso)
        {
            NivelInstanciasValor.Clear();
            NivelInstanciasValor.Add(new SelectListItem { Text = ENivelInstanciaProcesso.Primeira_Instância.Descricao(), Value = ((int)ENivelInstanciaProcesso.Primeira_Instância).ToString() });
            Instancias = instanciasProcesso.Where(t => t.TipoInstanciaJulgadoraValorID != ETipoInstanciaJulgadora.Plenário_do_CONFEA).OrderBy(x => x.Descricao).ToList();
        }
    }
}