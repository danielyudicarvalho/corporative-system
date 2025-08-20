namespace Application.ViewModel.SistemaLegado.Portal
{
    using Commons.Util;
    using Base;
    using System.ComponentModel.DataAnnotations;
    using System;
    public class UsuarioPortalLegadoViewModel : BaseViewModel
    {
        public UsuarioPortalLegadoViewModel()
        {
            SenhaExibicao = "**************";
        }

        public int Id { get; set; }
        public string CpfCnpj { get; set; }

        [Display(Name = "Nome Usuario:")]
        public string NomeUsuario { get; set; }
        public string Email { get; set; }

        [Display(Name = "Senha:")]
        public string Senha { get; set; }
        public string SenhaExibicao { get; private set; }

        public DateTime DataUltimoAcesso { get; set; }

        internal void ResetSenhaPadrao(bool foiAlterada)
        {
            if (foiAlterada)
            {
                SenhaExibicao = "1234";
                AdicionarMensagem("Senha alterada com sucesso!", ETipoMensagem.SUCESSO);
                AdicionarMensagem("Sua nova senha é (1234).", ETipoMensagem.INFORMATIVO);
            }
            else
            {
                AdicionarQuebraDeRegra("Não foi possível alterar a senha!");
                SenhaExibicao = "**************";
            }
        }
    }
}
