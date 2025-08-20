namespace Domain.Logic.Entities.Financeiro
{
    using Autenticacao;
    using Cadastro.Arquivo;
    using System;
    using System.Collections.Generic;

    public class Remessa
    {
        public Remessa()
        {
            Boletos = new List<Boleto.Boleto>();
        }

        public int RemessaID { get; set; }
        public string NumeroRemessa { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int GrupoParticionamentoID { get; set; }
        public int QuantidadeBoleto { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual GrupoParticionamento GrupoParticionamento { get; set; }
        public virtual Usuario Usuario { get; set; }

        public virtual ICollection<Boleto.Boleto> Boletos { get; set; }

        //Não mapeado
        public Anexo Anexo { get; set; }
        public int Numero { get; set; }
        public DateTime? DataFim { get; set; }
        public bool BoletosParaImpressaoCaixa { get; set; }
    }
}