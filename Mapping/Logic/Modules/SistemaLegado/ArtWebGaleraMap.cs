namespace Mapping.Logic.Modules.SistemaLegado
{
    using Domain.Logic.Entities.Galera;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ArtWebGaleraMap : EntityTypeConfiguration<ArtWebGaleraPoco>
    {
        public ArtWebGaleraMap()
        {
            // Primary Key
            this.HasKey(t => t.ArtID);

            //// Table & Column Mappings
            this.ToTable("artweb");
            this.Property(t => t.ArtID).HasColumnName("codigo");
            this.Property(t => t.NumeroArt).HasColumnName("numart");
            this.Property(t => t.Registro).HasColumnName("registro");
            this.Property(t => t.Visto).HasColumnName("visto");
            this.Property(t => t.Nome).HasColumnName("nome");
            this.Property(t => t.Titulo).HasColumnName("titulo");
            this.Property(t => t.CpfCnpjProfissional).HasColumnName("cpf");
            this.Property(t => t.Endereco).HasColumnName("endereco");
            this.Property(t => t.Bairro).HasColumnName("bairro");
            this.Property(t => t.Cidade).HasColumnName("cidade");
            this.Property(t => t.Cep).HasColumnName("cep");
            this.Property(t => t.Fone).HasColumnName("fone");
            this.Property(t => t.Empresa).HasColumnName("empresa");
            this.Property(t => t.CnpjEmpresa).HasColumnName("cnpj");
            this.Property(t => t.Contratante).HasColumnName("contratante");
            this.Property(t => t.CpfCnpjContratante).HasColumnName("cpfcnpj_cont");
            this.Property(t => t.EnderecoContratante).HasColumnName("end_cont");
            this.Property(t => t.BairroContratante).HasColumnName("bairro_cont");
            this.Property(t => t.CidadeContratante).HasColumnName("cid_cont");
            this.Property(t => t.CepContratante).HasColumnName("cep_cont");
            this.Property(t => t.FoneContratante).HasColumnName("fone_cont");
            this.Property(t => t.Proprietario).HasColumnName("proprietario");
            this.Property(t => t.CpfCnpjProprietario).HasColumnName("cpfcnpj_prop");
            this.Property(t => t.EnderecoObra).HasColumnName("end_obra");
            this.Property(t => t.BairroObra).HasColumnName("bairro_obra");
            this.Property(t => t.CidadeObra).HasColumnName("cid_obra");
            this.Property(t => t.CepObra).HasColumnName("cep_obra");
            this.Property(t => t.FoneObra).HasColumnName("fone_obra");
            this.Property(t => t.TipoArt).HasColumnName("tipoart").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            this.Property(t => t.Taxa).HasColumnName("taxa");
            this.Property(t => t.CidadeArt).HasColumnName("cid_art");
            this.Property(t => t.DataEmissao).HasColumnName("data_emissao");
            this.Property(t => t.Situacao).HasColumnName("situacao");
            this.Property(t => t.DataPagamento).HasColumnName("datapgto");
            this.Property(t => t.ValorPagamento).HasColumnName("valorpgto");

            //this.Property(t => t.CodigoProfissional).HasColumnName("codprof");
            //this.Property(t => t.Uid).HasColumnName("uid");
            //this.Property(t => t.CodigoEmpresa).HasColumnName("codemp");
            //this.Property(t => t.RegistroEmpresa).HasColumnName("regemp");
            //this.Property(t => t.FoneProprietario).HasColumnName("fone_prop");
            //this.Property(t => t.ModeloArt).HasColumnName("modeloart");
            //this.Property(t => t.TipoRegistro).HasColumnName("tiporegistro");
            //this.Property(t => t.Participacao).HasColumnName("participacao");
            //this.Property(t => t.Vinculo).HasColumnName("vinculo");
            //this.Property(t => t.NumeroArtVinculo).HasColumnName("numart_vinc");
            //this.Property(t => t.RegistroVinculo).HasColumnName("registro_vinc");
            //this.Property(t => t.Profissional).HasColumnName("profissional");
            //this.Property(t => t.ValorObraServico).HasColumnName("valor_obraservico");
            //this.Property(t => t.ValorServico).HasColumnName("valor_servico");
            //this.Property(t => t.ValorServicoEdificio).HasColumnName("valor_servico_edif");
            //this.Property(t => t.NumeroBoletins).HasColumnName("num_boletins");
            //this.Property(t => t.Area).HasColumnName("area");
            //this.Property(t => t.AreaCulturas01).HasColumnName("area_culturas01");
            //this.Property(t => t.AreaCulturas02).HasColumnName("area_culturas02");
            //this.Property(t => t.QuantidadeGraos).HasColumnName("qtde_graos");
            //this.Property(t => t.Proj0).HasColumnName("proj0");
            //this.Property(t => t.Proj1).HasColumnName("proj1");
            //this.Property(t => t.Proj2).HasColumnName("proj2");
            //this.Property(t => t.Proj3).HasColumnName("proj3");
            //this.Property(t => t.Proj4).HasColumnName("proj4");
            //this.Property(t => t.Proj5).HasColumnName("proj5");
            //this.Property(t => t.Honorarios).HasColumnName("honorarios");
            //this.Property(t => t.Entidade).HasColumnName("entidade");
            //this.Property(t => t.DataArt).HasColumnName("data_art");
            //this.Property(t => t.DataCadastro).HasColumnName("data_cadastro");
            //this.Property(t => t.Data).HasColumnName("data");
            //this.Property(t => t.DataRegistro).HasColumnName("data_registro");
            //this.Property(t => t.DataProcessamento).HasColumnName("data_processamento");
            //this.Property(t => t.ResumoContrato).HasColumnName("resumo_contrato");
            //this.Property(t => t.NossoNumero).HasColumnName("nosso_numero");
            //this.Property(t => t.CodigoBarras).HasColumnName("codigo_barras");
            //this.Property(t => t.LinhaDigitavel).HasColumnName("linha_digitavel");
            //this.Property(t => t.Codbarras).HasColumnName("codbarras");
            //this.Property(t => t.CodigoBarrasImpressao).HasColumnName("codbarras_imp");
            //this.Property(t => t.NumeroRetorno).HasColumnName("numretorno");
        }
    }
}
