namespace Application.ViewModel.Cadastro.Arquivo.Anexo
{
    using System;
    using System.Collections.Generic;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;

    public class AnexoViewModel
    {
        public AnexoViewModel()
        {
            Anexos = new List<Anexo>();
            Identificador = Guid.NewGuid().ToString();
        }

        public readonly string Identificador;
        public UsuarioLogado UsuarioLogado { get; set; }
        public string TituloAnexo { get; set; }
        public string ActionRemoverAnexo { get; set; }
        public string ControllerRemoverAnexo { get; set; }

        public List<Anexo> Anexos { get; set; }
    }
}