namespace Application.ViewModel.Atendimento.MontagemProcesso
{
    using Domain.Logic.Entities.Atendimento;
    using System;

    public class TituloProcessoPessoaFisicaViewModel
    {
        public int TituloProcessoPessoaFisicaID { get; set; }
        public int? InstituicaoCursoID { get; set; }
        public string InstituicaoDescricao { get; set; }
        public string CampusDescricao { get; set; }
        public string CursoDescricao { get; set; }
        public string MunicipioDescricao { get; set; }
        public int? TituloProfissionalID { get; set; }
        public string TituloProfissionalDescricao { get; set; }
        public DateTime? DataColacaoConclusao { get; set; }
        public string Restricao { get; set; }
        public string Atribuicao { get; set; }
        public DateTime? DataFim { get; set; }
        public int? SolicitacaoItemRegistroID { get; set; }
        public int? TipoRegistroPessoaFisicaValorID { get; set; }
        public string TipoRegistroPessoaFisicaDescricao { get; set; }
        public int? ModalidadeEnsinoValorID { get; set; }
        public string ModalidadeEnsinoDescricao { get; set; }

        public SolicitacaoItemRegistro SolicitacaoItemRegistro { get; set; }
    }
}