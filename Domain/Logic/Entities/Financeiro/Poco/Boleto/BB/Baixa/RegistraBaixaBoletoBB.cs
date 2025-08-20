namespace Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Baixa
{
    public class RegistraBaixaBoletoBB 
    {
        public RegistraBaixaBoletoBB() { }

        public RegistraBaixaBoletoBB(int convenio)
        {
            numeroConvenio = convenio;
        }

        public int numeroConvenio { get; set; }
     
    }
}
