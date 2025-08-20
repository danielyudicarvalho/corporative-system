namespace Application.ViewModel.Processo.Administrativo
{
    using System;
    using Autenticacao.Usuario;
    using Domain.Logic.ConstantTypes;

    public class TipoPublicacaoProcessoAdmViewModel
    {
        public int TipoPublicacaoProcessoAdmID { get; set; }
        public string Descricao { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public UsuarioViewModel UsuarioCadastro { get; set; }
        public UsuarioViewModel UsuarioAtualizacao { get; set; }
    }
}