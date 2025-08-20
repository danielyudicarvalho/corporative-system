namespace Application.ViewModel.Eleicao.Calendario
{
    using System;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    public class CalendarioEleitoralViewModel
    {
        public int CalendarioEleitoralID { get; set; }
        public string Descricao { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public ETipoCalendarioEleitoral TipoCalendarioEleitoralValorID { get; set; }
        public ESituacaoCalendarioEleitoral SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public IList<LocalVotacaoViewModel> LocaisValidos { get; set; } = new List<LocalVotacaoViewModel>();
    }
}
