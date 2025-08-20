using System;
using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes.Cadastro;
using Domain.Logic.ConstantTypes.Fiscalizacao;

namespace Application.ViewModel.Fiscalizacao.FichaVisita
{
    [Serializable]
    public class NovoResponsavelViewModel : BaseViewModel
    {
        public int ResponsavelFichaVisitaID { get; set; }
        public int FichaVisitaID { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Nome:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string Nome { get; set; }

        [Display(Name = "E-Mail:")]
        public string Email { get; set; }

        [Display(Name = "Tipo do Responsável:")]
        public ETipoResponsavelFiscalizacao? TipoResponsavelValorID { get; set; }

        [Display(Name = "Nº Registro:")]
        public string NumeroRegistro { get; set; }

        [Display(Name = "UF Registro:")]
        public EUF? UFRegistroID { get; set; }

        [Display(Name = "Nº Visto:")]
        public string NumeroVisto { get; set; }
    }
}