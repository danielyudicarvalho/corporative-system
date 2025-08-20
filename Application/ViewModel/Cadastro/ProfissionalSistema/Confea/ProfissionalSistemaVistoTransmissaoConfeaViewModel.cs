namespace Application.ViewModel.Cadastro.ProfissionalSistema.Confea
{
    using Componentes.Endereco;
    using Componentes.Telefone;
    using System;

    public class ProfissionalSistemaVistoTransmissaoConfeaViewModel
    {
        public int ProfissionalSistemaID { get; set; }
        public string RegistroNacionalProfissional { get; set; }
        public string NumeroVisto { get; set; }
        public DateTime DataVisto { get; set; }
        public VisualizarEnderecoViewModel Endereco { get; set; }
        public VisualizarTelefoneViewModel Telefone { get; set; }
    }
}