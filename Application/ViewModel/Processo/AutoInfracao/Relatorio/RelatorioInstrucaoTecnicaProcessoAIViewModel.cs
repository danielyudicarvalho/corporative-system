namespace Application.ViewModel.Processo.AutoInfracao.Relatorio
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo;
    public class RelatorioInstrucaoTecnicaProcessoAIViewModel : BaseViewModel
    {
        [Display(Name = "Data Inicial:")]
        [Required(ErrorMessage = "Informe a Data Inicial!")]
        public DateTime? DataInicial { get; set; }

        [Display(Name = "Data Final:")]
        [Required(ErrorMessage = "Informe a Data Final!")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "Analista técnico:")]
        public int? AnalistaTecnicoPessoaID { get; set; }
        public List<SelectListItem> Analistas { get; set; }

        [Display(Name = "Nível Instância:")]
        public ENivelInstanciaProcesso? NivelInstancia { get; set; }

        [Display(Name = "Instância Julgadora:")]
        public int? ProcessoInstanciaID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoProcessoAutoInfracao? SituacaoProcesso { get; set; }

        public bool EstadoValido()
        {
            if(DataInicial > DataFinal)
                AdicionarQuebraDeRegra("A Data Inicial não pode ser maior que a Data Final!");

            return EhValido;
        }
    }
}
