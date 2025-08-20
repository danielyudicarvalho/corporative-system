namespace Application.ViewModel.Receituario.BlocoReceitaAgronomica
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class VisualizarBlocoReceitaAgronomicaViewModel : BaseViewModel
    {
        public int BlocoReceitaAgronomicaID { get; set; }

        [Display(Name = "CPF:")]
        public string CpfProfissional { get; set; }

        [Display(Name = "Nome:")]
        public string NomeProfissional { get; set; }

        [Display(Name = "Número do Registro/Visto:")]
        public string NumeroRegistroVisto { get; set; }

        [Display(Name = "Número da ART:")]
        public string NumeroArt { get; set; }
        public int? ArtID { get; set; }

        [Display(Name = "Período Emissão:")]
        public DateTime PeriodoEmissao { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoBlocoReceitaAgronomica SituacaoValorID { get; set; }

        [Display(Name = "Data:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Data:")]
        public DateTime? DataAtualizacao { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioAtualizacao { get; set; }

        public List<string> Numeros { get; set; } = new List<string>();
    }
}