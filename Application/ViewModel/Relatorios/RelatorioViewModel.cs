using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Relatorios
{
    public class RelatorioViewModel : BaseViewModel
    {
        [Display(Name = "Relatório:")]
        public int RelatorioID { get; set; }

        [Display(Name = "Formato:")]
        public int Formato { get; set; }
        public EFormatoImpressao EFormatoImpressao { get; set; }

        //public List<RelatorioGeral> Relatorios { get; set; }
        //public SessaoWeb Sessao { get; set; }

        public string Descricao { get; set; }

        public string Nome { get; set; }

       // public List<Parametro> Parametros { get; set; }
    }
}