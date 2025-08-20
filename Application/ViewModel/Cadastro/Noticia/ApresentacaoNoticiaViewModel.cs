using System;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.Cadastro.Noticia
{
    public class ApresentacaoNoticiaViewModel
    {
        public int NoticiaID { get; set; }

        [Display(Name = "Título")]
        public string Titulo { get; set; }

        [Display(Name = "Descrição")]
        public string Descricao { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime DataAtivacao { get; set; }
        public string Resumo => Descricao.Length > 400 ? Descricao.Substring(0, 399) + " ..." : Descricao;
        public bool PossuiImagem { get; set; }
        public string NomeClasse => typeof(Domain.Logic.Entities.Cadastro.Noticia.Noticia).FullName;

    }
}
