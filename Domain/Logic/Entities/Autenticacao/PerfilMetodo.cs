namespace Domain.Logic.Entities.Autenticacao
{
    using Architecture;
    using System;

    public class PerfilMetodo : BaseEntity
    {
        public int PerfilID { get; set; }
        public int MetodoID { get; set; }
        public bool AcessoRapido { get; set; }

        public virtual Perfil Perfil { get; set; }
        public virtual Metodo Metodo { get; set; }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}