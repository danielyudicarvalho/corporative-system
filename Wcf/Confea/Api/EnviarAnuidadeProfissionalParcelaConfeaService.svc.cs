using Application.Interfaces.Modules.Autenticacao;
using System.Net.Http;


namespace Wcf.Confea.Api
{
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Linq;
    using System.Net.Http.Headers;
    using System.Text;
    using System.Threading.Tasks;
    using System.Web.Services.Description;
    using Application.Interfaces.Modules.Anuidade.Profissional;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Commons.Util;
    using DataContract.ConfeaService;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Anuidade;
    using Newtonsoft.Json;
    using Wcf.Architecture;
    using Wcf.DataContract.Architecture;
    using Wcf.DataContract.ConfeaService.Api;

    public class EnviarAnuidadeProfissionalParcelaConfeaService : ServicoBase, IEnviarAnuidadeProfissionalParcelaConfeaService
    {
        private string cpfUsuarioEnvioCrea => "66298385134";
        private readonly IAnuidadeProfissionalApplication anuidadeProfissionalApp;
        private readonly IUsuarioWbsApplication usuarioWbsApp;
        private readonly IProfissionalSistemaApplication profissionalSistemaApp;

        private string UrlConfeaApi
        {
            get { return ConfigurationManager.AppSettings["UrlConfeaApi"]; }
        }
        private string ChaveDeAcessoConfeaApi
        {
            get { return ConfigurationManager.AppSettings["ChaveDeAcessoConfeaApi"]; }
        }

        private string UrlApiConfeaAnuidadesInserir => $"{UrlConfeaApi}/Anuidades/Inserir";

        private string urlApiConfeaAnuidadesListar => $"{UrlConfeaApi}/Anuidades/Listar";

        private string urlApiConfeaAnuidadesExcluir => $"{UrlConfeaApi}/Anuidades/Excluir";

        private string urlApiConfeaAnuidadesAlterar => $"{UrlConfeaApi}/Anuidades/Alterar";

        public EnviarAnuidadeProfissionalParcelaConfeaService(IAnuidadeProfissionalApplication anuidadeProfissionalApp, IUsuarioWbsApplication usuarioWbsApp, IProfissionalSistemaApplication profissionalSistemaApp)
        {
            this.anuidadeProfissionalApp = anuidadeProfissionalApp;
            this.usuarioWbsApp = usuarioWbsApp;
            this.profissionalSistemaApp = profissionalSistemaApp;
        }

        public async Task<RetornoBase> EnviarParcelasNaoEnviadasAoConfeaPorProfissional(string chaveAcesso, int profissionalSistemaID)
        {
            var retorno = ValidarChaveAcessoEUrl(chaveAcesso, "Confea/Api/EnviarAnuidadeProfissionalParcelaConfeaService.svc/EnviarParcelasNaoEnviadasAoConfeaPorProfissional", usuarioWbsApp);
            if (!retorno.EhValido) return retorno;

            return await EnviarAnuidadesProfissional(profissionalSistemaID);
        }

        public async Task<RetornoBase> EnviarParcelasNaoEnviadasAoConfeaPorProfissionalPeloEcrea(string chaveAcesso, int profissionalSistemaID)
        {
            var retorno = ValidarChaveAcessoEUrl(chaveAcesso, "Confea/Api/EnviarAnuidadeProfissionalParcelaConfeaService.svc/EnviarParcelasNaoEnviadasAoConfeaPorProfissional", usuarioWbsApp);
            if (!retorno.EhValido) return retorno;

            return await EnviarAnuidadesProfissional(profissionalSistemaID);
        }

        public async Task<RetornoBase> EnviarAnuidadesNaoEnviadasAoConfeaPorProfissional(string chaveAcesso, int profissionalSistemaID)
        {
            var retorno = ValidarChaveAcessoEUrl(chaveAcesso, "Confea/Api/EnviarAnuidadeProfissionalParcelaConfeaService.svc/EnviarAnuidadesNaoEnviadasAoConfeaPorProfissional", usuarioWbsApp);
            if (!retorno.EhValido) return retorno;

            return await EnviarAnuidadesProfissional(profissionalSistemaID);
        }

        public async Task<RetornoBase> EnviarParcelasNaoEnviadasAoConfeaPorProfissionais(string chaveAcesso, int totalDeRegistros)
        {
            var retorno = ValidarChaveAcessoEUrl(chaveAcesso, "Confea/Api/EnviarAnuidadeProfissionalParcelaConfeaService.svc/EnviarParcelasNaoEnviadasAoConfeaPorProfissionais", usuarioWbsApp);
            if (!retorno.EhValido) return retorno;

            var listaIds = profissionalSistemaApp.ObterIdDosProfissionaisQueDevemTerSuasAnuidadeEnviadasAoConfea(totalDeRegistros);

            foreach (var profissionalSistemaID in listaIds)
            {
                var ret = await EnviarAnuidadesProfissional(profissionalSistemaID);
            }

            retorno.Mensagem = $"Total de Profissionais Processados: {listaIds.Count()}";

            return retorno;
        }

