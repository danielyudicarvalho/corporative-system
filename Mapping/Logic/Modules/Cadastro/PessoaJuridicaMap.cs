namespace Mapping.Logic.Modules.Cadastro
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Cadastro.PJ;
    public class PessoaJuridicaMap : EntityTypeConfiguration<PessoaJuridica>
    {
        public PessoaJuridicaMap()
        {
            // Primary Key
            HasKey(t => t.PessoaID);

            Property(t => t.RazaoSocial).IsRequired().HasMaxLength(200);
            Property(t => t.InscricaoEstadual).HasMaxLength(20);
            Property(t => t.InscricaoMunicipal).HasMaxLength(20);
            Property(t => t.ObjetoSocial);
            //this.Property(t => t.DataAbertura).IsRequired();

            // Table & Column Mappings
            ToTable("PessoaJuridica");
            Property(t => t.PessoaID).HasColumnName("PessoaID");
            Property(t => t.PessoaPaiID).HasColumnName("PessoaPaiID");
            Property(t => t.RazaoSocial).HasColumnName("RazaoSocial");
            Property(t => t.InscricaoEstadual).HasColumnName("InscricaoEstadual");
            Property(t => t.InscricaoMunicipal).HasColumnName("InscricaoMunicipal");
            Property(t => t.NaturezaJuridicaID).HasColumnName("NaturezaJuridicaID");
            Property(t => t.EhMatriz).HasColumnName("EhMatriz");
            Property(t => t.ObjetoSocial).HasColumnName("ObjetoSocial");
            Property(t => t.CapitalSocialInformadoNaMatriz).HasColumnName("CapitalSocialInformadoNaMatriz");
            Property(t => t.CapitalSocial).HasColumnName("CapitalSocial");
            Property(t => t.PossuiEngenhariaOuAgronomiaNaRazaoSocial).HasColumnName("PossuiEngenhariaOuAgronomiaNaRazaoSocial");
            Property(t => t.QuantidadeCotas).HasColumnName("QuantidadeCotas");
            Property(t => t.TipoEmpresaValorID).HasColumnName("TipoEmpresaValorID");
            Property(t => t.DataAbertura).HasColumnName("DataAbertura");
            Property(t => t.DataFechamento).HasColumnName("DataFechamento");
            Property(t => t.UnidadeFederativaCartorioJuntaID)
                .HasColumnName("UnidadeFederativaCartorioJuntaID")
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            // Relationships
            HasRequired(x => x.Matriz).WithMany(x => x.Filiais).HasForeignKey(x => x.PessoaPaiID);
            HasOptional(x => x.NaturezaJuridica).WithMany().HasForeignKey(x => x.NaturezaJuridicaID);

            
        }
    }
}