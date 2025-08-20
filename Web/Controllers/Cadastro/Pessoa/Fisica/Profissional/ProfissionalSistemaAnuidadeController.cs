namespace MVC.Controllers.Cadastro.Pessoa.Fisica.Profissional
{
    using Application.ViewModel.Anuidade.Profissional;
    using Application.ViewModel.Cadastro.ProfissionalSistema.Visualizar;
    using Architecture;
    using Commons.Log;
    using Commons.Util;
    using ConsultaAnuidadeConfeaService;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Anuidade;
    using EnviarAnuidadeProfConfeaService;
    using Newtonsoft.Json;
    using System;
    using System.Configuration;
    using System.Linq;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Web.Mvc;


    public partial class ProfissionalSistemaController
    {
        [HttpPost, PermissaoAcesso("EnviarAnuidadeConfea", Controller)]
        public ActionResult EnviarAnuidadeConfea(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var retornoParcela = new EnviarAnuidadeProfConfeaService.RetornoBase();

            try
            {
                _configuracaoSistemaApp.ObterConfiguracaoAtiva();

                retornoParcela = EnviarAnuidadeConfeaApi(id);
                AdicionarMensagem(retornoParcela.Mensagem, ETipoMensagem.INFORMATIVO);
                EmiteMensagem(true);
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                AdicionarMensagem("Não foi possível realizar a comunicação com o sistema CONFEA, por favor tente novamente mais tarde!", ETipoMensagem.ERRO);
                EmiteMensagem(true);
            }


            /*
            try
            {
                _configuracaoSistemaApp.ObterConfiguracaoAtiva();
                if (_configuracaoSistemaApp.Entidade?.TipoPublicacaoEnum != ETipoPublicacao.PRODUÇÃO)
                {
                    AdicionarMensagem("Só é permitido enviar anuidade do ambiente de <strong>produção</strong>!", ETipoMensagem.INFORMATIVO);
                    EmiteMensagem(true);
                }
                else
                {
                    var retornoParcela = new EnviarAnuidadeProfissionalParcelaConfeaClient().EnviarParcelasNaoEnviadasAoConfeaPorProfissionalPeloEcrea(Configuracao.ChaveDeAcessoUsuarioWbsCrea, id);
                    AdicionarMensagem(retornoParcela.Mensagem, ETipoMensagem.INFORMATIVO);
                    EmiteMensagem(true);
                }
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                AdicionarMensagem("Não foi possível realizar a comunicação com o sistema CONFEA, por favor tente novamente mais tarde!", ETipoMensagem.ERRO);
                EmiteMensagem(true);
            }
            */

            var viewModel = CarregarVisualizarProfissional(id);
            if (viewModel == null) return RedirectToAction("Index");

            viewModel.AbaAtual = EAbaVisualizarProfissionalSistema.Anuidade;
            return PartialView("~/Views/Cadastro/ProfissionalSistema/Visualizar/Anuidade/_Anuidades.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("BaixarAnuidade", Controller)]
        public ActionResult BaixarAnuidade(BaixaAnuidadeParcelaProfissionalViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _anuidadeProfissionalApplication.BaixarManual(viewModel, UsuarioLogado);
            if (!_anuidadeProfissionalApplication.Entidade.EhValido) return AlertErro(_anuidadeProfissionalApplication.Entidade.ObterMensagens());

            EmiteMensagem(_anuidadeProfissionalApplication.Entidade.ObterMensagens(), true);
            var visualizarProfissionalSistemaViewModel = new VisualizarProfissionalSistemaViewModel
            {
                AnuidadesProfissionalECrea = _anuidadeProfissionalApplication.ObterAnuidadesAtivasNaoRecebidasPorProfissionalID(viewModel.ProfissionalSistemaID).ToList(),
                PermissoesPagina = ObtemLinkPermitidoNaPagina(Controller),
                AbaAtual = EAbaVisualizarProfissionalSistema.Anuidade
            };

            return PartialView("~/Views/Cadastro/ProfissionalSistema/Visualizar/Anuidade/_AnuidadesECrea.cshtml", visualizarProfissionalSistemaViewModel);
        }

        [HttpPost, PermissaoAcesso("ObterAnuidadeConfea", Controller)]
        public ActionResult ObterAnuidadeConfeaPorExercicio(int id, int exercicio)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var anuidadesDoConfea = new ConsultaAnuidade();

            try
            {
                _profissionalSistemaApp.Obter(id);

                if (_profissionalSistemaApp.Entidade == null) return RedirectToAction("Index");

                anuidadesDoConfea = ObterAnuidadeConfeaPorExercicioApi(id, exercicio);

                if (!anuidadesDoConfea.EhValido)
                {
                    AdicionarMensagem(anuidadesDoConfea.Mensagem, ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EmiteMensagem();
                }
                else
                {
                    var anuidades = anuidadesDoConfea.Anuidades.Select(a => new AnuidadeProfissional
                    {
                        Ano = a.Ano,
                        ProfissionalSistemaID = _profissionalSistemaApp.Entidade.PessoaID,
                        CodigoCreaPagamento = (EConselhoRegional?)a.CodigoCrea.StrToInt32Null(),
                        SituacaoPagamentoValorID = a.SituacaoPagamentoValorID
                    }).ToList();
                    _anuidadeProfissionalApplication.InserirAnuidadeQuitadaRecebidaDoConfea(anuidades, _profissionalSistemaApp.Entidade, UsuarioLogado);
                    EmiteMensagem(_profissionalSistemaApp.Entidade.ObterMensagens());
                }
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                AdicionarMensagem("Não foi possível realizar a comunicação com o sistema confea, por favor tente novamente mais tarde!", ETipoMensagem.ERRO);
                EmiteMensagem();
            }

            var viewModel = CarregarVisualizarProfissional(id);
            if (viewModel == null) return RedirectToAction("Index");

            viewModel.AbaAtual = EAbaVisualizarProfissionalSistema.Anuidade;
            return PartialView("~/Views/Cadastro/ProfissionalSistema/Visualizar/Anuidade/_Anuidades.cshtml", viewModel);


/*
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            try
            {
                var consultaAnuidadeConfea = new ConsultaAnuidadeConfeaClient();
                _profissionalSistemaApp.Obter(id);

                if (_profissionalSistemaApp.Entidade == null) return RedirectToAction("Index");

                var anuidadesDoConfea = consultaAnuidadeConfea.ConsultaAnuidadePorAno(Configuracao.ChaveDeAcessoConfea, _profissionalSistemaApp.Entidade.RegistroNacionalProfissional, exercicio.ToString());

                if (!anuidadesDoConfea.EhValido)
                {
                    AdicionarMensagem(anuidadesDoConfea.Mensagem, ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EmiteMensagem();
                }
                else
                {
                    var anuidades = anuidadesDoConfea.Anuidades.Select(a => new AnuidadeProfissional
                    {
                        Ano = a.Ano,
                        ProfissionalSistemaID = _profissionalSistemaApp.Entidade.PessoaID,
                        CodigoCreaPagamento = (EConselhoRegional?)a.CodigoCrea.StrToInt32Null(),
                        SituacaoPagamentoValorID = a.SituacaoPagamentoValorID
                    }).ToList();
                    _anuidadeProfissionalApplication.InserirAnuidadeQuitadaRecebidaDoConfea(anuidades, _profissionalSistemaApp.Entidade, UsuarioLogado);
                    EmiteMensagem(_profissionalSistemaApp.Entidade.ObterMensagens());
                }
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                AdicionarMensagem("Não foi possível realizar a comunicação com o sistema confea, por favor tente novamente mais tarde!", ETipoMensagem.ERRO);
                EmiteMensagem();
            }

            var viewModel = CarregarVisualizarProfissional(id);
            if (viewModel == null) return RedirectToAction("Index");

            viewModel.AbaAtual = EAbaVisualizarProfissionalSistema.Anuidade;
            return PartialView("~/Views/Cadastro/ProfissionalSistema/Visualizar/Anuidade/_Anuidades.cshtml", viewModel);
*/

        }

        [HttpPost, PermissaoAcesso("ObterAnuidadeConfea", Controller)]
        public ActionResult ObterAnuidadeConfea(int id)
        {

            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            try
            {
                _profissionalSistemaApp.Obter(id);

                if (_profissionalSistemaApp.Entidade == null) return RedirectToAction("Index");

                var anuidadesDoConfea = ObterAnuidadeConfeaApi();

                if (!anuidadesDoConfea.EhValido)
                {
                    AdicionarMensagem(anuidadesDoConfea.Mensagem, ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EmiteMensagem();
                }
                else
                {
                    var anuidades = anuidadesDoConfea.Anuidades.Select(a => new AnuidadeProfissional
                    {
                        Ano = a.Ano,
                        ProfissionalSistemaID = _profissionalSistemaApp.Entidade.PessoaID,
                        CodigoCreaPagamento = (EConselhoRegional?)a.CodigoCrea.StrToInt32Null(),
                        SituacaoPagamentoValorID = a.SituacaoPagamentoValorID
                    }).ToList();
                    _anuidadeProfissionalApplication.InserirAnuidadeQuitadaRecebidaDoConfea(anuidades, _profissionalSistemaApp.Entidade, UsuarioLogado);
                    EmiteMensagem(_profissionalSistemaApp.Entidade.ObterMensagens());
                }
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                AdicionarMensagem("Não foi possível realizar a comunicação com o sistema confea, por favor tente novamente mais tarde!", ETipoMensagem.ERRO);
                EmiteMensagem();
            }

            var viewModel = CarregarVisualizarProfissional(id);
            if (viewModel == null) return RedirectToAction("Index");

            viewModel.AbaAtual = EAbaVisualizarProfissionalSistema.Anuidade;
            return PartialView("~/Views/Cadastro/ProfissionalSistema/Visualizar/Anuidade/_Anuidades.cshtml", viewModel);


            //if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            //try
            //{
            //    var consultaAnuidadeConfea = new ConsultaAnuidadeConfeaClient();
            //    _profissionalSistemaApp.Obter(id);

            //    if (_profissionalSistemaApp.Entidade == null) return RedirectToAction("Index");

            //    var anuidadesDoConfea = consultaAnuidadeConfea.ConsultaAnuidadeQuitadasNoMaximoTresExercicios(Configuracao.ChaveDeAcessoConfea, _profissionalSistemaApp.Entidade.RegistroNacionalProfissional);
            //    if (!anuidadesDoConfea.EhValido)
            //    {
            //        AdicionarMensagem(anuidadesDoConfea.Mensagem, ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            //        EmiteMensagem();
            //    }
            //    else
            //    {
            //        var anuidades = anuidadesDoConfea.Anuidades.Select(a => new AnuidadeProfissional
            //        {
            //            Ano = a.Ano,
            //            ProfissionalSistemaID = _profissionalSistemaApp.Entidade.PessoaID,
            //            CodigoCreaPagamento = (EConselhoRegional?)a.CodigoCrea.StrToInt32Null(),
            //            SituacaoPagamentoValorID = a.SituacaoPagamentoValorID
            //        }).ToList();
            //        _anuidadeProfissionalApplication.InserirAnuidadeQuitadaRecebidaDoConfea(anuidades, _profissionalSistemaApp.Entidade, UsuarioLogado);
            //        EmiteMensagem(_profissionalSistemaApp.Entidade.ObterMensagens());
            //    }
            //}
            //catch (Exception ex)
            //{
            //    new NLogLogger().Error(ex);
            //    AdicionarMensagem("Não foi possível realizar a comunicação com o sistema confea, por favor tente novamente mais tarde!", ETipoMensagem.ERRO);
            //    EmiteMensagem();
            //}

            //var viewModel = CarregarVisualizarProfissional(id);
            //if (viewModel == null) return RedirectToAction("Index");

            //viewModel.AbaAtual = EAbaVisualizarProfissionalSistema.Anuidade;
            //return PartialView("~/Views/Cadastro/ProfissionalSistema/Visualizar/Anuidade/_Anuidades.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("AtualizarAnuidadeBaixadaAutomatica", Controller)]
        public ActionResult AtualizarAnuidadeBaixadaAutomatica(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _anuidadeProfissionalApplication.AtualizarAnuidadeParcelaBaixadaAutomatica(id, UsuarioLogado);

            EmiteMensagem(_anuidadeProfissionalApplication.Entidade.ObterMensagens());

            var viewModel = CarregarVisualizarProfissional(id);
            if (viewModel == null) return RedirectToAction("Index");

            viewModel.AbaAtual = EAbaVisualizarProfissionalSistema.Anuidade;
            return PartialView("~/Views/Cadastro/ProfissionalSistema/Visualizar/Anuidade/_Anuidades.cshtml", viewModel);
        }

        private EnviarAnuidadeProfConfeaService.RetornoBase EnviarAnuidadeConfeaApi(int id)
        {
            var retornoParcela = new EnviarAnuidadeProfConfeaService.RetornoBase();
            try
            {
                string UrlEnviarAnuidade = $"{Configuracao.EnderecoWbs}/Confea/Api/EnviarAnuidadeProfissionalParcelaConfeaService.svc/EnviarParcelasNaoEnviadasAoConfeaPorProfissionalPeloEcrea?chaveAcesso={Configuracao.ChaveDeAcessoUsuarioWbsCrea}&profissionalSistemaID={id}";
                using (var client = new HttpClient())
                {
                    HttpRequestMessage request = new HttpRequestMessage();
                    request.RequestUri = new Uri(UrlEnviarAnuidade);
                    request.Method = HttpMethod.Get;
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    HttpResponseMessage response = client.GetAsync(UrlEnviarAnuidade).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        var ret = response.Content.ReadAsAsync<object>();
                        retornoParcela = JsonConvert.DeserializeObject<EnviarAnuidadeProfConfeaService.RetornoBase>(ret.Result.ToString());
                    }
                    else
                    {
                        retornoParcela.EhValido = false;
                        retornoParcela.Mensagem = "ERRO API Inserir Anuidade: Não foi possível obter resposta.";
                    }
                }
            }
            catch (Exception ex)
            {
                retornoParcela.EhValido = false;
                retornoParcela.Mensagem = $"ERRO API Inserir Anuidade: Não foi possível obter resposta. Ex:{ex}";
            }
            return retornoParcela;
        }
        private ConsultaAnuidade ObterAnuidadeConfeaPorExercicioApi(int id, int exercicio)
        {
            var anuidadesDoConfea = new ConsultaAnuidade();
            try
            { 
                string UrlConsultaAnuidade = $"{Configuracao.EnderecoWbs}/Confea/Api/ConsultaAnuidadeConfeaService.svc/ConsultaAnuidadePorAno?chaveAcesso={Configuracao.ChaveDeAcessoUsuarioWbsCrea}&rnp={_profissionalSistemaApp.Entidade.RegistroNacionalProfissional}&ano={exercicio.ToString()}";
                using (var client = new HttpClient())
                {
                    HttpRequestMessage request = new HttpRequestMessage();
                    request.RequestUri = new Uri(UrlConsultaAnuidade);
                    request.Method = HttpMethod.Get;
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    HttpResponseMessage response = client.GetAsync(UrlConsultaAnuidade).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        var ret = response.Content.ReadAsAsync<object>();
                        anuidadesDoConfea = JsonConvert.DeserializeObject<ConsultaAnuidade>(ret.Result.ToString());
                    }
                    else
                    {
                        anuidadesDoConfea.EhValido = false;
                        anuidadesDoConfea.Mensagem = "ERRO API Consulta Anuidade: Não foi possível obter resposta.";
                    }
                }
            }
            catch (Exception ex)
            {
                anuidadesDoConfea.EhValido = false;
                anuidadesDoConfea.Mensagem = $"ERRO API Consulta Anuidade: Não foi possível obter resposta. Ex:{ex}";
            }
            return anuidadesDoConfea;
        }

        private ConsultaAnuidade ObterAnuidadeConfeaApi()
        {
            var anuidadesDoConfea = new ConsultaAnuidade();
            try
            {
                string UrlConsultaAnuidade = $"{Configuracao.EnderecoWbs}/Confea/Api/ConsultaAnuidadeConfeaService.svc/ConsultaAnuidadeQuitadasNoMaximoTresExercicios?chaveAcesso={Configuracao.ChaveDeAcessoUsuarioWbsCrea}&rnp={_profissionalSistemaApp.Entidade.RegistroNacionalProfissional}";
                using (var client = new HttpClient())
                {
                    HttpRequestMessage request = new HttpRequestMessage();
                    request.RequestUri = new Uri(UrlConsultaAnuidade);
                    request.Method = HttpMethod.Get;
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    HttpResponseMessage response = client.GetAsync(UrlConsultaAnuidade).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        var ret = response.Content.ReadAsAsync<object>();
                        anuidadesDoConfea = JsonConvert.DeserializeObject<ConsultaAnuidade>(ret.Result.ToString());
                    }
                    else
                    {
                        anuidadesDoConfea.EhValido = false;
                        anuidadesDoConfea.Mensagem = "ERRO API Consulta Anuidade: Não foi possível obter resposta.";
                    }
                }
            }
            catch (Exception ex)
            {
                anuidadesDoConfea.EhValido = false;
                anuidadesDoConfea.Mensagem = $"ERRO API Consulta Anuidade: Não foi possível obter resposta. Ex:{ex}";
            }
            return anuidadesDoConfea;
        }

    }
}