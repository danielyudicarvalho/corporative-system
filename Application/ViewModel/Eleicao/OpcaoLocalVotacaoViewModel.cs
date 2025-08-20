namespace Application.ViewModel.Eleicao
{
    using System;
    using Domain.Logic.ConstantTypes;
    public class OpcaoLocalVotacaoViewModel
    {
        public int OpcaoLocalVotacaoID { get; set; }
        public long ProtocoloID { get; set; }
        public string ProtocoloFormatado { get; set; }
        public string NomeLocal { get; set; }
        public int LocalVotacaoID { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public ESituacaoOpcaoLocalVotacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
    }
}
