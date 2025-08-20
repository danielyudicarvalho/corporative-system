namespace Domain.Logic.Entities.Anuidade
{
    using System;
    using static System.DateTime;

    public class AnuidadeProfissionalLogTransmissaoConfea
    {
        public AnuidadeProfissionalLogTransmissaoConfea() { }

        public AnuidadeProfissionalLogTransmissaoConfea(AnuidadeProfissional anuidade, string mensagem, bool foiTransmitida)
        {
            Anuidade = anuidade;
            Data = Now;
            Mensagem = mensagem;
            FoiTransmitida = foiTransmitida;
        }

        public AnuidadeProfissionalLogTransmissaoConfea(AnuidadeProfissionalParcela parcela, string mensagem, bool foiTransmitida)
        {
            Parcela = parcela;
            Data = Now;
            Mensagem = mensagem;
            FoiTransmitida = foiTransmitida;
        }

        public int AnuidadeProfissionalLogTransmissaoConfeaID { get; set; }
        public int? AnuidadeProfissionalID { get; set; }
        public int? AnuidadeProfissionalParcelaID { get; set; }
        public DateTime Data { get; set; }
        public string Mensagem { get; set; }
        public bool FoiTransmitida { get; set; }

        public virtual AnuidadeProfissional Anuidade { get; set; }
        public virtual AnuidadeProfissionalParcela Parcela { get; set; }
    }
}