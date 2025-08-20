namespace Application.ViewModel.Cadastro.Arquivo.Documento
{
    using Administracao.Servico;
    using Autenticacao.Usuario;
    using Domain.Logic.ConstantTypes;
    using System;

    public class DocumentoServicoViewModel
    {
        public int DocumentoServicoID { get; set; }
        public int DocumentoID { get; set; }
        public int ServicoID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public ServicoViewModel Servico { get; set; }
        public UsuarioViewModel UsuarioCadastro { get; set; }
        public UsuarioViewModel UsuarioAtualizacao { get; set; }

        public string DescricaoAreaComDescricaoServico => $"{Servico?.Area?.DescricaoComSigla} / {Servico?.Descricao}";
    }
}