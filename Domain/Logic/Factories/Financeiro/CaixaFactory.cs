namespace Domain.Logic.Factories.Financeiro
{
    using ConstantTypes.Financeiro;
    using Entities.Financeiro;
    using Interfaces.Factories.Financeiro;

    public class CaixaFactory : ICaixaFactory
    {
        private Caixa _caixa;

        public Caixa CaixaBoleto
        {
            get
            {
                MontaCaixaBaisco();
                _caixa.ContaBancaria.CarteiraCobrancaValorID = ECarteiraCobranca.RG;
                return _caixa;
            }
        }

        private void MontaCaixaBaisco()
        {
            _caixa = new Caixa { ContaBancariaID = 1, ContaBancaria = new ContaBancaria { ContaBancariaID = 1 } };
        }
    }
}