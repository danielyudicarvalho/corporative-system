namespace Application.ViewModel.Reuniao.Votacao.Manutencao
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using Domain.Logic.ConstantTypes;
    public class ResultadoConsultaReuniaoViewModel
    {
        public int ReuniaoID { get; set; }
        public Guid Codigo { get; set; }
        public int ReuniaoPautaID { get; set; }

        [Display(Name = "Finalidade:")]
        public EFinalidadeReuniao FinalidadeValorID { get; set; }

        [Display(Name = "Área:")]
        public int? AreaID { get; set; }
        public string Area { get; set; }


        [Display(Name = "Tipo :")]
        public ETipoReuniao? TipoReuniaoValorID { get; set; }


        [Display(Name = "Número:")]
        public string Numero { get; set; }


        [Display(Name = "Exercício:")]
        public int? Exercicio { get; set; }


        [Display(Name = "Data de Início:")]
        public DateTime? DataHoraInicio { get; set; }

        [Display(Name = "Data de Término:")]
        public DateTime? DataHoraFim { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoReuniao SituacaoValorID { get; set; }

        [Display(Name = "Quantidade Necessária Quórum:")]
        public int? QuantidadeQuorum { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Data:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioAtualizacao { get; set; }

        [Display(Name = "Data:")]
        public DateTime? DataAtualizacao { get; set; }
    }
}
