namespace Domain.Logic.Entities.Cadastro.Correios
{
    using Architecture;
    using Entities.Postagem;
    using System.Collections.Generic;

    public class MotivoDevolucaoAR : BaseEntity
    {
        public int MotivoDevolucaoARID { get; set; }
        public string Descricao { get; set; }
        public bool Visivel { get; set; }

        public override bool EstadoValido()
        {
            throw new System.NotImplementedException();
        }

        public virtual ICollection<ControlePostagem> Postagens { get; set; } = new List<ControlePostagem>();
    }
}