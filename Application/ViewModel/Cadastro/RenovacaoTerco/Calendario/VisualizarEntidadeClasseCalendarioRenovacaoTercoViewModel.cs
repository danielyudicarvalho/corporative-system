namespace Application.ViewModel.Cadastro.RenovacaoTerco.Calendario
{
    using Domain.Logic.ConstantTypes;
    using Pessoa.Juridica.Visualizar;
    using System;

    public class VisualizarEntidadeClasseCalendarioRenovacaoTercoViewModel
    {
        public VisualizarPessoaJuridicaViewModel EntidadeClasse { get; set; }
        public ESituacaoEntidadeClasseCalendarioRenovacaoTerco SituacaoValorID { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }
    }
}