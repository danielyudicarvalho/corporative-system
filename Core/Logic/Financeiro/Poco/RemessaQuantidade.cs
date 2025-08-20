namespace Core.Logic.Financeiro.Poco
{
    using System;
    public class RemessaQuantidade
    {
        public string GrupoParticionamento { get; set; }
        public int CodigoCedente { get; set; }
        public int Quantidade { get; set; }
        public decimal? Valor { get; set; }

        public DateTime? DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }

        public string Mensagem => $"Foram encontrados {Quantidade} boletos no valor total de R$ {Valor} reais, para o grupo de particionamento {GrupoParticionamento}";
    }
}
