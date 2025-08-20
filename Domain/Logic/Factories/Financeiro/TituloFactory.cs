using System;
using System.Linq;
using Domain.Logic.ConstantTypes.Financeiro;
using Domain.Logic.Entities.Cadastro;
using Domain.Logic.Entities.Financeiro;
using Domain.Logic.Interfaces.Factories.Financeiro;

namespace Domain.Logic.Factories.Financeiro
{
    public class TituloFactory : ITituloFactory
    {
        private readonly IBoletoFactory _boletoFactory;
        private Titulo _titulo;

        public TituloFactory()
        {
            _boletoFactory = new BoletoFactory();
        }

        public Titulo GerarTituloAtivo(ETipoCriterioCobranca tipoCriterioCobranca)
        {
            MontarTitulo(tipoCriterioCobranca);

            var boleto = _boletoFactory.BoletoComNossoNumero;
            var guia = boleto.Guias.First();
            guia.Boleto = boleto;
            _titulo.AdicionarGuia(guia);

            return _titulo;
        }

        private void MontarTitulo(ETipoCriterioCobranca tipoCriterioCobranca)
        {
            _titulo = new Titulo(ETipoTitulo.À_Receber, tipoCriterioCobranca, 3, 100, DateTime.Now.AddDays(10), 3)
            {
                TituloID = 1,
                Pessoa = new Pessoa { CpfCnpj = "13082608736", Nome = "Teste", PessoaID = 3 }
            };
        }

    }
}
