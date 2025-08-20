using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Mvc;
using Domain.Logic.ConstantTypes.Cadastro;

namespace Application.ViewModel.Anuidade
{
    public class GerarDividaAnuidadeViewModel
    {
        public int PessoaID { get; set; }
        [Display(Name = "Exercício:")]
        //[Range(1999,2018,ErrorMessage = "O {0} deve estar entre o intervalo de {1} até {2}.")]
        [Required(ErrorMessage = "Informe o Exercício!")]
        public int? Exercicio { get; set; }
        public ETipoPessoa TipoPessoa { get; set; }
        public IEnumerable<SelectListItem> Exercicios => exercicios ?? (exercicios = ExerciciosValidos());

        private IEnumerable<SelectListItem> exercicios;
        private IEnumerable<SelectListItem> ExerciciosValidos()
        {
            var lista = new List<SelectListItem>();
            for (var ano = 1999; ano <= DateTime.Today.Year; ano++)
            {
                lista.Add(new SelectListItem {Text = ano.ToString(),Value = ano.ToString()});
            }
            return lista.OrderByDescending(x=>x.Value);
        }

    }
}
