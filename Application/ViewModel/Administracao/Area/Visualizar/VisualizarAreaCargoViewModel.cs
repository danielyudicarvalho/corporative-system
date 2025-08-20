namespace Application.ViewModel.Administracao.Area.Visualizar
{
    using System;
    using Domain.Logic.ConstantTypes;
    public class VisualizarAreaCargoViewModel
    {
        public int AreaCargoID { get; set; }
        public int AreaID { get; set; }
        public int CargoID { get; set; }
        public int QtdMaximaCargo { get; set; }
        public int AreaCargoPaiID { get; set; }
        public ESituacaoCargo SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public string Cargo { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public string Pai { get; set; }
        public string DescricaoCargo => !string.IsNullOrEmpty(Pai) ? $"{Pai} -> {Cargo}" : Cargo; 
    }
}
