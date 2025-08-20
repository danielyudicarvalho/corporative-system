using Domain.Logic.Entities.Autenticacao;
namespace Mapping.Logic.Modules.Autenticacao
{
    using System.Data.Entity.ModelConfiguration;
    public class TokenMap : EntityTypeConfiguration<Token>
    {
        public TokenMap()
        {
            HasKey(t =>  t.TokenID);

            ToTable("Token", "dbo");           

        }
    }
}
