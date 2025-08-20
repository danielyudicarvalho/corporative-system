namespace Application.ViewModel.Administracao.Servico
{
    using System;
    using Domain.Logic.ConstantTypes;
    public class VisualizarServicoAprovadorViewModel
    {
        public int ServicoAprovadorID { get; set; }
        public int ServicoID { get; set; }
        public int AreaID { get; set; }
        public int CargoID { get; set; }
        public int Ordem { get; set; }
        public ESituacaoServicoAprovador SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public string Area { get; set; }
        public string Cargo { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
    }
}
