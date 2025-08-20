namespace Application.ViewModel.GestaoPessoal.Colaborador.Visualizar
{
    using System;
    using Domain.Logic.ConstantTypes;
    public class VisualizarColaboradorAreaLotacaoRamalViewModel
    {
        public int ColaboradorAreaLotacaoRamalID { get; set; }
        public int? ColaboradorAreaLotacaoID { get; set; }
        public int? PessoaAreaID { get; set; }
        public int Ramal { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public ESituacaoColaboradorAreaLotacaoRamal SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
    }
}
