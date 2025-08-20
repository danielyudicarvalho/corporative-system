namespace Core.Logic.Cadastro
{
    using ConstantTypes;
    using System;
    using System.Linq;
    using Atendimento;
    using Commons.Util;

    public class Anexo
    {
        public int AnexoID { get; set; }
        public string NomeArquivo { get; set; }
        public string NomeTabela { get; set; }
        public string NomeBanco { get; set; }
        public byte[] Arquivo { get; set; }
        public byte[] Miniatura { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int ChavePrimariaTabela { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }

        public bool PodeSerVisualizado => new[] { "pdf", "p7s", "jpg", "png", "jpeg" }.Contains(Extensao);
        public bool EhPdf => new[] { "pdf", "p7s" }.Contains(Extensao);
        public string Extensao => !string.IsNullOrWhiteSpace(NomeArquivo) ? NomeArquivo.Split('.').Last().ToLower() : string.Empty;
        public string NomeAnexo => SolicitacaoItem != null ? $"{SolicitacaoItem.TipoAnexoValorID.Descricao()} - {NomeArquivo}" : NomeArquivo;

        public bool EhAtivo => SituacaoValorID == ESituacao.ATIVO;
        
        public SolicitacaoItem SolicitacaoItem { get; set; }
        public AnexoProcesso AnexoProcesso { get; set; }
    }
}
