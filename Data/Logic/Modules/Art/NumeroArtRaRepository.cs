namespace Data.Logic.Modules.Art
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Interfaces.Repository.Modules.Art;
    using System.Linq;

    public class NumeroArtRaRepository : BaseRepositorio<NumeroArtRa, ECreaContext>, INumeroArtRaRepository
    {
        public string GerarNumero(int usuarioID, int exercicio)
        {
            var sequencial = ObterTodos().Where(n => n.Exercicio == exercicio).Select(n => n.Sequencial).DefaultIfEmpty(0).Max() + 1;
            var numeroArtRa = $"{(int)EConselhoRegional.CREA___MS}{exercicio}{sequencial.ToString().PadLeft(7, '0')}";

            return Inserir(new NumeroArtRa(numeroArtRa, sequencial, exercicio, usuarioID)) ? numeroArtRa : string.Empty;
        }
    }
}