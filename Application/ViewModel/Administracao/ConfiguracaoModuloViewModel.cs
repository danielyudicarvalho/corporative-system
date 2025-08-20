namespace Application.ViewModel.Administracao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using System;

    public class ConfiguracaoModuloViewModel
    {
        public int ConfiguracaoModuloID { get; set; }
        public int ModuloID { get; set; }
        public ETipoConfiguracaoModulo TipoValorID { get; set; }
        public decimal? Decimal { get; set; }
        public DateTime? Data { get; set; }
        public string Texto { get; set; }
        public int? Inteiro { get; set; }
        public bool? Logico { get; set; }
        public ESituacaoConfiguracaoModulo SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
    }
}