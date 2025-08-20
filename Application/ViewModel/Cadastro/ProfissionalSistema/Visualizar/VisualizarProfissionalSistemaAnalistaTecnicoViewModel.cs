namespace Application.ViewModel.Cadastro.ProfissionalSistema.Visualizar
{
    using System;
    using Domain.Logic.ConstantTypes.Cadastro;
    public class VisualizarProfissionalSistemaAnalistaTecnicoViewModel
    {
        public int ProfissionalSistemaAnalistaTecnicoID { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public ETipoAutorizacaoAnalistaTecnico TipoAutorizacaoValorID { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public string Cadastro => $"{UsuarioCadastro} em {DataCadastro}.";
        public string Atualizacao => UsuarioAtualizacaoID.HasValue ?  $"{UsuarioAtualizacao} em {DataAtualizacao}." :null;

    }
}
