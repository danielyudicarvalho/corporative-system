namespace Business.Logic.Galera.Financeiro
{
    using System;
    using System.Linq;
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Galera.Financeiro;
    using Repository.Logic.Modules.Galera.Financeiro;
    using Repository.Logic.Modules.IGalera.IFinanceiro;

    namespace Business.Logic.Galera.Financeiro
    {
        public class BoletoGaleraBusiness : BaseBusiness<BoletoGaleraPoco>
        {
            protected readonly IBoletoGaleraRepository repository;

            public BoletoGaleraBusiness()
            {
                repository = new BoletoGaleraRepository();
            }

            public BoletoGaleraPoco Obter(int numero)
            {
                return repository.Obter(x => x.Numero == numero);
            }

            public IQueryable<BoletoGaleraPoco> ObterTodos()
            {
                return repository.ObterTodos();
            }

            public override void ConsultarPaginacao()
            {
                throw new NotImplementedException();
            }

            protected override int ContarPaginacao()
            {
                throw new NotImplementedException();
            }

            protected override bool EstadoValido()
            {
                throw new NotImplementedException();
            }

            protected override void PrepararParametrosDaConsulta()
            {
                throw new NotImplementedException();
            }

            public IQueryable<BoletoGaleraPoco> ObterTodosParcelamento(string cpfCnpj, string exercicio, ETipoEmissaoBoletoGalera tipoEmissaoBoleto)
            {
                string tipoServico = ((int)tipoEmissaoBoleto).ToString();
                return repository.ObterSomente(b => b.TipoEmissao == tipoServico
                    && b.Cpf == cpfCnpj
                    && (b.Anuidade1 == exercicio || b.Anuidade2 == exercicio || b.Anuidade3 == exercicio || b.Anuidade4 == exercicio || b.Anuidade5 == exercicio));
            }

            public IQueryable<BoletoGaleraPoco> ObterTodosAnuidadesEmAberto(string cpfCnpj, ETipoEmissaoBoletoGalera tipoEmissaoBoleto)
            {
                string tipoServico = ((int)tipoEmissaoBoleto).ToString();
                return repository.ObterSomente(b => b.TipoEmissao == tipoServico
                    && b.Cpf == cpfCnpj && b.Valor > 0
                    && (b.Baixado == null || b.Baixado == DateTime.MinValue.Date)
                    && (!string.IsNullOrEmpty(b.Anuidade1) || !string.IsNullOrEmpty(b.Anuidade2) || !string.IsNullOrEmpty(b.Anuidade3) || !string.IsNullOrEmpty(b.Anuidade4) || !string.IsNullOrEmpty(b.Anuidade5)));
            }

            public IQueryable<BoletoGaleraPoco> ObterTodosParcelamentoEmAbertoCargaAnuidade()
            {
                var tiposServicos = new[] { ETipoEmissaoBoletoGalera.EMPRESA.ToString(), ETipoEmissaoBoletoGalera.PROFISSIONAL.ToString() };

                return repository.ObterSomente(b => tiposServicos.Contains(b.TipoEmissao)
                    && b.Valor > 0
                    && (!b.Baixado.HasValue || b.Baixado == DateTime.MinValue.Date)
                    && (!string.IsNullOrEmpty(b.Anuidade1) || !string.IsNullOrEmpty(b.Anuidade2) || !string.IsNullOrEmpty(b.Anuidade3) || !string.IsNullOrEmpty(b.Anuidade4) || !string.IsNullOrEmpty(b.Anuidade5))
                    && (b.Anuidade1 == "2015" || b.Anuidade2 == "2015" || b.Anuidade3 == "2015" || b.Anuidade4 == "2015" || b.Anuidade5 == "2015")
                    || b.Anuidade1 == "2016" || b.Anuidade2 == "2016" || b.Anuidade3 == "2016" || b.Anuidade4 == "2016" || b.Anuidade5 == "2016"
                    || b.Anuidade1 == "2017" || b.Anuidade2 == "2017" || b.Anuidade3 == "2017" || b.Anuidade4 == "2017" || b.Anuidade5 == "2017");
            }
        }
    }
}
