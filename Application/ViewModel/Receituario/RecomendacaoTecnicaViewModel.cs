namespace Application.ViewModel.Receituario
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Domain.Logic.Entities.Poco.ESaniagro.Produtos;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using Base;
    public class RecomendacaoTecnicaViewModel : BaseViewModel
    {
        public int ReceitaID { get; set; }
        public int CulturaIDIAGROmodal { get; set; }

        [Display(Name = "Diagnóstico:")]
        [Required(ErrorMessage = "Selecione o diagnóstico.")]
        public int? DiagnosticoIDIAGRO { get; set; }
        public string DiagnosticoDescricao { get; set; }

        [Display(Name = "Nome comum do diagnóstico:")]
        [StringLength(100,ErrorMessage = "O Nome comum do diagnóstico deve conter no máximo 100 caracteres.")]
        public string NomePopularDiagnostico { get;set; }

        [Display(Name = "Produto Comercial:")]
        [Required(ErrorMessage = "Selecione o produto comercial.")]
        public int? ProdutoIDIAGRO { get; set; }

        [Display(Name = "Área a Tratar(ha):")]
        [Required(ErrorMessage = "Selecione o produto comercial.")]
        public decimal? AreaTratar { get; set; }

        [Display(Name = "Unidade da Dose:")]
        [Required(ErrorMessage = "Selecione a unidade da dose.")]
        public int? UnidadeMedidaDoseID { get; set; }
        public List<SelectListItem> Unidades { get; set; }

        [Display(Name = "Dose:")]
        [Required(ErrorMessage = "Informe a dose.")]
        public decimal? Dose { get; set; }

        [Display(Name = "Intervalo de Segurança (dias):")]
        [Required(ErrorMessage = "Informe o intervalo de segurança (dias).")]
        public short? IntervaloSeguranca { get; set; }

        [Display(Name = "Qtde Total:")]
        [Required(ErrorMessage = "Informe a quantidade total.")]
        public decimal? QuantidadeTotal { get; set; }

        [Display(Name = "Classe Agronômica:")]
        [Required(ErrorMessage = "Selecione classe agronômica.")]
        public int? ClasseAgronomicaIDIAGRO { get; set; }

        [Display(Name = "Classe Toxicológica:")]
        [Required(ErrorMessage = "Selecione classe toxicológica.")]
        public int? ClasseToxicologicaIDIAGRO { get; set; }

        [Display(Name = "Modalidade de aplicação:")]
        [Required(ErrorMessage = "Selecione a modalidade de aplicação.")]
        public int? ModalidadeAplicacaoID { get; set; }
        public List<SelectListItem> Modalidades { get; set; }

        [Display(Name = "Modalidade de Aplicação:")]
        [Required(ErrorMessage = "Selecione a modalidade de aplicação.")]
        public int? ModalidadeIDIAGRO { get; set; }

        [Display(Name = "Instruções para aplicação aérea:")]
        [Required(ErrorMessage = "Informe a instruções para aplicação aérea.")]
        [StringLength(256, ErrorMessage = "Instruções para aplicação aérea deve conter no máximo 256 caracteres.")]
        public string InstrucoesAplicacaoAerea { get; set; }

        [Display(Name = "Número de Aplicações:")]
        [Required(ErrorMessage = "Informe o número de aplicações.")]
        public short? NumeroAplicacao { get; set; }

        [Display(Name = "Época de Aplicações:")]
        [Required(ErrorMessage = "Informe a época de aplicações.")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres!")]
        public string EpocaAplicacao { get; set; }

        [Display(Name = "Observações:")]
        [Required(ErrorMessage = "Informe a observação.")]
        [StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string Observacao { get; set; }

        [Display(Name = "Volume de Calda:")]
        [Required(ErrorMessage = "Informe o volume de calda.")]
        public decimal? VolumeCalda { get; set; }

        [Display(Name = "Unidade Volume de Calda:")]
        [Required(ErrorMessage = "Selecione a unidade do volume de calda.")]
        public int? UnidadeMedidaVolumeCaladaID { get; set; }

        [Display(Name = "Unidade Qtde Total:")]
        [Required(ErrorMessage = "Selecione a unidade da Qtde Total.")]
        public int? UnidadeMedidaTotalID { get; set; }
        public List<SelectListItem> UnidadesTotal { get; set; }

        public string ClasseAgronomicaDescricao { get; private set; }
        public string ModalidadeDescricao { get; private set; }
        public string ClasseToxicologicaDescricao { get; private set; }
        public string ProdutoDescricao { get; private set; }

        public void ConfiguarDescricoesIAGRO(Produtos produto)
        {
            if (produto == null) return;

           
            if (ClasseAgronomicaIDIAGRO.HasValue)
                ClasseAgronomicaDescricao = produto.ClassesAgronomicas.First(x => x.GrupoID == ClasseAgronomicaIDIAGRO.Value).Descricao;

            if (ModalidadeIDIAGRO.HasValue)
                ModalidadeDescricao = produto.ModalidadesAplicacao.First(x => x.ModalidadeAplicacaoID == ModalidadeIDIAGRO.Value).Descricao;

            ProdutoDescricao = produto.NomeComercialProduto;
            ClasseToxicologicaDescricao = produto.ClasseToxicologica.Nome;
        }
    }
}
