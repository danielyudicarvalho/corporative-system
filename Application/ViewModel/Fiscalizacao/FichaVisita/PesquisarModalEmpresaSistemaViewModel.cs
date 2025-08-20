using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Application.ViewModel.Base;
using Domain.Logic.Entities.Cadastro.PJ.Empresa;

namespace Application.ViewModel.Fiscalizacao.FichaVisita
{
    [Serializable]
    public class PesquisarModalEmpresaSistemaViewModel : BaseViewModel
    {
        public int FichaVisitaID { get; set; }

        [Display(Name = "CNPJ:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Nome/Razão:")]
        public string Nome { get; set; }

        [Display(Name = "Nº Registro/Visto:")]
        public string NumeroRegistroVisto { get; set; }

        public IQueryable<EmpresaSistema> Empresas { get; set; }
    }
}