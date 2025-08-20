namespace Application.ViewModel.Processo.Administrativo.NivelAcesso
{
    using Autenticacao.Usuario;
    using Domain.Logic.ConstantTypes;
    using System;

    public class ProcessoAdmNivelAcessoViewModel
    {
        public int ProcessoAdmNivelAcessoID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public int UsuarioID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public UsuarioViewModel Usuario { get; set; }
    }
}