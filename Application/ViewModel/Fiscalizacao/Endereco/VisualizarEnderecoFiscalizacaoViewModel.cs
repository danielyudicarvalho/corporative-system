using System;
using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Cadastro.Componentes;

namespace Application.ViewModel.Fiscalizacao.Endereco
{
    public class VisualizarEnderecoFiscalizacaoViewModel
    {
        public int FichaVisitaID { get; set; }
        public int EnderecoFiscalizacaoID { get; set; }

        [Display(Name = "Logradouro:")]
        public string Logradouro { get; set; }

        [Display(Name = "Número:")]
        public string Numero { get; set; }

        [Display(Name = "CEP:")]
        public string Cep { get; set; }

        [Display(Name = "Bairro:")]
        public string Bairro { get; set; }
        public string Complemento { get; set; }

        [Display(Name = "Município:")]
        public string MunicipioNome { get; set; }
        public int? MunicipioID { get; set; }

        public decimal MunicipioLatitude { get; set; }
        public decimal MunicipioLongitude { get; set; }

        public string CaixaPostal { get; set; }
        [Display(Name = "UF:")]
        public string UF { get; set; }
        public CoordenadaViewModel Coordenada { get; set; }
        public string ModalGoogleMaps { get; set; }
        public DateTime? DataVisita { get; set; }
        public string Local { get; set; }
        public string EnderecoPesquisa => Logradouro + "+" + Numero + "+" + Bairro + "," + MunicipioNome + "+-+" + UF;

        public void ConfigurarModalMaps(string enderecoDaAplicacao, bool eHFuncionarioDoCrea)
        {
            string link = eHFuncionarioDoCrea
                ? $"<p>Para visualizar a ficha de visita da fiscalização &nbsp;<a href=\"{enderecoDaAplicacao}/FichaVisita/Visualizar/{FichaVisitaID}\" target=\"_blank\"> clique aqui!</a></p>"
                : "";
           ModalGoogleMaps =
                "<div id=\"content\"> " +
                    "<div id=\"siteNotice\"></div>" +
                    $"<h4 id=\"firstHeading\" class=\"firstHeading\">Ficha Visita Nº {FichaVisitaID}</h4>" +
                    "<div id=\"bodyContent\">" +
                        $"<p><b>Município:</b> {MunicipioNome} </p>" +
                        $"<p><b>Tipo Local:</b> {Local} </p>" +
                        $"<p><b>Data Visita:</b> {DataVisita?.ToShortDateString()} </p>" +
                        link+
                    "</div>" +
                "</div>";
        }

    }
}
