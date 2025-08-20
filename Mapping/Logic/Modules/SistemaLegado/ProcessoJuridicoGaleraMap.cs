namespace Mapping.Logic.Modules.SistemaLegado
{
    using Domain.Logic.Entities.Galera;
    using System.Data.Entity.ModelConfiguration;

    public class ProcessoJuridicoGaleraMap : EntityTypeConfiguration<ProcessoJuridicoGaleraPoco>
    {
        public ProcessoJuridicoGaleraMap()
        {
            // Primary Key
            this.HasKey(t => t.Codigo);

            //// Table & Column Mappings
            this.ToTable("jur_processo");
            this.Property(t => t.Codigo).HasColumnName("codigo");
            this.Property(t => t.Numero).HasColumnName("numero"); //varchar(20) NOT NULL,
            this.Property(t => t.TipoPessoa).HasColumnName("tipopessoa"); //char(1) NOT NULL,
            this.Property(t => t.Nome).HasColumnName("nome"); //varchar(60) NOT NULL,
            this.Property(t => t.CpfCnpj).HasColumnName("co_resp"); //varchar(14) NOT NULL,
            this.Property(t => t.Natureza).HasColumnName("natureza"); //char(1) NOT NULL,
            this.Property(t => t.CodigoCrea).HasColumnName("codcrea"); //int(10) unsigned NOT NULL,
            this.Property(t => t.Registro).HasColumnName("registro"); //varchar(15) NOT NULL,
            this.Property(t => t.Cau).HasColumnName("cau"); //char(1) NOT NULL default '0',
            this.Property(t => t.Endereco).HasColumnName("endereco"); //varchar(80) NOT NULL,
            this.Property(t => t.Cidade).HasColumnName("cidade"); //varchar(30) NOT NULL,
            this.Property(t => t.Uf).HasColumnName("uf"); //char(2) NOT NULL,
            this.Property(t => t.Cep).HasColumnName("cep"); //varchar(8) NOT NULL,
            this.Property(t => t.DataInfracao).HasColumnName("data_infracao"); //date NOT NULL,
            this.Property(t => t.DataTermoInicial).HasColumnName("data_termoinicial"); //date NOT NULL,
            this.Property(t => t.DataEntradaJuridico).HasColumnName("data_entjuridico"); //date NOT NULL,
            this.Property(t => t.DataExpedicao).HasColumnName("data_expedicao"); //date NOT NULL,
            this.Property(t => t.DataVencimento).HasColumnName("data_vencimento"); //date NOT NULL,
            this.Property(t => t.DataPagamento).HasColumnName("data_pagamento"); //date NOT NULL,
            this.Property(t => t.DataCancelamento).HasColumnName("data_cancelamento"); //date NOT NULL,
            this.Property(t => t.DataPrescricao).HasColumnName("data_prescricao"); //date NOT NULL COMMENT 'Data da Prescricao Prevista',
            this.Property(t => t.DescricaoInfracao).HasColumnName("desc_infracao"); //varchar(30) NOT NULL,
            this.Property(t => t.Alinea).HasColumnName("alinea"); //char(1) NOT NULL,
            this.Property(t => t.Artigo).HasColumnName("artigo"); //char(3) NOT NULL,
            this.Property(t => t.Lei).HasColumnName("lei"); //varchar(15) NOT NULL,
            this.Property(t => t.Outra).HasColumnName("outra"); //varchar(60) NOT NULL,
            this.Property(t => t.Defesa).HasColumnName("defesa"); //char(1) NOT NULL,
            this.Property(t => t.AlineaMulta).HasColumnName("alinea_multa"); //char(1) NOT NULL,
            this.Property(t => t.Grau).HasColumnName("grau"); //char(1) NOT NULL,
            this.Property(t => t.ValorMulta).HasColumnName("valor_multa"); //decimal(10,2) NOT NULL,
            this.Property(t => t.NumeroNais).HasColumnName("num_nais"); //tinyint(4) unsigned NOT NULL,
            this.Property(t => t.NumeroMeses).HasColumnName("num_meses"); //tinyint(4) unsigned NOT NULL,
            this.Property(t => t.MultaPercm).HasColumnName("mul_percm"); //tinyint(2) NOT NULL,
            this.Property(t => t.Indice).HasColumnName("indice"); //tinyint(3) unsigned NOT NULL default '0',
            this.Property(t => t.Honorarios).HasColumnName("honorarios"); //tinyint(3) unsigned NOT NULL default '0',
            this.Property(t => t.Anuidade1).HasColumnName("anuidade1"); //varchar(4) NOT NULL default '',
            this.Property(t => t.Valor1).HasColumnName("valor1"); //decimal(10,2) NOT NULL default '0.00',
            this.Property(t => t.Meses1).HasColumnName("meses1"); //tinyint(4) unsigned NOT NULL,
            this.Property(t => t.Percentual1).HasColumnName("perc_1"); //tinyint(2) unsigned NOT NULL,
            this.Property(t => t.Multa1).HasColumnName("multa_1"); //tinyint(2) unsigned NOT NULL,
            this.Property(t => t.ValorTotalAnuidade1).HasColumnName("valortotal_anui1"); //decimal(10,2) NOT NULL default '0.00',
            this.Property(t => t.DataTermoInicial1).HasColumnName("data_termoinicial1"); //date NOT NULL default '0000-00-00',
            this.Property(t => t.Anuidade2).HasColumnName("anuidade2"); //varchar(4) NOT NULL,
            this.Property(t => t.Valor2).HasColumnName("valor2"); //decimal(10,2) NOT NULL default '0.00',
            this.Property(t => t.Meses2).HasColumnName("meses2"); //tinyint(4) unsigned NOT NULL,
            this.Property(t => t.Percentual2).HasColumnName("perc_2"); //tinyint(2) unsigned NOT NULL,
            this.Property(t => t.Multa2).HasColumnName("multa_2"); //tinyint(2) unsigned NOT NULL,
            this.Property(t => t.ValorTotalAnuidade2).HasColumnName("valortotal_anui2"); //decimal(10,2) NOT NULL default '0.00',
            this.Property(t => t.DataTermoInicial2).HasColumnName("data_termoinicial2"); //date NOT NULL default '0000-00-00',
            this.Property(t => t.SituacaoID).HasColumnName("situacao"); //tinyint(3) unsigned NOT NULL,
            this.Property(t => t.Cadin).HasColumnName("cadin"); //char(1) NOT NULL default '0',
            this.Property(t => t.Arquivo).HasColumnName("arquivo"); //tinyint(3) unsigned NOT NULL,
            this.Property(t => t.Camara).HasColumnName("camara"); //tinyint(3) unsigned NOT NULL,
            this.Property(t => t.Observacao).HasColumnName("observacao"); //text NOT NULL,
            this.Property(t => t.Valor).HasColumnName("valor"); //decimal(10,2) NOT NULL,
            this.Property(t => t.val_mul).HasColumnName("val_mul"); //decimal(10,2) NOT NULL,
            this.Property(t => t.Descricao).HasColumnName("descricao"); //text NOT NULL,
            this.Property(t => t.Carta).HasColumnName("carta"); //char(1) NOT NULL default '0',
            this.Property(t => t.DataEmissao).HasColumnName("data_emissao"); //date NOT NULL,
            this.Property(t => t.Certidao).HasColumnName("certidao"); //char(1) NOT NULL default '0',
            this.Property(t => t.UltimaAtualizacao).HasColumnName("ultatualizacao"); //date NOT NULL,
            this.Property(t => t.DataCadastro).HasColumnName("data_cadastro"); //date NOT NULL,
            this.Property(t => t.Flag).HasColumnName("flag"); //char(1) NOT NULL


            //RelationsShips
            this.HasRequired(t => t.Situacao).WithMany(t => t.ProcessosJuridico).HasForeignKey(t => t.SituacaoID);
        }
    }
}
