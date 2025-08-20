namespace Application.ViewModel.Cadastro.Postagem
{
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using System;
    using System.Collections.Generic;

    public class VisualizarControlePostagemViewModel
    {
        public VisualizarControlePostagemViewModel()
        {
            Anexos = new List<Anexo>();
        }

        public int ControlePostagemID { get; set; }
        public string NumeroAR { get; set; }
        public int? AutoInfracaoID { get; set; }
        public int? ProcessoAdmPostagemID { get; set; }
        public int? ProcessoAdmDocumentoID { get; set; }
        public DateTime DataCadastroAR { get; set; }
        public string UsuarioCadastroAR { get; set; }
        public DateTime? DataPostagem { get; set; }
        public string UsuarioPostagem { get; set; }
        public DateTime? DataRecebimento { get; set; }
        public string UsuarioRecebimento { get; set; }
        public DateTime? DataDevolucao { get; set; }
        public string UsuarioDevolucao { get; set; }
        public List<string> MotivosDevolucao { get; set; } = new List<string>();
        public int? RelatorioPostagemID { get; set; }
        public string Logradouro { get; set; }
        public string Numero { get; set; }
        public string Cep { get; set; }
        public string Bairro { get; set; }
        public int? MunicipioID { get; set; }
        public string Complemento { get; set; }
        public bool MaoPropria { get; set; }
        public string Nome { get; set; }
        public string CaixaPostal { get; set; }
        public string EnderecoCompleto { get; protected set; }
        public string NumeroARComMascara { get; protected set; }

        public List<Anexo> Anexos { get; set; }
    }
}