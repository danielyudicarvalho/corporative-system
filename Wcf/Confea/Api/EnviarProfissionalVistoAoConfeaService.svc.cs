using Application.Interfaces.Modules.Autenticacao;
using System.Net.Http;

namespace Wcf.Confea.Api
{
    using System;
    using System.Threading.Tasks;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.ViewModel.Cadastro.ProfissionalSistema.Confea;
    using Commons.Util;
    using Newtonsoft.Json;
    using Wcf.Architecture;
    using Wcf.DataContract.Architecture;
    using DataContract.ConfeaService.Api;
    using System.Configuration;
    using System.Text;
    using Domain.Logic.ConstantTypes;
    using System.Net.Http.Headers;

    public class EnviarProfissionalVistoAoConfeaService : ServicoBase, IEnviarProfissionalVistoAoConfeaService
    {

        private string cpfUsuarioEnvioCrea => "66298385134";
        private readonly IProfissionalSistemaApplication profissionalSistemaApp;
        private readonly IUsuarioWbsApplication usuarioWbsApp;

        private string UrlConfeaApi
        {
            get { return ConfigurationManager.AppSettings["UrlConfeaApi"]; }
        }
        private string ChaveDeAcessoConfeaApi
        {
            get { return ConfigurationManager.AppSettings["ChaveDeAcessoConfeaApi"]; }
        }

        private string UrlApiConfeaVistosInserir => $"{UrlConfeaApi}/Vistos/Inserir";

        public EnviarProfissionalVistoAoConfeaService(IProfissionalSistemaApplication profissionalSistemaApp, IUsuarioWbsApplication usuarioWbsApp)
        {
            this.profissionalSistemaApp = profissionalSistemaApp;
            this.usuarioWbsApp = usuarioWbsApp;
        }

        public async Task<RetornoBase> Transmitir(string chaveAcesso)
        {
            var retorno = new RetornoBase();

            var validacao = usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, "Confea/Api/EnviarProfissionalVistoAoConfeaService.svc/Transmitir");
            if (!validacao.EhValido)
            {
                retorno.Mensagem = validacao.ObterMensagensPorExtenso();
                return retorno;
            }

            var profissionais = profissionalSistemaApp.ObterVistosParaTransmitirParaAoConfea();

            foreach (var profissional in profissionais)
            {
                retorno = await InserirVisto(profissional);
                retorno.Mensagem += $" RNP: {profissional.RegistroNacionalProfissional}. {retorno.Mensagem} ";
            }
            retorno.Mensagem = $"Vistos Processados: {profissionais.Count}";

            return retorno;
        }

        private async Task<RetornoBase> InserirVisto(ProfissionalSistemaVistoTransmissaoConfeaViewModel profissional)
        {
            var retorno = new RetornoBase();

            retorno = await InserirVistoApi(profissional);

            if (retorno.EhValido) // o visto foi inserido com sucesso
            {
                profissionalSistemaApp.AdicionarLogTransmissaoVistoAoConfea(profissional.ProfissionalSistemaID, retorno.Mensagem, _usuarioLogado);
                AtualizarVistoTransmitidoAoConfea(profissional);
            }
            else // houve algum erro ao fazer a inserçao
            {
                // Fazer o Tratamento quando a mensagem for de chave duplicada - O visto já está cadastrado no Confea
                if (retorno.Mensagem.Contains("chave duplicada"))
                {
                    retorno.Mensagem = $"OK Atualizar Visto RNP: {profissional.RegistroNacionalProfissional}.";
                    profissionalSistemaApp.AdicionarLogTransmissaoVistoAoConfea(profissional.ProfissionalSistemaID, retorno.Mensagem, _usuarioLogado);
                    AtualizarVistoTransmitidoAoConfea(profissional);
                    retorno.EhValido = true;
                }
                else
                    profissionalSistemaApp.AdicionarLogTransmissaoVistoAoConfea(profissional.ProfissionalSistemaID, retorno.Mensagem, _usuarioLogado);
            }
            return retorno;
        }

