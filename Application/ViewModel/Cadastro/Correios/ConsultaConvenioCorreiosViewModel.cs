using System.ComponentModel.DataAnnotations;
using System.Linq;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Cadastro.Correios;

namespace Application.ViewModel.Cadastro.Correios
{
    public class ConsultaConvenioCorreiosViewModel : BaseViewModel
    {
        public int ConvenioCorreiosID { get; set; }

        [Display(Name = "Nº Contrato:")]
        public string NumeroContrato { get; set; }

        [Display(Name = "Código Administrativo:")]
        public string CodigoAdministrativo { get; set; }

        [Display(Name = "Nº do cartão de postagem:")]
        public string CartaoPostagem { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoPesquisa? SituacaoValorID { get; set; }

        public  IQueryable<ConvenioCorreios> Convenios { get; set; }
    }
}