        private async Task<RetornoBase> EnviarAnuidadesProfissional(int profissionalSistemaID)
        {
            var retorno = new RetornoBase();
            string mensagem  = null;

            var anuidades = anuidadeProfissionalApp.ObterAnuidadesNaoEnviadasAoConfeaPorProfissional(profissionalSistemaID);

            foreach (var anuidade in anuidades)
            {
                if (!((anuidade.ParcelasValidas.All(a => a.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO))
                        || (anuidade.ParcelasValidas.Any(a => !string.IsNullOrWhiteSpace(a.NossoNumero) && a.NossoNumero.Contains("Dívida Ativa"))))) continue;

                var ret = await Enviar(anuidade.ParcelasValidas.ToList());

                if (ret.EhValido)
                    mensagem += $"Anuidade: {anuidade.Ano} RNP: {anuidade.ProfissionalSistema.RegistroNacionalProfissional} ENVIADA Com Sucesso! ";
                else
                {
                    retorno.EhValido = false;
                    mensagem += $"Anuidade: {anuidade.Ano} RNP: {anuidade.ProfissionalSistema.RegistroNacionalProfissional} ERRO no Envio! ";
                }
            }

            if (string.IsNullOrEmpty(mensagem))
                mensagem = "Não há Anuidades a serem Enviadas!";

            retorno.Mensagem = mensagem;

            return retorno;
        }

        private async Task<RetornoBase> Enviar(List<AnuidadeProfissionalParcela> anuidadeParcelas)
        {
            var retorno = new RetornoBase();
            retorno.EhValido = false;

            var anuidadeParcela = anuidadeParcelas.First();
            var anuidadeProfissionalID = anuidadeParcela.AnuidadeProfissional.AnuidadeProfissionalID;
            ESituacaoPagamento situacaoPagamentoAnuidade = ESituacaoPagamento.Quite;
            bool ehDividaAtiva = anuidadeParcelas.Any(a => !string.IsNullOrWhiteSpace(a.NossoNumero) && a.NossoNumero.Contains("Dívida Ativa"));

            var anuidadeEnviar = new Anuidade();
            anuidadeEnviar.prfCadCodRnp = anuidadeParcela.AnuidadeProfissional.ProfissionalSistema.RegistroNacionalProfissional;
            anuidadeEnviar.anoPag = anuidadeParcela.AnuidadeProfissional.Ano;
            anuidadeEnviar.tpoSit = situacaoPagamentoAnuidade.ToString().Substring(0, 1).ToUpper();
            anuidadeEnviar.creCadCod = ((int)EConselhoRegional.CREA___MS).ToString();
            anuidadeEnviar.sisUsuLgn = cpfUsuarioEnvioCrea;
            anuidadeEnviar.dtaPag    = anuidadeParcela.AnuidadeProfissional.DataPagamento;
            anuidadeEnviar.nroBoleto = anuidadeParcela.AnuidadeProfissional.TituloID.ToString();

            if (!ehDividaAtiva)
            {
                anuidadeEnviar.valor         = anuidadeParcelas.Sum(a => a.ValorPago);
                anuidadeEnviar.valorRecebido = anuidadeEnviar.valor;
            }

            retorno = await EnviarAnuidadeApi(anuidadeEnviar);

            if (!retorno.EhValido && retorno.Mensagem.Contains("Anuidade já foi Inserida no CONFEA"))
            {
                var anuidadeConsulta = await ConsultarAnuidadeApi(anuidadeEnviar);
                if (anuidadeConsulta.EhValido && anuidadeConsulta.SituacaoPagamentoValorID == ESituacaoPagamento.Quite)
                {
                    retorno.EhValido = true;
                    retorno.Mensagem = $"Anuidade com Situação Quitada no Confea - RNP: {anuidadeConsulta.Rnp} Ano: {anuidadeConsulta.Ano}.";
                }
                else
                    retorno = await AtualizarAnuidadeApi(anuidadeEnviar);
            }

            // ATUALIZA OS LOGS
            if (retorno.EhValido)
            {
                anuidadeProfissionalApp.AtualizarAnuidadeEnviadaAoConfea(anuidadeProfissionalID, situacaoPagamentoAnuidade, retorno.Mensagem, _usuarioLogado);
                var parcelasPendentes = anuidadeParcelas.Where(p => p.SituacaoEnvioRecebimentoValorID == ESituacaoEnvioRecebimento.Pendente).ToList();
                foreach (var parcela in parcelasPendentes)
                    anuidadeProfissionalApp.AtualizarParcelaEnviadaAoConfea(parcela.AnuidadeProfissionalParcelaID, retorno.Mensagem, _usuarioLogado);
            }
            else
                anuidadeProfissionalApp.InserirLogTransmissaoAnuidadeNaoEnviadaAoConfea(anuidadeProfissionalID, retorno.Mensagem, _usuarioLogado);

            return retorno;
        }

