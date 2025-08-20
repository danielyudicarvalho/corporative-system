namespace Domain.Logic.Factories.Cadastro
{
    using Commons.Util;
    using Entities.Cadastro;
    using Interfaces.Factories.Cadastro;
    using ConstantTypes;
    using ConstantTypes.Cadastro;

    public class RestricaoFactory : IRestricaoFactory
    {
        private Restricao _restricao;

        public Restricao RestricaoAtivaDeAnuidade
        {
            get
            {
                MontarRestricaoBasica();
                _restricao.Tipos.Add(new Valor {ValorID  = ETipoRestricao.Decisão_Judicial________Impede_cobrança_Anuidade.ToInt32()});
                return _restricao;
            }
        }

        private void MontarRestricaoBasica()
        {
            _restricao = new Restricao { PessoaID = 1, SituacaoValorID = ESituacaoRestricao.ATIVO };
        }
    }
}