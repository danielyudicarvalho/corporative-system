using Domain.Logic.Entities.Receituario;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Receituario
{
    public class ReceitaAgronomicaRecomendacaoTecnicaMap : EntityTypeConfiguration<ReceitaAgronomicaRecomendacaoTecnica>
    {
        public ReceitaAgronomicaRecomendacaoTecnicaMap()
        {
            HasKey(t => t.RecomendacaoTecnicaID);

            // Properties       
            Property(t => t.AreaTratar).IsRequired();
            Property(t => t.CodigoClasseIagroID).IsOptional();
            Property(t => t.CodigoClasseToxicologicaIagroID).IsOptional();
            Property(t => t.ModalidadeAplicacaoID).IsOptional();
            Property(t => t.NumeroAplicacao).IsRequired();
            Property(t => t.EpocaAplicacao).HasMaxLength(100);
            Property(t => t.QuantidadeTotal).IsRequired();
            Property(t => t.Dose).IsRequired();
            Property(t => t.VolumeCalda).IsRequired();
            Property(t => t.UnidadeMedidaDoseID).IsRequired();
            Property(t => t.UnidadeMedidaVolumeCaladaID).IsRequired();
            Property(t => t.IntervaloSeguranca).IsRequired();
            Property(t => t.Observacao).HasMaxLength(200).IsRequired();

            Property(t => t.DiagnosticoIDIAGRO).IsOptional();
            Property(t => t.DiagnosticoDescricao).HasMaxLength(200).IsOptional();
            Property(t => t.ProdutoIDIAGRO).IsOptional();
            Property(t => t.ProdutoDescricao).HasMaxLength(200).IsOptional();
            Property(t => t.ClasseAgronomicaIDIAGRO).IsOptional();
            Property(t => t.ClasseAgronomicaDescricao).HasMaxLength(200).IsOptional();
            Property(t => t.ClasseToxicologicaIDIAGRO).IsOptional();
            Property(t => t.ClasseToxicologicaDescricao).HasMaxLength(200).IsOptional();
            Property(t => t.ModalidadeIDIAGRO).IsOptional();
            Property(t => t.ModalidadeDescricao).HasMaxLength(200).IsOptional();


            Ignore(x => x.DeveExcluir);


            // Table & Column Mappings
            ToTable("ReceitaAgronomicaRecomendacaoTecnica");

            Property(t => t.AreaTratar).HasColumnName("AreaTratar").HasPrecision(13,4);
            Property(t => t.CodigoClasseIagroID).HasColumnName("CodigoClasseIagroID");
            Property(t => t.CodigoClasseToxicologicaIagroID).HasColumnName("CodigoClasseToxicologicaIagroID");
            Property(t => t.ModalidadeAplicacaoID).HasColumnName("ModalidadeAplicacaoID");
            Property(t => t.NumeroAplicacao).HasColumnName("NumeroAplicacao");
            Property(t => t.EpocaAplicacao).HasColumnName("EpocaAplicacao");
            Property(t => t.QuantidadeTotal).HasColumnName("QuantidadeTotal").HasPrecision(18,4);
            Property(t => t.IntervaloSeguranca).HasColumnName("IntervaloSeguranca");
            Property(t => t.Observacao).HasColumnName("Observacao");

            Property(t => t.Dose).HasColumnName("Dose").HasPrecision(18,4);
            Property(t => t.VolumeCalda).HasColumnName("VolumeCalda").HasPrecision(18,2); 
            Property(t => t.UnidadeMedidaDoseID).HasColumnName("UnidadeMedidaDoseID");
            Property(t => t.UnidadeMedidaVolumeCaladaID).HasColumnName("UnidadeMedidaVolumeCaladaID");

            HasRequired(x => x.ClasseAgronomica).WithMany().HasForeignKey(x => x.CodigoClasseIagroID);
            HasRequired(x => x.ClasseToxicologica).WithMany().HasForeignKey(x => x.CodigoClasseToxicologicaIagroID);
            HasRequired(x => x.ModalidadeAplicacao).WithMany().HasForeignKey(x => x.ModalidadeAplicacaoID);
            HasRequired(x => x.UnidadeMedidaDose).WithMany().HasForeignKey(x => x.UnidadeMedidaDoseID);
            HasRequired(x => x.UnidadeMedidaVolumeCalda).WithMany().HasForeignKey(x => x.UnidadeMedidaVolumeCaladaID);
            HasOptional(x => x.UnidadeMedidaTotal).WithMany().HasForeignKey(x => x.UnidadeMedidaTotalID);



        }
    }
}
