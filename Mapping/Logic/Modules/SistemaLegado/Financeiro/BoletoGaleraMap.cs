using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Galera.Financeiro;

namespace Mapping.Logic.Modules.SistemaLegado.Financeiro
{
    public class BoletoGaleraMap : EntityTypeConfiguration<BoletoGaleraPoco>
    {
        public BoletoGaleraMap()
        {
            // Primary Key
            HasKey(t => t.Numero);

            //// Table & Column Mappings
            ToTable("boletos");
            Property(t => t.Numero).HasColumnName("numero");
            Property(t => t.TipoEmissao).HasColumnName("tipoemissao");
            Property(t => t.Registro).HasColumnName("registro");
            Property(t => t.Cpf).HasColumnName("cpf");
            Property(t => t.Emissao).HasColumnName("emissao");
            Property(t => t.Vencimento).HasColumnName("vencimento");
            Property(t => t.Servico).HasColumnName("servico");
            Property(t => t.Valor).HasColumnName("valor");
            Property(t => t.Valor1).HasColumnName("valor1");
            Property(t => t.Valor2).HasColumnName("valor2");
            Property(t => t.Valor3).HasColumnName("valor3");
            Property(t => t.Valor4).HasColumnName("valor4");
            Property(t => t.CodigoRegistro).HasColumnName("codreg");
            Property(t => t.Anuidade1).HasColumnName("anu_1");
            Property(t => t.Anuidade2).HasColumnName("anu_2");
            Property(t => t.Anuidade3).HasColumnName("anu_3");
            Property(t => t.Anuidade4).HasColumnName("anu_4");
            Property(t => t.Anuidade5).HasColumnName("anu_5");
            Property(t => t.DataPagamento).HasColumnName("data_pagamento");
            Property(t => t.ValorPago).HasColumnName("valor_pago");
            Property(t => t.Baixado).HasColumnName("baixado");
            Property(t => t.Parcela).HasColumnName("parcela");
            Property(t => t.NossoNumero).HasColumnName("nosso_numero");
            Property(t => t.NumeroRetorno).HasColumnName("nretorno");

            Ignore(t => t.Retorno);

            //Property(t => t.TipoConvenio).HasColumnName("tp_convenio");
            //Property(t => t.Sacado).HasColumnName("sacado");
            //Property(t => t.Banco).HasColumnName("banco");
            //Property(t => t.Servico1).HasColumnName("servico1");
            //Property(t => t.Servico2).HasColumnName("servico2");
            //Property(t => t.Servico3).HasColumnName("servico3");
            //Property(t => t.Servico4).HasColumnName("servico4");
            //Property(t => t.NumeroRetorno).HasColumnName("nretorno");
            //Property(t => t.User).HasColumnName("user");
            //Property(t => t.InstrucoesLinha1).HasColumnName("instrucoes_linha1");
            //Property(t => t.InstrucoesLinha2).HasColumnName("instrucoes_linha2");
            //Property(t => t.InstrucoesLinha3).HasColumnName("instrucoes_linha3");
            //Property(t => t.InstrucoesLinha4).HasColumnName("instrucoes_linha4");
            //Property(t => t.InstrucoesLinha5).HasColumnName("instrucoes_linha5");
            //Property(t => t.Regulariza).HasColumnName("regulariza");
            //Property(t => t.NumeroDocumento).HasColumnName("nrdoc");
            //Property(t => t.GeradoEm).HasColumnName("geradoem");
            //Property(t => t.DataEmissaoUsuario).HasColumnName("usuarioemitiu");
            //Property(t => t.Termonr).HasColumnName("termonr");
            //Property(t => t.CodigoBarras).HasColumnName("codigo_barras");
            //Property(t => t.LinhaDigitavel).HasColumnName("linha_digitavel");
            //Property(t => t.Endereco).HasColumnName("endereco");
            //Property(t => t.Complemento).HasColumnName("complemento");
            //Property(t => t.Bairro).HasColumnName("bairro");
            //Property(t => t.Cep).HasColumnName("cep");
            //Property(t => t.CodigoCidade).HasColumnName("codcidade");
            //Property(t => t.DataCadastro).HasColumnName("data_cadastro");
        }
    }
}