        private async Task<RetornoBase> InserirVistoApi(ProfissionalSistemaVistoTransmissaoConfeaViewModel profissional)
        {
            var retorno = new RetornoBase();

            var visto   = new Visto();

            //INFORMACOES DO VISTO
            visto.mensagens = null;
            visto.creCadCod = ((int)EConselhoRegional.CREA___MS).ToString().ToString();
            visto.prfCadCodRnp = profissional.RegistroNacionalProfissional;
            visto.dtaIni = profissional.DataVisto;
            //ENDERECO
            visto.tpoLog = profissional.Endereco.Logradouro.Split(' ')[0]; //tipo de logradouro eh a primeira palavra do logradouro
            visto.dscLog = profissional.Endereco.Logradouro;
            visto.comLog = profissional.Endereco.Numero.ToString().Length < 6 ? profissional.Endereco.Complemento : $"{profissional.Endereco.Numero} {profissional.Endereco.Complemento}";
            visto.nroLog = profissional.Endereco.Numero.ToString().Length < 6 ? profissional.Endereco.Numero.ToString() : "0"; // o campo nroLog soh aceita 5 caracteres.
            visto.baiLog = profissional.Endereco.Bairro;
            visto.locLog = profissional.Endereco.MunicipioNome;
            visto.ufLog = profissional.Endereco.UnidadeFederativaNome;
            visto.cepLog = profissional.Endereco.Cep;
            //TELEFONE
            visto.ddd = profissional.Telefone.DDD.StrToInt32();
            visto.tel = profissional.Telefone.Numero;
            visto.nroVisCre = profissional.NumeroVisto;
            //DADOS DE ENVIO
            visto.sisUsuLgn = cpfUsuarioEnvioCrea;
            visto.controleLog = 0;
            visto.tpoEntrada = "W"; //R - Recadastramento W - WBS WebService/API

            retorno.EhValido = false;

            //var json = JsonConvert.SerializeObject(visto);
            string json = "";
            string resultAposPost = "";

            try
            {
                using (var client = new HttpClient()) //using garante o uso correto de objetos IDisposable/IAsyncDisposable (liberar recursos não gerenciados)
                {
                    json = JsonConvert.SerializeObject(visto);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    content.Headers.Add("tokenAcesso", ChaveDeAcessoConfeaApi);
                    content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                    var response = await client.PostAsync(new Uri(UrlApiConfeaVistosInserir), content);

                    var obj = response.Content.ReadAsAsync<object>();
                    var res = JsonConvert.SerializeObject(obj);
                    dynamic result = JsonConvert.DeserializeObject(res);

                    resultAposPost = $"{result.Result.ToString()} JSON: {json}.";

                    if (response.IsSuccessStatusCode)
                    {
                        retorno.Mensagem = $"OK Inserir Visto RNP: {profissional.RegistroNacionalProfissional}.";
                        retorno.EhValido = true;
                    }
                    else
                    {
                        var mensagemErro = result.Result.mensagens[0].descricao.ToString(); // os erros vem na posicao 0 do array mensagens
                        retorno.Mensagem = $"ERRO ao Inserir Visto RNP: {visto.prfCadCodRnp}. {mensagemErro}.";
                    }
                }
            }
            catch (Exception ex)
            {
                retorno.Mensagem = $"ERRO API CONFEA ao Inserir Visto RNP:{profissional.RegistroNacionalProfissional} - Exception: {ex}.";
            }

            if (!retorno.EhValido)
                retorno.Mensagem += $" RESULT: {resultAposPost}";

            return retorno;
        }
        private void AtualizarVistoTransmitidoAoConfea(ProfissionalSistemaVistoTransmissaoConfeaViewModel profissional)
        {
            profissionalSistemaApp.AtualizarVistoTransmitidoAoConfea(profissional.ProfissionalSistemaID, _usuarioLogado);

            if (profissionalSistemaApp.Entidade.EhValido) return;

            profissionalSistemaApp.AdicionarLogTransmissaoVistoAoConfea(profissional.ProfissionalSistemaID, profissionalSistemaApp.Entidade.ObterMensagensPorExtenso(), _usuarioLogado);
        }
    }
}