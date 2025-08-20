namespace Application.ViewModel.Cadastro.Noticia
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Autenticacao.Perfil;
    using Arquivo.Anexo;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    public class NoticiaViewModel
    {
        public NoticiaViewModel()
        {
            Perfis = new List<PerfilViewModel>();
        }
        public int NoticiaID { get; set; }

        [Display(Name = "Título")]
        [StringLength(100,ErrorMessage = "Máximo {1} caractéres")]
        [Required(ErrorMessage = "Informe o Título")]
        public string Titulo { get; set; }

        [Display(Name = "Descrição")]
        [Required(ErrorMessage = "Informe a Descrição")]
        public string Descricao { get; set; }
        public ESituacaoNoticia SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtivacao { get; set; }
        public int? UsuarioAtivacaoID { get; set; }
        public string NomeUsuarioCadastro { get; set; }
        public string NomeUsuarioAtualizacao { get; set; }
        public string NomeUsuarioAtivacao { get; set; }
        public NovoAnexoViewModel Anexo { get; set; }
        public int TotalLeitura { get; set; }
        public List<PerfilViewModel> Perfis { get; set; }
        public string Resumo => Descricao.RemoveTagHtml().RecortarTextoParaHtml(400) + " ...";
        public bool PossuiImagem => Anexo != null && Anexo.ArquivoID != Guid.Empty;
        public string NomeClasse => typeof(Domain.Logic.Entities.Cadastro.Noticia.Noticia).FullName;



    }
}
