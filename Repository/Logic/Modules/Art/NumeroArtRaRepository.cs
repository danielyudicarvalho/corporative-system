namespace Repository.Logic.Modules.Art
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Art;
    using IArt;
    using System;
    using System.Linq;

    public class NumeroArtRaRepository : RepositorioGenerico<NumeroArtRa, CadastroContext>, INumeroArtRaRepository
    {
        public string GerarNumero(int codigoCreaConfea, int usuarioID, int? exercicio = null)
        {
            exercicio = exercicio ?? DateTime.Now.Year;
            int sequencial = ObterTodos().Where(n => n.Exercicio == exercicio).Select(n => n.Sequencial).DefaultIfEmpty(0).Max() + 1;
            string numeroArtRa = string.Format("{0}{1}{2}", codigoCreaConfea, exercicio, sequencial.ToString().PadLeft(7, '0'));

            NumeroArtRa numero = new NumeroArtRa
            {
                Numero = numeroArtRa,
                Sequencial = sequencial,
                Exercicio = exercicio.Value,
                DataCadastro = DateTime.Now,
                UsuarioCadastroID = usuarioID
            };

            if (Inserir(numero))
                return numeroArtRa;
            else
                return string.Empty;
        }
    }
}
