namespace Application.ViewModel.Autenticacao.Usuario
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System;

    public class UsuarioWbsViewModel : BaseViewModel
    {
        public int UsuarioWbsID { get; set; }
        public Guid ChaveAcesso { get; set; }
        public string CpfCnpj { get; set; }
        public int? PessoaID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
    }
}
