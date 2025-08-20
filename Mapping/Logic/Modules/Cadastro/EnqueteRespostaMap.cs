namespace Mapping.Logic.Modules.Cadastro
{
    using Domain.Logic.Entities.Cadastro;
    using System.Data.Entity.ModelConfiguration;

    public class EnqueteRespostaMap : EntityTypeConfiguration<EnqueteResposta>
    {
        public EnqueteRespostaMap()
        {
            // Primary Key
            HasKey(t => t.EnqueteRespostaID);

            // Properties
            Property(t => t.EnqueteID).IsRequired();
            Property(t => t.RespostaID).IsOptional();
            Property(t => t.RespostaDiscursiva).IsOptional().HasMaxLength(500);
            Property(t => t.UsuarioID).IsRequired();
            Property(t => t.Data).IsRequired();
            

            // Table & Column Mappings
            ToTable("EnqueteResposta");
            
            Property(t => t.EnqueteID).HasColumnName("EnqueteID");
            Property(t => t.RespostaID).HasColumnName("RespostaID");
            Property(t => t.RespostaDiscursiva).HasColumnName("RespostaDiscursiva");

            HasRequired(t => t.Enquete).WithMany(t=>t.RespostasEnquete).HasForeignKey(t => t.EnqueteID);
            HasRequired(t => t.Usuario).WithMany().HasForeignKey(t => t.UsuarioID);
            HasOptional(t => t.Resposta).WithMany().HasForeignKey(t => t.RespostaID);
        }
    }
}
