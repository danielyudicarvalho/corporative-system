namespace Domain.Logic.Entities.Legado.Portal
{
    using System;
    public class UsuarioPortalLegado
    {
        public int Id { get; set; }
        public string  CpfCnpj { get; set; }
        public string NomeUsuario { get; set; }
        public string Email { get; set; }
        public string Senha { get; set; }
        public DateTime DataUltimoAcesso { get; set; }
    }
}
