using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Domain.Logic.Entities.Receituario;

namespace Application.ViewModel.Receituario.Produto
{
    public class ProdutoComercialViewModel
    {
        public ProdutoComercialViewModel()
        {
            UnidadesMedidaID = new List<int>();
            CodigosClasseIagroID = new List<int>();
        }

        public int CodigoProdutoIagroID { get; set; }

        [Required(ErrorMessage = "Informe o nome comercial!")]
        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Número do registro:")]
        [StringLength(20, ErrorMessage = "O Número do registro pode conter no máximo 20 caractéres.")]
        public string NumeroRegistro { get; set; }

        [Display(Name = "Classe Toxicológica:")]
        [Required(ErrorMessage = "Selecione a a classe toxicológica.")]
        public int? CodigoClasseToxicologicaIagroID { get; set; }
        public IQueryable<ClasseToxicologica> ClasseToxicologicas { get; set; }

        [Display(Name = "Unidade de medida:")]
        [Required(ErrorMessage = "Selecione a(s) unidade(s) de medida.")]
        public List<int> UnidadesMedidaID { get; set; }
        public IQueryable<UnidadeMedidaAgrotoxico> Unidades { get; set; }

        [Display(Name = "Classe Agronômica:")]
        [Required(ErrorMessage = "Selecione a(s) classe(s) agronômica.")]
        public List<int> CodigosClasseIagroID { get; set; }
        public IQueryable<ClasseAgronomica> ClassesAgronomicas { get; set; }

    }
}
