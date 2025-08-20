namespace Application.ViewModel.RecuperacaoCredito.Passo5
{
    using Cadastro.Arquivo.Anexo;
    using System.ComponentModel.DataAnnotations;

    public class RecuperacaoCreditoPasso5ViewModel : RecuperacaoCreditoMenuViewModel
    {
        public int UsuarioColaboradorCREAID { get; set; }
        public int UsuarioRepresentanteLegalID { get; set; }
        public int UsuarioPrimeiraTestemunhaID { get; set; }
        public int UsuarioSegundaTestemunhaID { get; set; }

        [Display(Name = "Devedor:")]
        public string UsuarioDevedor { get; set; }

        [Display(Name = "Colaborador representante do CREA-MS:")]
        public string UsuarioColaboradorCREA { get; set; }

        [Display(Name = "Representante Legal:")]
        public string UsuarioRepresentanteLegal { get; set; }

        [Display(Name = "1ª Testemunha:")]
        public string UsuarioPrimeiraTestemunha { get; set; }

        [Display(Name = "2ª Testemunha:")]
        public string UsuarioSegundaTestemunha { get; set; }

        public NovoAnexoViewModel Anexo { get; private set; }

        public void AdicionarRelatorio(byte[] relatorio)
        {
            Anexo = new NovoAnexoViewModel
            {
                Arquivo = relatorio,
                NomeArquivo = $"Termo_de_Confissão_{RecuperacaoCreditoID}.pdf"
            };
        }
    }
}