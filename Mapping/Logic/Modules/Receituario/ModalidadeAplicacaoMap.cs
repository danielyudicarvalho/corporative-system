using Domain.Logic.Entities.Receituario;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Receituario
{
    public class ModalidadeAplicacaoMap : EntityTypeConfiguration<ModalidadeAplicacao>
    {
        public ModalidadeAplicacaoMap()
        {
            HasKey(t => t.ModalidadeAplicacaoID);

            // Properties       

            Property(t => t.Descricao).HasMaxLength(56);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.DataCadastro).IsRequired();

            // Table & Column Mappings
            ToTable("ModalidadeAplicacao");

            Property(t => t.ModalidadeAplicacaoID).HasColumnName("ModalidadeAplicacaoID");
            Property(t => t.Descricao).HasColumnName("Descricao");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");

        } }
    }
