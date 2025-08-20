namespace Domain.Logic.Entities.Autenticacao
{
    using Architecture;
    using ConstantTypes;
    using System.Collections.Generic;
    using System.Linq;

    public class Modulo : BaseEntity
    {
        public int ModuloID { get; set; }
        public string Descricao { get; set; }

        public virtual ICollection<Metodo> Metodos { get; set; } = new List<Metodo>();

        public IEnumerable<Metodo> MetodosAtivos => Metodos.Where(m => m.SituacaoID == ESituacao.ATIVO);

        public override bool EstadoValido()
        {
            throw new System.NotImplementedException();
        }
    }
}