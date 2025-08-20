namespace Application.ViewModel.Cadastro.Arquivo.Documento
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class DocumentoViewModel : BaseViewModel
    {
        public int DocumentoID { get; set; }
        public ESituacaoDocumento SituacaoValorID { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        [Display(Name = "Descrição:"), Required(ErrorMessage = "Informe a descrição!"), StringLength(200, ErrorMessage = "A {0} deve possuir no máximo {2} caracteres.")]
        public string Descricao { get; set; }

        [Display(Name = "É Automático?")]
        public bool EhAutomatico { get; set; }

        [Display(Name = "Tipo de Documento Automático:")]
        public ETipoDocumentoAutomatico? TipoDocumentoAutomaticoValorID { get; set; }

        public List<MetadadoViewModel> Metadados { get; set; } = new List<MetadadoViewModel>();
        public List<DocumentoServicoViewModel> Servicos { get; set; } = new List<DocumentoServicoViewModel>();
    }
}