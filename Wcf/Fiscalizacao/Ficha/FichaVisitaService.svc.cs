namespace Wcf.Fiscalizacao.Ficha
{
    using Application.Interfaces.Modules.Fiscalizacao.Ficha;
    using Application.ViewModel.Fiscalizacao.FichaVisita.Visualizar;
    using Application.ViewModel.Google;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Fiscalizacao.FichaVisita;
    using Commons.Log;
    using DataContract.Fiscalizacao.Ficha;
    using Domain.Logic.Entities.Autenticacao;
    using Newtonsoft.Json;
    using System;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Security.Cryptography.X509Certificates;

    //[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Allowed)]
    public class FichaVisitaService : ServicoBase, IFichaVisitaService
    {
        private const string tagServico = "FichaVisitaService";
        private readonly IFichaVisitaApplication _fichaVisitaApp;

        public FichaVisitaService(IFichaVisitaApplication fichaVisitaApp)
        {
            _fichaVisitaApp = fichaVisitaApp;
        }

        public bool CadastrarFicha(FichaVisitaMobile fichaVisita)
        {
            try
            {
                if (ValidarSysKey(tagServico, fichaVisita.SysKey))
                {
                    ConfiguraEnderecoObraServico(fichaVisita);
                    var fichaVM = Mapper.Map<VisualizarFichaVisitaViewModel>(fichaVisita);

                    return _fichaVisitaApp.InserirFichaMobile(fichaVM);
                }
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
            }

            return false;
        }

        public bool CadastrarImagenFicha(AnexoFichaVisitaMobile anexoFichaVisita)
        {
            try
            {
                if (ValidarSysKey(tagServico, anexoFichaVisita.SysKey))
                {
                    var imagebytes = Convert.FromBase64String(anexoFichaVisita.Arquivo);
                    var anexoFicha = new AnexoFichaVisitaBusiness();

                    anexoFicha.UsuarioLogado = Mapper.Map<UsuarioLogado>(anexoFichaVisita);
                    anexoFicha.ObterFichaPorNumeroFichaVisitaMobile(anexoFichaVisita.IdentificacaoFichaVisita);
                    anexoFicha.InformarAnexo(anexoFichaVisita.NomeArquivo, imagebytes);
                    anexoFicha.AdicionarAnexo(NomeDoBancoArquivoAtivo);
                    return anexoFicha.EhValido;
                }
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
            }

            return false;
        }

        public bool CadastrarFichaV2(FichaVisitaMobileV2 fichaVisita)
        {
            try
            {
                if (!ValidarSysKey(tagServico, fichaVisita.SysKey)) return false;

                ConfiguraEnderecoObraServico(fichaVisita);
                return _fichaVisitaApp.InserirFichaMobile(Mapper.Map<VisualizarFichaVisitaViewModel>(fichaVisita));
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return false;
            }
        }

        public bool CadastrarImagemFichaV2(AnexoFichaVisitaMobile anexoFichaVisita)
        {
            try
            {
                if (!ValidarSysKey(tagServico, anexoFichaVisita.SysKey)) return false;

                var imagebytes = Convert.FromBase64String(anexoFichaVisita.Arquivo);
                var anexoFicha = new AnexoFichaVisitaBusiness { UsuarioLogado = Mapper.Map<UsuarioLogado>(anexoFichaVisita) };

                anexoFicha.ObterFichaPorNumeroFichaVisitaMobile(anexoFichaVisita.IdentificacaoFichaVisita);
                anexoFicha.InformarAnexo(anexoFichaVisita.NomeArquivo, imagebytes);
                anexoFicha.AdicionarAnexo(NomeDoBancoArquivoAtivo);
                return anexoFicha.EhValido;
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return false;
            }
        }

        private void ConfiguraEnderecoObraServico(FichaVisitaMobile fichaVisitaMobile)
        {
            if (fichaVisitaMobile.LatitudeObraServico == 0 && fichaVisitaMobile.LongitudeObraServico == 0) return;

            var retorno = ConsultaGoogleMaps(fichaVisitaMobile.LatitudeObraServico, fichaVisitaMobile.LongitudeObraServico);

            if (retorno != null && retorno.status.Equals("OK") && retorno.results.Any())
            {
                fichaVisitaMobile.LogradouroObraServico = retorno.results.FirstOrDefault(t => t.ObterLogradouro() != null)?.ObterLogradouro();
                fichaVisitaMobile.CepObraServico = retorno.results.FirstOrDefault(t => t.ObterCep() != null)?.ObterCep();

                if (!string.IsNullOrEmpty(fichaVisitaMobile.CepObraServico) && fichaVisitaMobile.CepObraServico.Length < 8)
                    fichaVisitaMobile.CepObraServico = fichaVisitaMobile.CepObraServico.PadRight(8, '0');

                fichaVisitaMobile.BairroObraServico = retorno.results.FirstOrDefault(t => t.ObterBairro() != null)?.ObterBairro();
            }
        }
        private void ConfiguraEnderecoObraServico(FichaVisitaMobileV2 fichaVisitaMobile)
        {
            if (fichaVisitaMobile.LatitudeObraServico == 0 && fichaVisitaMobile.LongitudeObraServico == 0) return;

            var retorno = ConsultaGoogleMaps(fichaVisitaMobile.LatitudeObraServico, fichaVisitaMobile.LongitudeObraServico);

            if (retorno != null && retorno.status.Equals("OK") && retorno.results.Any())
            {
                fichaVisitaMobile.LogradouroObraServico = retorno.results.FirstOrDefault(t => t.ObterLogradouro() != null)?.ObterLogradouro();
                fichaVisitaMobile.CepObraServico = retorno.results.FirstOrDefault(t => t.ObterCep() != null)?.ObterCep();

                if (!string.IsNullOrEmpty(fichaVisitaMobile.CepObraServico) && fichaVisitaMobile.CepObraServico.Length < 8)
                    fichaVisitaMobile.CepObraServico = fichaVisitaMobile.CepObraServico.PadRight(8, '0');

                fichaVisitaMobile.BairroObraServico = retorno.results.FirstOrDefault(t => t.ObterBairro() != null)?.ObterBairro();
            }
        }
        private RetornoMaps ConsultaGoogleMaps(decimal latitude, decimal longitude)
        {
            string tipo = "G";

            using (var client = new HttpClient())
            {
                ServicePointManager.ServerCertificateValidationCallback += CustomValidation;
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var str = $"https://maps.googleapis.com/maps/api/geocode/json?latlng={latitude.ToString(tipo, CultureInfo.InvariantCulture)},{longitude.ToString(tipo, CultureInfo.InvariantCulture)}&key=AIzaSyCaAoPM_xrwTLpQ2BNyrh_EuH1o6Y86lFA";

                if (WebRequest.Create(str) is HttpWebRequest request)
                {
                    using (HttpWebResponse response = request.GetResponse() as HttpWebResponse)
                    {
                        if (response != null && response.StatusCode == HttpStatusCode.OK)
                        {
                            return JsonConvert.DeserializeObject<RetornoMaps>(new StreamReader(response.GetResponseStream()).ReadToEnd());
                        }
                    }
                }
            }

            return null;
        }
        private static bool CustomValidation(object sender, X509Certificate cert, X509Chain chain, System.Net.Security.SslPolicyErrors error)
        {
            return true;
        }
    }
}