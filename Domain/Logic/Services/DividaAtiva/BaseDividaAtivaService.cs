namespace Domain.Logic.Services.DividaAtiva
{
    using System;
    using Architecture;
    using ConstantTypes.DividaAtiva;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using Interfaces.Repository.Modules.DividaAtiva;
    using Interfaces.Service.Modules.DividaAtiva;

    public class BaseDividaAtivaService : BaseService<DividaAtiva>
    {
        protected readonly IDividaAtivaRepository Repository;
        protected readonly IDividaAtivaMemoriaCalculoService DividaAtivaMemoriaCalculoService;

        public BaseDividaAtivaService(IDividaAtivaRepository repository, IDividaAtivaMemoriaCalculoService dividaAtivaMemoriaCalculoService) : base(repository)
        {
            Repository = repository;
            DividaAtivaMemoriaCalculoService = dividaAtivaMemoriaCalculoService;
        }

        protected DividaAtiva ObterPorID(int dividaAtivaID)
        {
            var dividaAtiva = Repository.ObterPorID(dividaAtivaID);
            if (dividaAtiva != null) return dividaAtiva;

            dividaAtiva = new DividaAtiva();
            dividaAtiva.AdicionarQuebraDeRegra("Não foi possível obter a Dívida Ativa");
            return dividaAtiva;
        }

        protected void GerarEAdicionaMemoriaDeCalculoNaCobranca(UsuarioLogado usuarioLogado, DividaAtiva divida, DividaAtivaCobranca cobranca)
        {
            switch (divida.TipoProcessoValorID)
            {
                case ETipoProcessoDividaAtiva.Anuidade:
                    GerarEAdicionaMemoriaDeCalculoDeAnuidadeNaCobranca(usuarioLogado, divida, cobranca);
                    break;
                case ETipoProcessoDividaAtiva.Auto_de_infração:
                    GerarEAdicionaMemoriaDeCalculoDeAutoInfracaoNaCobranca(usuarioLogado, divida, cobranca);
                    break;
                case ETipoProcessoDividaAtiva.Termo_de_Confissão:
                    GerarEAdicionaMemoriaDeCalculoDeTermoRescindidoNaCobranca(usuarioLogado,divida,cobranca);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void GerarEAdicionaMemoriaDeCalculoDeAnuidadeNaCobranca(UsuarioLogado usuarioLogado, DividaAtiva divida, DividaAtivaCobranca cobranca)
        {
            if (divida.TipoProcessoValorID != ETipoProcessoDividaAtiva.Anuidade) return;

            foreach (var anuidade in divida.AnuidadesAtivas)
            {
                var calculo = DividaAtivaMemoriaCalculoService.GerarMemoriaCalculoProcessoAnuidade(divida, anuidade, usuarioLogado);
                if (!calculo.EhValido)
                {
                    cobranca.EhValido = false;
                    cobranca.AdicionarMensagens(calculo.ObterMensagens());
                    continue;
                }

                cobranca.AdicionarMemoriaDeCalculoAnuidade(anuidade, calculo, usuarioLogado.UsuarioID);
            }

            if (cobranca.EhValido) return;

            divida.EhValido = false;
            divida.AdicionarMensagens(cobranca.ObterMensagens());
        }
        private void GerarEAdicionaMemoriaDeCalculoDeAutoInfracaoNaCobranca(UsuarioLogado usuarioLogado, DividaAtiva divida, DividaAtivaCobranca cobranca)
        {
            if (divida.TipoProcessoValorID != ETipoProcessoDividaAtiva.Auto_de_infração) return;

            var calculo = DividaAtivaMemoriaCalculoService.GerarMemoriaCalculoProcessoAI(divida, usuarioLogado);
            if (!calculo.EhValido)
            {
                divida.EhValido = false;
                divida.AdicionarMensagens(calculo.ObterMensagens());
                return;
            }

            cobranca.AdicionarMemoriaDeCalculoAutoInfracao(divida.DividaAtivaAI, calculo, usuarioLogado.UsuarioID);
            if (cobranca.EhValido) return;

            divida.EhValido = false;
            divida.AdicionarMensagens(cobranca.ObterMensagens());
        }

        private void GerarEAdicionaMemoriaDeCalculoDeTermoRescindidoNaCobranca(UsuarioLogado usuarioLogado, DividaAtiva divida, DividaAtivaCobranca cobranca)
        {
            if (divida.TipoProcessoValorID != ETipoProcessoDividaAtiva.Termo_de_Confissão) return;

            var calculo = DividaAtivaMemoriaCalculoService.GerarMemoriaCalculoTermoRescindido(divida, usuarioLogado);
            if (!calculo.EhValido)
            {
                divida.EhValido = false;
                divida.AdicionarMensagens(calculo.ObterMensagens());
                return;
            }

            cobranca.AdicionarMemoriaDeCalculoTermoRescindido(divida.TermoConfissaoRescindido, calculo, usuarioLogado.UsuarioID);
            if (cobranca.EhValido) return;

            divida.EhValido = false;
            divida.AdicionarMensagens(cobranca.ObterMensagens());
        }
    }
}