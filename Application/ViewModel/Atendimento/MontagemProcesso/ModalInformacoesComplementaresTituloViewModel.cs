namespace Application.ViewModel.Atendimento.MontagemProcesso
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class ModalInformacoesComplementaresTituloViewModel
    {
        public int ProcessoID { get; set; }
        public int TituloProcessoPessoaFisicaID { get; set; }
        public string IndiceTituloSelecionado { get; set; }
        public int ServicoID { get; set; }
        public int? InstituicaoCursoID { get; set; }

        [Display(Name = "Instituição:")]
        public int? InstituicaoCampusID { get; set; }
        public List<SelectListItem> InstituicoesCampus { get; set; } = new List<SelectListItem>();

        [Display(Name = "Curso:")]
        public int? CursoID { get; set; }
        public List<SelectListItem> Cursos { get; set; } = new List<SelectListItem>();

        [Display(Name = "Título:")]
        public int? TituloProfissionalID { get; set; }
        public List<SelectListItem> Titulos { get; set; } = new List<SelectListItem>();

        [Display(Name = "Tipo de Registro:")]
        public int? TipoRegistroPessoaFisicaValorID { get; set; }
        public ETipoRegistroPessoaFisica ETipoRegistroPessoaFisica { get; set; }

        [Display(Name = "Modalidade:")]
        public int? ModalidadeEnsinoValorID { get; set; }
        public EModalidadeEnsino EModalidadeEnsino { get; set; }

        [Display(Name = "Data Fim Registro Provisório:")]
        public DateTime? DataFim { get; set; }

        [Display(Name = "Data Colação/Conclusão:")]
        public DateTime? DataColacaoConclusao { get; set; }

        [Display(Name = "Atribuição:")]
        public string Atribuicao { get; set; }

        [Display(Name = "Restrição:")]
        public string Restricao { get; set; }

        public TituloProfissional TituloProfissional { get; set; }
    }
}