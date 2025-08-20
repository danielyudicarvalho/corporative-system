namespace Domain.Logic.Entities.Financeiro.Poco
{
    using ConstantTypes.Autenticacao;

    public class BoletoRetornoCaixa
    {
        public int BoletoID { get; set; }
        public ECodigoTransmissaoBoletoCaixa CodigoTransmissaoBoletoCaixa { get; set; }
        public EOperacao OperacaoTransmissaoBoletoCaixa { get; set; }
        public string Mensagem { get; set; }
    }

    public enum ECodigoTransmissaoBoletoCaixa
    {
        Registro_Efetuado = 0,
        Registro_Não_Efetuado_Informações_Inválidas = 1,
        Sistema_Indisponível = 2
    }
}