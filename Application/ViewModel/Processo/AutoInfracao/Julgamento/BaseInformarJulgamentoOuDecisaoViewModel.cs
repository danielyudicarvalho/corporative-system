namespace Application.ViewModel.Processo.AutoInfracao.Julgamento
{
    using Base;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using static System.DateTime;

    public class BaseInformarJulgamentoOuDecisaoViewModel : BaseViewModel
    {
        public BaseInformarJulgamentoOuDecisaoViewModel()
        {
            Exercicios = new List<SelectListItem>();
            ConfigurarExercicios();
        }

        public List<SelectListItem> Exercicios { get; set; }

        private void ConfigurarExercicios()
        {
            for (var i = Today.Year; i > 2006; i--)
                Exercicios.Add(new SelectListItem { Text = i.ToString(), Value = i.ToString() });
        }
    }
}