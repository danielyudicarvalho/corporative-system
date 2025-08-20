using Application.Interfaces.Modules.Autenticacao;
using System.Net.Http;
using static System.DateTime;


namespace Wcf.Confea.Api
{
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using Application.Interfaces.Modules.Anuidade.Profissional;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Commons.Util;
    using DataContract.ConfeaService;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Interfaces.Service.Modules.Anuidade.Profissional;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Newtonsoft.Json;
    using Wcf.Architecture;
    using Wcf.DataContract.Architecture;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Commons.Log;

    public class InserirAnuidadeConfeaService : ServicoBase, IInserirAnuidadeConfeaService
    {

        private readonly IAnuidadeProfissionalApplication anuidadeProfissionalApp;
        private readonly IUsuarioWbsApplication usuarioWbsApp;
        private readonly IProfissionalSistemaApplication profissionalSistemaApp;


        private readonly int[] exercicios = { Now.Year - 5, Now.Year - 4, Now.Year - 3,  Now.Year - 2, Now.Year - 1, Now.Year };
        private readonly int quantidadeExercicios = 5;
        private readonly ESituacaoPagamento[] anuidadesQuites = { ESituacaoPagamento.Quite, ESituacaoPagamento.Isento, ESituacaoPagamento.Remido };

        private readonly int limiteDeRegistros = 500;

        private string UrlConfeaApi
        {
            get { return ConfigurationManager.AppSettings["UrlConfeaApi"]; }
        }
        private string ChaveDeAcessoConfeaApi
        {
            get { return ConfigurationManager.AppSettings["ChaveDeAcessoConfeaApi"]; }
        }

        private string urlApiConfeaAnuidadesListar => $"{UrlConfeaApi}/Anuidades/Listar";

        public InserirAnuidadeConfeaService(IAnuidadeProfissionalApplication anuidadeProfissionalApp, IUsuarioWbsApplication usuarioWbsApp, IProfissionalSistemaApplication profissionalSistemaApp)
        {
            this.anuidadeProfissionalApp = anuidadeProfissionalApp;
            this.usuarioWbsApp = usuarioWbsApp;
            this.profissionalSistemaApp = profissionalSistemaApp;
        }

        public async Task<RetornoBase> InserirAnuidade(string chaveAcesso)
        {
            var retorno = new RetornoBase();

            var validacao = usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, "Confea/Api/InserirAnuidadeConfeaService.svc/InserirAnuidade");
            if (!validacao.EhValido)
            {
                retorno.EhValido = false;
                retorno.Mensagem = "Acesso Não Autorizado!";
                return retorno;
            }
            return await InserirAnuidadeRegistroVisto(0, EUF.MS.ToInt32());
        }

