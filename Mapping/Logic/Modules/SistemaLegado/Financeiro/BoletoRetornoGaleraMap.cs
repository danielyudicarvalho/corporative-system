using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Galera.Financeiro;

namespace Mapping.Logic.Modules.SistemaLegado.Financeiro
{
    public class BoletoRetornoGaleraMap : EntityTypeConfiguration<BoletoRetornoGaleraPoco>
    {
        public BoletoRetornoGaleraMap()
        {
            // Primary Key
            HasKey(t => t.Codigo);

            //// Table & Column Mappings
            ToTable("sf_boleto");
            Property(t => t.Codigo).HasColumnName("codigo");
            Property(t => t.TipoPessoa).HasColumnName("tp_pessoa");
            Property(t => t.CodigoPessoa).HasColumnName("cd_pessoa");
            Property(t => t.Registro).HasColumnName("registro");
            Property(t => t.Nome).HasColumnName("nome");
            Property(t => t.TipoDocumento).HasColumnName("tp_documento");
            Property(t => t.NumeroDocumento).HasColumnName("num_documento");
            Property(t => t.NossoNumero).HasColumnName("nosso_numero");
            Property(t => t.ValorDocumento).HasColumnName("valor_documento");
            Property(t => t.DataPagamento).HasColumnName("data_pagamento");
            Property(t => t.ValorPago).HasColumnName("valor_pago");
            Property(t => t.DataCredito).HasColumnName("data_credito");
            Property(t => t.SeParticao).HasColumnName("se_particao");
            Property(t => t.OkParticao).HasColumnName("ok_particao");
            Property(t => t.Cau).HasColumnName("cau");
            Property(t => t.TipoConvenio).HasColumnName("tp_convenio");
            Property(t => t.Titulo).HasColumnName("titulo");
            Property(t => t.CapitalSocial).HasColumnName("capital_social");
            Property(t => t.FaixaNivel).HasColumnName("faixa_nivel");
            Property(t => t.NumeroRetorno).HasColumnName("num_retorno");
            Property(t => t.DataCadastro).HasColumnName("data_cadastro");
        }
    }
}