        private async Task<RetornoBase> EnviarAnuidadeApi(Anuidade anuidade)
        {
            var retorno = new RetornoBase();

            retorno.EhValido = false;

            try
            {
                using (var client = new HttpClient()) //using garante o uso correto de objetos IDisposable/IAsyncDisposable (liberar recursos não gerenciados)
                {
                    var json = JsonConvert.SerializeObject(anuidade);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    content.Headers.Add("tokenAcesso", ChaveDeAcessoConfeaApi);
                    content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                    var response = await client.PostAsync(new Uri(UrlApiConfeaAnuidadesInserir), content);

                    var obj = response.Content.ReadAsAsync<object>();
                    var res = JsonConvert.SerializeObject(obj);
                    dynamic result = JsonConvert.DeserializeObject(res);

                    if (response.IsSuccessStatusCode)
                    {
                        retorno.EhValido = true;
                        retorno.Mensagem = $"Anuidade Inserida com Sucesso. RNP:{anuidade.prfCadCodRnp} Ano:{anuidade.anoPag} Situacao:{anuidade.tpoSit}.";
                    }
                    else
                    {
                        var mensagemErro = result.Result.mensagens[0].descricao.ToString(); // os erros vem na posicao 0 do array mensagens
                        if (mensagemErro.Contains("chave duplicada") || mensagemErro.Contains("duplicate key") || mensagemErro.Contains("prfAnuidade_PK_prfCad_CodRnp_anoPag"))
                            retorno.Mensagem = $"ERRO ao Inserir Anuidade. Anuidade já foi Inserida no CONFEA. RNP:{anuidade.prfCadCodRnp} Ano:{anuidade.anoPag} Situacao:{anuidade.tpoSit}. {mensagemErro}. JSON: {json}";
                        else
                            retorno.Mensagem = $"ERRO ao Inserir Anuidade. RNP:{anuidade.prfCadCodRnp} Ano:{anuidade.anoPag} Situacao:{anuidade.tpoSit}. {mensagemErro}. JSON: {json}";
                    }
                }
            }
            catch (Exception ex)
            {
                retorno.Mensagem = $"ERRO API CONFEA: Não foi possível obter resposta. Inserir Anuidade RNP:{anuidade.prfCadCodRnp} Ano:{anuidade.anoPag} Situacao:{anuidade.tpoSit} - Exception: {ex}.";
            }
            return retorno;
        }

        private async Task<RetornoBase> AtualizarAnuidadeApi(Anuidade anuidade)
        {
            var retorno = new RetornoBase();

            retorno.EhValido = false;

            try
            {
                using (var client = new HttpClient()) //using garante o uso correto de objetos IDisposable/IAsyncDisposable (liberar recursos não gerenciados)
                {
                    var json = JsonConvert.SerializeObject(anuidade);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    content.Headers.Add("tokenAcesso", ChaveDeAcessoConfeaApi);
                    content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                    var response = await client.PutAsync(new Uri(urlApiConfeaAnuidadesAlterar), content);

                    var obj = response.Content.ReadAsAsync<object>();
                    var res = JsonConvert.SerializeObject(obj);
                    dynamic result = JsonConvert.DeserializeObject(res);

                    if (response.IsSuccessStatusCode)
                    {
                        retorno.EhValido = true;
                        retorno.Mensagem = $"Anuidade Atualizada com Sucesso. RNP:{anuidade.prfCadCodRnp} Ano:{anuidade.anoPag} Situacao:{anuidade.tpoSit}.";
                    }
                    else
                    {
                        var mensagemErro = result.Result.mensagens[0].descricao.ToString(); // os erros vem na posicao 0 do array mensagens
                        retorno.Mensagem = $"ERRO ao Atualizar Anuidade: {anuidade.anoPag} RNP: {anuidade.prfCadCodRnp} tposit: {anuidade.tpoSit}. {mensagemErro}. JSON: {json}";
                    }
                }
            }
            catch (Exception ex)
            {
                retorno.Mensagem = $"ERRO API CONFEA: Não foi possível obter resposta. Alterar Anuidade: {anuidade.anoPag} RNP: {anuidade.prfCadCodRnp} tposit: {anuidade.tpoSit}. Exception: {ex}";
            }
            return retorno;
        }