        public async Task<RetornoBase> InserirAnuidadeVisto(string chaveAcesso, int maxPessoaID = 0)
        {
            var retorno = new RetornoBase();

            var validacao = usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, "Confea/Api/InserirAnuidadeConfeaService.svc/InserirAnuidadeVisto");
            if (!validacao.EhValido)
            {
                retorno.EhValido = false;
                retorno.Mensagem = "Acesso Não Autorizado!";
                return retorno;
            }
            return await InserirAnuidadeRegistroVisto(maxPessoaID, 0);
        }

        public async Task<RetornoBase> InserirAnuidadeExercicioAtualEmAberto(string chaveAcesso, int maxPessoaID = 0, int limiteDeRegistros = 500)
        {
            var retorno = new RetornoBase();

            var validacao = usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, "Confea/Api/InserirAnuidadeConfeaService.svc/InserirAnuidadeExercicioAtualEmAberto");
            if (!validacao.EhValido)
            {
                retorno.EhValido = false;
                retorno.Mensagem = "Acesso Não Autorizado!";
                return retorno;
            }

            var totalProfissionais = 0;
            var totalProfissionaisProcessados = 0;
            var profissionais = profissionalSistemaApp.ObterRegistrosOuVistosComExercicioNaoQuite(maxPessoaID, limiteDeRegistros).ToList();

            retorno.Mensagem = $"Inicio: {Now.Hour.ToString().PadLeft(2, '0')}:{Now.Minute.ToString().PadLeft(2, '0')}:{Now.Second.ToString().PadLeft(2, '0')}. ";
            try
            {
                totalProfissionais += profissionais.Count;
                foreach (var profissionalSistema in profissionais)
                {
                    var aPartirDoAno = exercicios[0];
                    var listaAnuidadesDoConfea = await ConsultaAnuidadeApi(profissionalSistema.RegistroNacionalProfissional, aPartirDoAno);
                    if (listaAnuidadesDoConfea.EhValido)
                    {
                        FiltrarAnuidadesQuitesQuePodemSerBaixadas(listaAnuidadesDoConfea);
                        if (listaAnuidadesDoConfea.Anuidades.Any())
                        {
                            InserirAnuidadesDoConfea(listaAnuidadesDoConfea, profissionalSistema);
                            totalProfissionaisProcessados++;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                retorno.Mensagem += $" Exception: {e} {Now.Hour.ToString().PadLeft(2, '0')}:{Now.Minute.ToString().PadLeft(2, '0')}:{Now.Second.ToString().PadLeft(2, '0')}. TotalProfissionaisConsultados: {totalProfissionais} Anuidades Quites que Podem Ser Baixadas: {totalProfissionaisProcessados}.";
            }
            retorno.Mensagem += $"Fim: {Now.Hour.ToString().PadLeft(2, '0')}:{Now.Minute.ToString().PadLeft(2, '0')}:{Now.Second.ToString().PadLeft(2, '0')}. TotalProfissionaisConsultados: {totalProfissionais} Anuidades Quites que Podem Ser Baixadas: {totalProfissionaisProcessados}.";

            return retorno;
        }

        private async Task<RetornoBase> InserirAnuidadeRegistroVisto(int maxPessoaID, int ufRegistroID)
        {
            var retorno = new RetornoBase();

            var totalProfissionais = 0;
            var totalProfissionaisProcessados = 0;
            var profissionais = new List<ProfissionalSistema>();
            profissionais = profissionalSistemaApp.ObterRegistrosOuVistosNaoPagoMSOuPgtoOutroCrea(maxPessoaID, limiteDeRegistros, ufRegistroID).ToList();

            retorno.Mensagem = $"Inicio: {Now.Hour.ToString().PadLeft(2, '0')}:{Now.Minute.ToString().PadLeft(2, '0')}:{Now.Second.ToString().PadLeft(2, '0')}. ";
            try
            {
                while (profissionais.Any())
                {
                    totalProfissionais += profissionais.Count;
                    foreach (var profissionalSistema in profissionais)
                    {
                        var aPartirDoAno = exercicios[0];
                        var listaAnuidadesDoConfea = await ConsultaAnuidadeApi(profissionalSistema.RegistroNacionalProfissional, aPartirDoAno);
                        if (listaAnuidadesDoConfea.EhValido)
                        {
                            FiltrarAnuidadesQuitesQuePodemSerBaixadas(listaAnuidadesDoConfea);
                            if (listaAnuidadesDoConfea.Anuidades.Any())
                            {
                                InserirAnuidadesDoConfea(listaAnuidadesDoConfea, profissionalSistema);
                                totalProfissionaisProcessados++;
                            }
                        }
                    }
                    profissionais = profissionalSistemaApp.ObterRegistrosOuVistosNaoPagoMSOuPgtoOutroCrea(profissionais.Max(x => x.PessoaID), limiteDeRegistros, ufRegistroID).ToList();
                }
            }
            catch (Exception e)
            {
                retorno.Mensagem += $" Exception: {e} {Now.Hour.ToString().PadLeft(2, '0')}:{Now.Minute.ToString().PadLeft(2, '0')}:{Now.Second.ToString().PadLeft(2, '0')}. TotalProfissionaisConsultados: {totalProfissionais} Anuidades Quites que Podem Ser Baixadas: {totalProfissionaisProcessados}.";
            }
            retorno.Mensagem += $"Fim: {Now.Hour.ToString().PadLeft(2, '0')}:{Now.Minute.ToString().PadLeft(2, '0')}:{Now.Second.ToString().PadLeft(2, '0')}. TotalProfissionaisConsultados: {totalProfissionais} Anuidades Quites que Podem Ser Baixadas: {totalProfissionaisProcessados}.";

            return retorno;
        }

        private void InserirAnuidadesDoConfea(ConsultaAnuidade anuidadesDoConfea, ProfissionalSistema profissionalSistema)
        {
            var anuidades = anuidadesDoConfea.Anuidades.Select(a => new AnuidadeProfissional
            {
                Ano = a.Ano,
                ProfissionalSistemaID = profissionalSistema.PessoaID,
                CodigoCreaPagamento = (EConselhoRegional?)a.CodigoCrea.StrToInt32Null(),
                SituacaoPagamentoValorID = a.SituacaoPagamentoValorID
            }).ToList();
            anuidadeProfissionalApp.InserirAnuidadeQuitadaRecebidaDoConfea(anuidades, profissionalSistema, _usuarioLogado);
        }

        private async Task<ConsultaAnuidade> ConsultaAnuidadeApi(string rnp, int aPartirDoAno)
        {
            var retorno = new ConsultaAnuidade();
            retorno.EhValido = false;
            retorno.Mensagem = "";
            try
            {
                using (var client = new HttpClient()) //using garante o uso correto de objetos IDisposable/IAsyncDisposable (liberar recursos não gerenciados)
                {
                    HttpRequestMessage request = new HttpRequestMessage();                    
                    
                    string dtaInicio = $"{new DateTime(aPartirDoAno,1, 1).AddYears(-1):yyyy-MM-dd}";
                    string dtaFim    = $"{DateTime.Now:yyyy-MM-ddT23:59:59Z}";
                    string PrfAnuidadeFilter = "{\"prfCadCodRnp\": \"" + rnp + "\", \"dtaInicio\": \"" + dtaInicio + "\", \"dtaFim\": \"" + dtaFim + "\", \"carregarParcelamentos\": true, \"sisUsuLgn\": \"MS_ELIENE\"}";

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

                        var entidade  = result.Result.entidade; //entidade é um array
                        bool houveErro = result.Result.houveErro;
                        var mensagens = result.Result.mensagens; //mensagens é um array

                        var totalAnuidades = 0;
                        foreach (var e in entidade)
                        {
                            var anuidade = new ConsultaAnuidade.RetornoAnuidade();
                            anuidade.Ano = e.anoPag;
                            anuidade.Rnp = e.prfCadCodRnp;
                            anuidade.Situacao   = e.tpoSit;
                            anuidade.CodigoCrea = e.creCadCod;
                            retorno.Anuidades.Add(anuidade);
                            totalAnuidades++;
                        }
                        if (totalAnuidades > 0)
                            retorno.EhValido = true;
                        else
                        {
                            retorno.Mensagem = $" Anuidade(s) não foi encontrada para o RNP: {rnp}. ";
                            foreach (var msg in mensagens)
                                retorno.Mensagem += msg.descricao;
                        }
                    }
                    else
                        retorno.Mensagem = $"ERRO API CONFEA - RNP: {rnp} Não foi possível obter resposta.";
                }
            }
            catch (Exception ex)
            {
                retorno.Mensagem = $"ERRO API CONFEA - RNP: {rnp} Não foi possível obter resposta. Exception: {ex}.";
            }
            return retorno;
        }

        private void FiltrarAnuidadesQuitesQuePodemSerBaixadas(ConsultaAnuidade retorno)
        {
            retorno.Anuidades = retorno.Anuidades.Where(a => a.SituacaoPagamentoValorID.HasValue && a.CodigoCrea.StrToInt32() != EConselhoRegional.CREA___MS.ToInt32()
                                                            && exercicios.Contains(a.Ano)
                                                            && anuidadesQuites.Any(x => x == a.SituacaoPagamentoValorID.Value)).ToList();
        }
    }
}