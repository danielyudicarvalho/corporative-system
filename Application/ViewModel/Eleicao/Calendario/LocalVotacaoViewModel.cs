namespace Application.ViewModel.Eleicao.Calendario
{
    using System;
    using Domain.Logic.ConstantTypes;
    public class LocalVotacaoViewModel
    {
        public int LocalVotacaoID { get; set; }
        public int CalendarioEleitoralID { get; set; }
        public int MunicipioID { get; set; }
        public ESituacaoLocalVotacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string  Municipio { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
    }
}
