namespace Repository.Logic.Context
{
    using Data.Logic.Context;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PJ;
    using System.Data.Entity;

    public class CadastroContext : ECreaContext
    {
        public DbSet<Pessoa> Pessoa { get; set; }
        public DbSet<Usuario> Usuario { get; set; }
        public DbSet<PessoaJuridica> PessoaJuridica { get; set; }
        public DbSet<Municipio> Municipio { get; set; }
        public DbSet<Feriado> Feriado { get; set; }
        public DbSet<NumeroArtRa> NumeroArtRa { get; set; }
        public DbSet<ObraServicoArt> ObraServicoArt { get; set; }
        public DbSet<ObraServicoArtMultiplaMensal> ObraServicoArtMultiplaMensal { get; set; }
        public DbSet<VinculoContratual> VinculoContratual { get; set; }
    }
}