namespace Domain.Logic.Entities.Autenticacao
{
    using System;

    public class UsuarioAcessoGovBr
    {
        public UsuarioAcessoGovBr() { }

        public Guid UsuarioAcessoGovBrID { get; set; }
        public int UsuarioID { get; set; }
        public string IdToken { get; set; }
        public DateTime DataCadastro { get; set; }
    }
}