        private async Task<RetornoBase> ExcluirAnuidadeApi(Anuidade anuidade)
        {
            var retorno = new RetornoBase();

            retorno.EhValido = false;

            try
            {
                using (var client = new HttpClient()) //using garante o uso correto de objetos IDisposable/IAsyncDisposable (liberar recursos não gerenciados)
                {
                    HttpRequestMessage request = new HttpRequestMessage();

                    string PrfAnuidadeFilter = "{\"prfCadCodRnp\":\"" + anuidade.prfCadCodRnp + "\", \"anoPag\":" + anuidade.anoPag + ", \"CreCadCod\":\"" + anuidade.creCadCod + "\"}";

                    request.Headers.Add("tokenAcesso", ChaveDeAcessoConfeaApi);
                    request.RequestUri = new Uri(urlApiConfeaAnuidadesExcluir);
                    request.Method = HttpMethod.Delete;
                    request.Content = new StringContent(PrfAnuidadeFilter, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.SendAsync(request);

                    var obj = response.Content.ReadAsAsync<object>();
                    var res = JsonConvert.SerializeObject(obj);
                    dynamic result = JsonConvert.DeserializeObject(res);

                    if (response.IsSuccessStatusCode)
                        retorno.EhValido = true;
                    else
                        retorno.Mensagem = $"ERRO ao Excluir Anuidade: {anuidade.anoPag} RNP: {anuidade.prfCadCodRnp}.";
                }
            }
            catch (Exception ex)
            {
                retorno.Mensagem = $"ERRO API CONFEA: Não foi possível obter resposta. Excluir Anuidade: {anuidade.anoPag} RNP: {anuidade.prfCadCodRnp}. Exception: {ex}";
            }
            return retorno;
        }

        private async Task<ConsultaAnuidadeConfea> ConsultarAnuidadeApi (Anuidade anuidade)
        {
            var retorno = new ConsultaAnuidadeConfea();

            retorno.EhValido = false;
            
            try
            {
                using (var client = new HttpClient()) //using garante o uso correto de objetos IDisposable/IAsyncDisposable (liberar recursos não gerenciados)
                {
                    HttpRequestMessage request = new HttpRequestMessage();

                    string PrfAnuidadeFilter = "{\"prfCadCodRnp\":\"" + anuidade.prfCadCodRnp + "\", \"anoPag\":" + anuidade.anoPag + ", \"carregarParcelamentos\": true, \"sisUsuLgn\": \"MS_ELIENE\"}";

                    request.Headers.Add("tokenAcesso", ChaveDeAcessoConfeaApi);
                    request.RequestUri = new Uri(urlApiConfeaAnuidadesListar);
                    request.Method = HttpMethod.Post;
                    request.Content = new StringContent(PrfAnuidadeFilter, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.SendAsync(request);

                    if (response.IsSuccessStatusCode)
                    {
                        var obj = response.Content.ReadAsAsync<object>();
                        var res = JsonConvert.SerializeObject(obj);

                        dynamic result = JsonConvert.DeserializeObject(res);
                        var entidade   = result.Result.entidade; //entidade é um array
                        bool houveErro = result.Result.houveErro;
                        var mensagens  = result.Result.mensagens; //mensagens é um array

                        // Este método retorna apenas UMA ANUIDADE referente ao ANO 
                        var totalAnuidades = 0;
                        foreach (var e in entidade)
                        {
                            retorno.Ano = e.anoPag;
                            retorno.Rnp = e.prfCadCodRnp;
                            retorno.Situacao = e.tpoSit;
                            retorno.CodigoCrea  = e.creCadCod;
                            retorno.qtdParcelas = e.qtdParcelas;
                            if (!retorno.qtdParcelas.HasValue)
                                retorno.qtdParcelas = 0;

                            totalAnuidades++;
                            break;
                        }

                        if (totalAnuidades > 0)
                            retorno.EhValido = true;
                        else
                        {
                            retorno.Mensagem = $"Anuidade {anuidade.anoPag} não foi encontrada para o RNP {anuidade.prfCadCodRnp}.";
                            foreach (var msg in mensagens)
                                retorno.Mensagem += msg.descricao;
                        }
                    }
                    else
                        retorno.Mensagem = "ERRO API CONFEA - Não foi possível obter resposta.";
                }
            }
            catch (Exception ex)
            {
                retorno.Mensagem = $"ERRO API CONFEA: Não foi possível obter resposta. Exception: {ex}";
            }
            return retorno;
        }
    }
}