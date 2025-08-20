using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Logic.ConstantTypes.Cadastro;

namespace Application.ViewModel.Atendimento.MontagemProcesso
{
    public class MontagemPessoaJuridicaViewModel
    {
        public MontagemPessoaJuridicaViewModel()
        {
            ResponsaveisTecnicoProcessoPessoaJuridica = new List<ResponsavelTecnicoProcessoPessoaJuridicaViewModel>();
        }

        [Display(Name = "UF Registro:")]
        public EUFForaMS? UFRegistroID { get; set; }

        [Display(Name = "Número do Registro:"), StringLength(20, ErrorMessage = "Máximo 20 caracteres!")]
        public string NumeroRegistro { get; set; }

        [Display(Name = "Data de Validade:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? DataValidadeVisto { get; set; }

        [Display(Name = "Restrição:")]
        public string Restricao { get; set; }

        public List<ResponsavelTecnicoProcessoPessoaJuridicaViewModel> ResponsaveisTecnicoProcessoPessoaJuridica { get; set; }
    }
}