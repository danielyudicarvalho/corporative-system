namespace Application.ViewModel.Diaria.Autorizador
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Base;
    public class DiariaAutorizadorViewModel : BaseViewModel
    {
        public int DiariaAutorizadorID { get; set; }
        public int CargoID { get; set; }
        public ESituacaoDiariaAutorizador SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public string Cargo { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
    }
}