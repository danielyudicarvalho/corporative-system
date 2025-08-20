namespace Mapping.Logic.Modules.SistemaLegado.Financeiro
{
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Galera.Financeiro;

    public class RetnSegtuGaleraMap : EntityTypeConfiguration<RetnSegtuGalera>
    {
        public RetnSegtuGaleraMap()
        {
            // Primary Key
            HasKey(t => t.Codigo);

            //// Table & Column Mappings
            ToTable("retn_segtu");
            Property(t => t.Codigo).HasColumnName("codigo");
            Property(t => t.CodigoLote).HasColumnName("cod_lote");
            Property(t => t.ControleT).HasColumnName("controle_t");
            Property(t => t.ServicoT).HasColumnName("servico_t");
            Property(t => t.CodigoMovimentoT).HasColumnName("codmov_t");
            Property(t => t.CodigoCedente).HasColumnName("cod_cedente");
            Property(t => t.NossoNumero).HasColumnName("nosso_numero");
            Property(t => t.DataVencimento).HasColumnName("dt_vencimento");
            Property(t => t.ValorTitulo).HasColumnName("vl_titulo");
            Property(t => t.AgenciaCredoraDigitoVerificador).HasColumnName("agencia_cr_dv");
            Property(t => t.CodigoMoeda).HasColumnName("cod_moeda");
            Property(t => t.ValorTarifa).HasColumnName("vl_tarifa");
            Property(t => t.MotivoOcorrencia).HasColumnName("motivo_ocorr");
            Property(t => t.ControleU).HasColumnName("controle_u");
            Property(t => t.ServicoU).HasColumnName("servico_u");
            Property(t => t.CodigoMovimentoU).HasColumnName("codmov_u");
            Property(t => t.ValorAcrescimo).HasColumnName("vl_acresc");
            Property(t => t.ValorDesconto).HasColumnName("vl_desconto");
            Property(t => t.ValorAbatimento).HasColumnName("vl_abat");
            Property(t => t.ValorIof).HasColumnName("vl_iof");
            Property(t => t.ValorPago).HasColumnName("vl_pago");
            Property(t => t.ValorLiquido).HasColumnName("vl_liquido");
            Property(t => t.ValorOutrasDespesas).HasColumnName("vl_outrasdesp");
            Property(t => t.ValorOutrosCreditos).HasColumnName("vl_outroscred");
            Property(t => t.DataOcorrencia).HasColumnName("dt_ocorr");
            Property(t => t.DataCredito).HasColumnName("dt_credito");
            Property(t => t.DataDebitoTarifa).HasColumnName("dt_debtarifa");
            Property(t => t.NumeroDocumento).HasColumnName("num_documento");
            Property(t => t.TipoDocumento).HasColumnName("tp_documento");
            Property(t => t.TipoPessoa).HasColumnName("tp_pessoa");
            Property(t => t.CdCrea).HasColumnName("cd_crea");
            Property(t => t.Registro).HasColumnName("registro");
            Property(t => t.Nome).HasColumnName("nome");
            Property(t => t.Cau).HasColumnName("cau");
            Property(t => t.DataCadastro).HasColumnName("data_cadastro");
        }
    }
}
