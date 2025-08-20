namespace Mapping.Logic.Modules.SistemaLegado.Financeiro
{
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Galera.Financeiro;

    public class AnuidadeParcelasGaleraMap : EntityTypeConfiguration<AnuidadeParcelasGalera>
    {
        public AnuidadeParcelasGaleraMap()
        {
            // Primary Key
            HasKey(t => t.Sequencial);

            //// Table & Column Mappings
            ToTable("anuidade_parcelas");
            Property(t => t.Sequencial).HasColumnName("sequencial");
            Property(t => t.Codigo).HasColumnName("codigo");
            Property(t => t.NossoNumero).HasColumnName("nosso_numero");
            Property(t => t.Tipo).HasColumnName("tipo");
            Property(t => t.NumeroParcela).HasColumnName("nrpar");
            Property(t => t.QuantidadePaga).HasColumnName("qtpa");
            Property(t => t.VePa).HasColumnName("vepa");
            Property(t => t.DataPagamento).HasColumnName("dtpg");
            Property(t => t.NumeroRecibo).HasColumnName("nrec");
            Property(t => t.ValorRecebido).HasColumnName("valr");
            Property(t => t.Valor).HasColumnName("valor");
            Property(t => t.Observacao).HasColumnName("obs");
            Property(t => t.LocPar).HasColumnName("locpar");
            Property(t => t.Registro).HasColumnName("registro");
            Property(t => t.Nome).HasColumnName("nome");
            Property(t => t.CodigoTitulo).HasColumnName("codtitulo");
            Property(t => t.CpfCnpj).HasColumnName("cpf_cnpj");
            Property(t => t.Idade).HasColumnName("idade");
            Property(t => t.Sexo).HasColumnName("sexo");
            Property(t => t.Contribuicao).HasColumnName("contribuicao");
            Property(t => t.CapitalSocial).HasColumnName("capital_social");
            Property(t => t.DataCadastro).HasColumnName("data_cad");
            Property(t => t.TipoParcela).HasColumnName("tipoparcela");
            Property(t => t.Exercicio).HasColumnName("exercicio");
            Property(t => t.CodigoBarras).HasColumnName("codigo_barras");
            Property(t => t.LinhaDigitavel).HasColumnName("linha_digitavel");
        }
    }
}
