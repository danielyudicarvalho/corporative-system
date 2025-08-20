namespace eCreaServico.Service.Confea.Anuidade
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Application.Interfaces.Modules.Financeiro;
    using Application.Interfaces.Modules.Financeiro.Anuidade.Empresa;
    using Application.Interfaces.Modules.Financeiro.Anuidade.Profissional;
    using Commons.Log;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro.Anuidade.Profissional;
    using eCreaServico.Service.Confea.Anuidade.Interface;
    using SimpleInjector;
    using SimpleInjector.Lifestyles;

    public class AnuidadeEmpresaProfissionalService : IAnuidadeEmpresaProfissionalService
    {
        private readonly Container _container;
        private readonly int[] _exercicios = { DateTime.Now.Year - 2, DateTime.Now.Year - 1, DateTime.Now.Year };
        private readonly UsuarioLogado usuarioLogado = new UsuarioLogado { UsuarioID = 1, Nome = "Sistema" };

        public AnuidadeEmpresaProfissionalService(Container container)
        {
            _container = container;
        }

        public void AtualizarParcelasAnuidade()
        {
            using (ThreadScopedLifestyle.BeginScope(_container))
            {
                var logger = _container.GetInstance<ILogger>();
                var anuidadeProfissionalApp = _container.GetInstance<IAnuidadeProfissionalApplication>();
                var anuidadeEmpresaApp = _container.GetInstance<IAnuidadeEmpresaApplication>();
                var anuidadeProfissionalService = _container.GetInstance<IAnuidadeProfissionalService>();
                anuidadeProfissionalService.UsuarioLogado = new UsuarioLogado { UsuarioID = 1, Nome = "SISTEMA" };

                AtualizarParcelasAnuidadeProfissional(anuidadeProfissionalApp, logger);
                AtualizarParcelasAnuidadeEmpresa(anuidadeEmpresaApp, logger);
            }
        }

        public void InserirAnuidades()
        {
            using (ThreadScopedLifestyle.BeginScope(_container))
            {
                var tituloApp = _container.GetInstance<ITituloApplication>();
                var anuidadeProfissionalApp = _container.GetInstance<IAnuidadeProfissionalApplication>();
                var anuidadeEmpresaApp = _container.GetInstance<IAnuidadeEmpresaApplication>();
                var logger = _container.GetInstance<ILogger>();

                InserirAnuidadesProfissional(tituloApp, anuidadeProfissionalApp, logger);
                InserirAnuidadesEmpresa(tituloApp, anuidadeEmpresaApp, logger);
            }
        }

        public bool InserirAnuidadeQuitadaRecebidaDoConfea(List<AnuidadeProfissional> anuidadesDoConfea, ProfissionalSistema profissionalSistema)
        {
            using (ThreadScopedLifestyle.BeginScope(_container))
            {
                var anuidadeProfissionalService = _container.GetInstance<IAnuidadeProfissionalService>();

                return anuidadeProfissionalService.InserirAnuidadeQuitadaRecebidaDoConfea(anuidadesDoConfea, profissionalSistema, usuarioLogado);
            }
        }

        private void InserirAnuidadesEmpresa(ITituloApplication tituloApp, IAnuidadeEmpresaApplication anuidadeEmpresaApp, ILogger logger)
        {
            foreach (var titulo in tituloApp.ObterAnuidadesQueNaoEstaoinclusasNaTabelaAnuidadeEmpresa(_exercicios).ToList())
            {
                try
                {
                    anuidadeEmpresaApp.InserirPorTitulo(titulo, new AnuidadeEmpresa().ObterTipoAnuidadeValorID(titulo), usuarioLogado);
                }
                catch (Exception ex)
                {
                    EscreverLogInseririAnuidade(titulo, ex, logger);
                }
            }

            foreach (var titulo in tituloApp.ObterAnuidadesDeRenegociacaoQueNaoEstaoinclusasNaTabelaAnuidadeEmpresa(_exercicios).ToList())
            {
                try
                {
                    anuidadeEmpresaApp.InserirPorTitulo(titulo, new AnuidadeEmpresa().ObterTipoAnuidadeValorID(titulo), usuarioLogado);
                }
                catch (Exception ex)
                {
                    EscreverLogInseririAnuidade(titulo, ex, logger);
                }
            }
        }
        private void InserirAnuidadesProfissional(ITituloApplication tituloApp, IAnuidadeProfissionalApplication anuidadeProfissionalApp, ILogger logger)
        {
            foreach (var titulo in tituloApp.ObterAnuidadesQueNaoEstaoinclusasNaTabelaAnuidadeProfissional(_exercicios).ToList())
            {
                try
                {
                    anuidadeProfissionalApp.InserirPorTitulo(titulo, new AnuidadeProfissional().ObterTipoAnuidadeValorID(titulo), usuarioLogado);
                }
                catch (Exception ex)
                {
                    EscreverLogInseririAnuidade(titulo, ex, logger);
                }
            }

            foreach (var titulo in tituloApp.ObterAnuidadesDeRenegociacaoQueNaoEstaoinclusasNaTabelaAnuidadeProfissional(_exercicios).ToList())
            {
                try
                {
                    anuidadeProfissionalApp.InserirPorTitulo(titulo, new AnuidadeProfissional().ObterTipoAnuidadeValorID(titulo), usuarioLogado);
                }
                catch (Exception ex)
                {
                    EscreverLogInseririAnuidade(titulo, ex, logger);
                }
            }
        }
        private void AtualizarParcelasAnuidadeEmpresa(IAnuidadeEmpresaApplication anuidadeEmpresaApp, ILogger logger)
        {
            foreach (var anuidadeEmpresaParcela in anuidadeEmpresaApp.ObterParcelasCujoBoletoTenhaSidoSubstituidoOuCancelado().ToList())
            {
                try
                {
                    anuidadeEmpresaApp.AtualizarParaNovoBoleto(anuidadeEmpresaParcela, usuarioLogado);
                }
                catch (Exception ex)
                {
                    EscreverLogParcela(anuidadeEmpresaParcela, ex, logger);
                }
            }

            foreach (var anuidadeEmpresaParcela in anuidadeEmpresaApp.ObterParcelasSemDataDePagamentoQueJaForamBaixadas().ToList())
            {
                try
                {
                    anuidadeEmpresaApp.AtualizarAnuidadeParcelaBaixadaAutomatica(anuidadeEmpresaParcela, usuarioLogado);
                }
                catch (Exception ex)
                {
                    EscreverLogParcela(anuidadeEmpresaParcela, ex, logger);
                }
            }
        }
        private void AtualizarParcelasAnuidadeProfissional(IAnuidadeProfissionalApplication anuidadeProfissionalApp, ILogger logger)
        {
            foreach (var anuidadeProfissionalParcela in anuidadeProfissionalApp.ObterParcelasCujoBoletoTenhaSidoSubstituidoOuCancelado().ToList())
            {
                try
                {
                    anuidadeProfissionalApp.AtualizarParaNovoBoleto(anuidadeProfissionalParcela, usuarioLogado);
                }
                catch (Exception ex)
                {
                    EscreverLogParcela(anuidadeProfissionalParcela, ex, logger);
                }
            }

            foreach (var anuidadeProfissionalParcela in anuidadeProfissionalApp.ObterParcelasSemDataDePagamentoQueJaForamBaixadas().ToList().OrderBy(ap => ap.AnuidadeProfissionalParcelaID))
            {
                try
                {
                    anuidadeProfissionalApp.AtualizarAnuidadeParcelaBaixadaAutomatica(anuidadeProfissionalParcela, usuarioLogado);
                }
                catch (Exception ex)
                {
                    EscreverLogParcela(anuidadeProfissionalParcela, ex, logger);
                }
            }
        }
        private void EscreverLogParcela(AnuidadeProfissionalParcela anuidadeProfissionalParcela, Exception ex, ILogger logger)
        {
            logger.Error($"Não foi possível atualizar a parcela n° {anuidadeProfissionalParcela.NumeroParcela} do ano {anuidadeProfissionalParcela.AnuidadeProfissional.Ano} do profissional {anuidadeProfissionalParcela.AnuidadeProfissional.ProfissionalSistema.Nome}, Erro: {ex.InnerException?.Message ?? ex.Message}!");
        }
        private void EscreverLogParcela(AnuidadeEmpresaParcela anuidadeEmpresaParcela, Exception ex, ILogger logger)
        {
            logger.Error($"Não foi possível atualizar a parcela n° {anuidadeEmpresaParcela.NumeroParcela} do ano {anuidadeEmpresaParcela.AnuidadeEmpresa.Ano} da empresa {anuidadeEmpresaParcela.AnuidadeEmpresa.EmpresaSistema.Nome}, Erro: {ex.InnerException?.Message ?? ex.Message}!");
        }
        private void EscreverLogInseririAnuidade(Titulo titulo, Exception ex, ILogger logger)
        {
            logger.Error($"Não foi possível inserir a anuidade da pessoa {titulo.Pessoa.Nome}, Erro: {ex.InnerException?.Message ?? ex.Message}!");
        }
    }
}