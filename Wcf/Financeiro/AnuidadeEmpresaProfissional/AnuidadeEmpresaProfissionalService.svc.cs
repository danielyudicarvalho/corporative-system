namespace Wcf.Financeiro
{
    using Application.Interfaces.Modules.Anuidade;
    using Application.Interfaces.Modules.Anuidade.Empresa;
    using Application.Interfaces.Modules.Anuidade.Profissional;
    using Application.Interfaces.Modules.Autenticacao;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.Interfaces.Modules.Financeiro.TituloFinanceiro;
    using Architecture;
    using Commons.Log;
    using Commons.Util;
    using Confea;
    using Confea.Interface;
    using DataContract.Financeiro;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Interfaces.Service.Modules.Anuidade.Profissional;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using static System.DateTime;

    public partial class AnuidadeEmpresaProfissionalService : ServicoBase, IAnuidadeEmpresaProfissionalService
    {
        private const string TagServico = "AnuidadeEmpresaProfissional";
        private readonly IAnuidadeEmpresaApplication _anuidadeEmpresaApp;
        private readonly IAnuidadeProfissionalApplication _anuidadeProfissionalApp;
        private readonly ITituloFinanceiroApplication _tituloFinanceiroApp;
        private readonly IAnuidadeProfissionalService _anuidadeProfissionalService;
        private readonly IProfissionalSistemaApplication _profissionalSistemaApp;
        private readonly IConsultaAnuidadeConfea _consultaAnuidadeConfea;
        private readonly IUsuarioWbsApplication _usuarioWbsApp;
        private readonly IAtualizarAnuidadeBaixadaPorRetornoOnlineApplication _atualizarAnuidadeBaixadaPorRetornoOnlineApp;
        private readonly int[] _exercicios = { Now.Year - 2, Now.Year - 1, Now.Year };
        public AnuidadeEmpresaProfissionalService(IAnuidadeEmpresaApplication anuidadeEmpresaApp, IAnuidadeProfissionalApplication anuidadeProfissionalApp,
            ITituloFinanceiroApplication tituloApp, IAnuidadeProfissionalService anuidadeProfissionalService, IProfissionalSistemaApplication profissionalSistemaApp,
            IUsuarioWbsApplication usuarioWbsApp, IAtualizarAnuidadeBaixadaPorRetornoOnlineApplication atualizarAnuidadeBaixadaPorRetornoOnlineApp)
        {
            _anuidadeEmpresaApp = anuidadeEmpresaApp;
            _anuidadeProfissionalApp = anuidadeProfissionalApp;
            _tituloFinanceiroApp = tituloApp;
            _anuidadeProfissionalService = anuidadeProfissionalService;
            _profissionalSistemaApp = profissionalSistemaApp;
            _usuarioWbsApp = usuarioWbsApp;
            _atualizarAnuidadeBaixadaPorRetornoOnlineApp = atualizarAnuidadeBaixadaPorRetornoOnlineApp;
            _consultaAnuidadeConfea = new ConsultaAnuidadeConfea();
        }

        public void AtualizarParcelasAnuidade(string chaveAcesso)
        {
            try
            {
                var retornoChaveAcesso = _usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, "AtualizarParcelasAnuidade");
                if (!retornoChaveAcesso.EhValido) return;

                var retorno = new AnuidadeProcessamento();
                AtualizarParcelasAnuidadeProfissional(ref retorno);
                AtualizarParcelasAnuidadeEmpresa(ref retorno);
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
            }
        }

        public void InserirAnuidades(string chaveAcesso)
        {
            try
            {
                var retornoChaveAcesso = _usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, "InserirAnuidades");
                if (!retornoChaveAcesso.EhValido) return;

                var retorno = new AnuidadeProcessamento();
                //InserirAnuidadesProfissional(ref retorno);
                //InserirAnuidadesEmpresa(ref retorno);

            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
            }
        }

        public void InserirAnuidadesConfea(string sysKey, string chaveDeAcessoConfea)
        {
            var retorno = new AnuidadeProcessamento();

            try
            {
                if (!ValidarSysKey(TagServico, sysKey)) return;

                InserirAnuidadesConfea(ref retorno, chaveDeAcessoConfea);

            }
            catch (Exception ex)
            {
                retorno.Mensagem = "Erro ao Inserir Anuidades Confea!";
                retorno.EhValido = false;
                new NLogLogger().Error(ex);
            }
        }

        Task<AnuidadeProcessamento> IAnuidadeEmpresaProfissionalService.InserirAnuidadesConfea(string sysKey, string chaveDeAcessoConfea)
        {
            return InserirAnuidadesConfeaTask(sysKey, chaveDeAcessoConfea);
        }

        private void InserirAnuidadesConfea(ref AnuidadeProcessamento retorno, string chaveDeAcessoConfea)
        {
            var profissionais = _profissionalSistemaApp
                .ObterProfissionaisParaBuscarAnuidadesPagasEmOutrosCreas(0, ELimite.VINTE_POR_PAGINA.ToInt32()).ToList();


            while (profissionais.Any())
            {
                foreach (var profissionalSistema in profissionais)
                {
                    InsereAnuidadeCONFEA(ref retorno, chaveDeAcessoConfea, profissionalSistema);
                }

                profissionais = _profissionalSistemaApp.ObterProfissionaisParaBuscarAnuidadesPagasEmOutrosCreas(profissionais.Max(x => x.PessoaID), ELimite.VINTE_POR_PAGINA.ToInt32()).ToList();

            }
        }

        private Task<AnuidadeProcessamento> InserirAnuidadesConfeaTask(string sysKey, string chaveDeAcessoConfea)
        {
            var retorno = new AnuidadeProcessamento();

            if (!ValidarSysKey(TagServico, sysKey)) return Task.Run( ()=> retorno);

            var profissionais = _profissionalSistemaApp
                .ObterProfissionaisParaBuscarAnuidadesPagasEmOutrosCreas(0, ELimite.VINTE_POR_PAGINA.ToInt32()).ToList();


            while (profissionais.Any())
            {
                foreach (var profissionalSistema in profissionais)
                {
                    InsereAnuidadeCONFEA(ref retorno, chaveDeAcessoConfea, profissionalSistema);
                }

                profissionais = _profissionalSistemaApp.ObterProfissionaisParaBuscarAnuidadesPagasEmOutrosCreas(profissionais.Max(x=>x.PessoaID), ELimite.VINTE_POR_PAGINA.ToInt32()).ToList();

            }

            return Task.Run(() => retorno);
        }

        private void InsereAnuidadeCONFEA(ref AnuidadeProcessamento retorno, string chaveDeAcessoConfea, ProfissionalSistema profissionalSistema)
        {

            try
            {
                var anuidadesDoConfea = _consultaAnuidadeConfea.ConsultaAnuidadeQuitada(chaveDeAcessoConfea, profissionalSistema.RegistroNacionalProfissional);

                var anuidades = anuidadesDoConfea.Anuidades.Where(a => _exercicios.Contains(a.Ano)).Select(
                    a => new AnuidadeProfissional
                    {
                        Ano = a.Ano,
                        ProfissionalSistemaID = profissionalSistema.PessoaID,
                        CodigoCreaPagamento = (EConselhoRegional?)a.CodigoCrea.StrToInt32Null(),
                        SituacaoPagamentoValorID = a.SituacaoPagamentoValorID
                    }).ToList();

                if (!anuidades.Any()) return;

                if (anuidades.All(ac => profissionalSistema.AnuidadesProfissionalValidas.Any(x => x.Ano == ac.Ano && x.QuitouTodasAsParcelas))) return;

                _anuidadeProfissionalService.InserirAnuidadeQuitadaRecebidaDoConfea(anuidades, profissionalSistema, _usuarioLogado);

            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                retorno.Mensagem += $"Não foi possível inserir a(s) anuidade(S) recebida(s) do confea para o profissional {profissionalSistema?.Nome}, Erro: {ex.InnerException?.Message ?? ex.Message}!";
                retorno.EhValido = false;
            }

        }

        private void InserirAnuidadesEmpresa(ref AnuidadeProcessamento anuidade)
        {
            foreach (var titulo in _tituloFinanceiroApp.ObterAnuidadesQueNaoEstaoinclusasNaTabelaAnuidadeEmpresa(_exercicios).ToList())
            {
                try
                {
                    _anuidadeEmpresaApp.InserirPorTitulo(titulo, new AnuidadeEmpresa().ObterTipoAnuidadeValorID(titulo), _usuarioLogado);
                }
                catch (Exception ex)
                {
                    new NLogLogger().Error(ex);
                    anuidade.EhValido = false;
                    anuidade.Mensagem += EscreverLogInseririAnuidade(titulo, ex);
                }
            }

            foreach (var titulo in _tituloFinanceiroApp.ObterAnuidadesDeRenegociacaoQueNaoEstaoinclusasNaTabelaAnuidadeEmpresa(_exercicios).ToList())
            {
                try
                {
                    _anuidadeEmpresaApp.InserirPorTitulo(titulo, new AnuidadeEmpresa().ObterTipoAnuidadeValorID(titulo), _usuarioLogado);
                }
                catch (Exception ex)
                {
                    new NLogLogger().Error(ex);
                    anuidade.EhValido = false;
                    anuidade.Mensagem += EscreverLogInseririAnuidade(titulo, ex);
                }
            }
        }
        private void InserirAnuidadesProfissional(ref AnuidadeProcessamento anuidade)
        {
            foreach (var titulo in _tituloFinanceiroApp.ObterAnuidadesQueNaoEstaoinclusasNaTabelaAnuidadeProfissional(_exercicios).ToList())
            {
                try
                {
                    _anuidadeProfissionalApp.InserirPorTitulo(titulo, new AnuidadeProfissional().ObterTipoAnuidadeValorID(titulo), _usuarioLogado);
                }
                catch (Exception ex)
                {
                    anuidade.EhValido = false;
                    anuidade.Mensagem += EscreverLogInseririAnuidade(titulo, ex);
                    new NLogLogger().Error(ex);
                }
            }

            foreach (var titulo in _tituloFinanceiroApp.ObterAnuidadesDeRenegociacaoQueNaoEstaoinclusasNaTabelaAnuidadeProfissional(_exercicios).ToList())
            {
                try
                {
                    _anuidadeProfissionalApp.InserirPorTitulo(titulo, new AnuidadeProfissional().ObterTipoAnuidadeValorID(titulo), _usuarioLogado);
                }
                catch (Exception ex)
                {
                    anuidade.EhValido = false;
                    anuidade.Mensagem += EscreverLogInseririAnuidade(titulo, ex);
                    new NLogLogger().Error(ex);
                }
            }
        }
        private void AtualizarParcelasAnuidadeEmpresa(ref AnuidadeProcessamento anuidade)
        {
            foreach (var anuidadeEmpresaParcela in _anuidadeEmpresaApp.ObterParcelasCujoBoletoTenhaSidoSubstituidoOuCancelado().ToList())
            {
                try
                {
                    _anuidadeEmpresaApp.AtualizarParaNovoBoleto(anuidadeEmpresaParcela, _usuarioLogado);
                }
                catch (Exception ex)
                {
                    anuidade.EhValido = false;
                    anuidade.Mensagem += EscreverLogParcela(anuidadeEmpresaParcela, ex);
                    new NLogLogger().Error(ex);
                }
            }

            foreach (var anuidadeEmpresaParcela in _anuidadeEmpresaApp.ObterParcelasSemDataDePagamentoQueJaForamBaixadas().ToList())
            {
                try
                {
                    _anuidadeEmpresaApp.AtualizarAnuidadeParcelaBaixadaAutomatica(anuidadeEmpresaParcela, _usuarioLogado);
                }
                catch (Exception ex)
                {
                    anuidade.EhValido = false;
                    anuidade.Mensagem += EscreverLogParcela(anuidadeEmpresaParcela, ex);
                    new NLogLogger().Error(ex);
                }
            }
        }
        private void AtualizarParcelasAnuidadeProfissional(ref AnuidadeProcessamento anuidade)
        {
            foreach (var anuidadeProfissionalParcela in _anuidadeProfissionalApp.ObterParcelasCujoBoletoTenhaSidoSubstituidoOuCancelado().ToList())
            {
                try
                {
                    _anuidadeProfissionalApp.AtualizarParaNovoBoleto(anuidadeProfissionalParcela, _usuarioLogado);
                }
                catch (Exception ex)
                {
                    anuidade.EhValido = false;
                    anuidade.Mensagem += EscreverLogParcela(anuidadeProfissionalParcela, ex);

                    new NLogLogger().Error(ex);
                }
            }

            foreach (var anuidadeProfissionalParcela in _anuidadeProfissionalApp.ObterParcelasSemDataDePagamentoQueJaForamBaixadas().ToList().OrderBy(ap => ap.AnuidadeProfissionalParcelaID))
            {
                try
                {
                    _anuidadeProfissionalApp.AtualizarAnuidadeParcelaBaixadaAutomatica(anuidadeProfissionalParcela, _usuarioLogado);
                }
                catch (Exception ex)
                {
                    anuidade.EhValido = false;
                    anuidade.Mensagem += EscreverLogParcela(anuidadeProfissionalParcela, ex);

                    new NLogLogger().Error(ex);
                }
            }
        }
        private string EscreverLogParcela(AnuidadeProfissionalParcela anuidadeProfissionalParcela, Exception ex)
        {
            return $"Não foi possível atualizar a parcela n° {anuidadeProfissionalParcela.NumeroParcela} do ano {anuidadeProfissionalParcela.AnuidadeProfissional.Ano} do profissional {anuidadeProfissionalParcela.AnuidadeProfissional.ProfissionalSistema.Nome}, Erro: {ex.InnerException?.Message ?? ex.Message}!";
        }
        private string EscreverLogParcela(AnuidadeEmpresaParcela anuidadeEmpresaParcela, Exception ex)
        {
            return $"Não foi possível atualizar a parcela n° {anuidadeEmpresaParcela.NumeroParcela} do ano {anuidadeEmpresaParcela.AnuidadeEmpresa.Ano} da empresa {anuidadeEmpresaParcela.AnuidadeEmpresa.EmpresaSistema.Nome}, Erro: {ex.InnerException?.Message ?? ex.Message}!";
        }
        private string EscreverLogInseririAnuidade(Titulo titulo, Exception ex)
        {
            return $"Não foi possível inserir a anuidade da pessoa {titulo.Pessoa.Nome}, Erro: {ex.InnerException?.Message ?? ex.Message}!";
        }
    }
}