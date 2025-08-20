namespace Domain.Logic.Entities.Cadastro.Arquivo
{
    using System;
    using System.Linq;
    using Commons.Util;
    using Architecture;
    using ConstantTypes;
    using Atendimento;
    using Autenticacao;
    using ConstantTypes.Cadastro.Arquivo;
    public class Anexo : BaseEntity
    {
        private const int tamanhoMaximoAnexoPadrao = 5120000;
        
        public Anexo() {}
        

        public Anexo(SumarioAnexo sumarioAnexo)
        {
            AnexoID = sumarioAnexo.AnexoID ?? 0;
            ArquivoID = sumarioAnexo.ArquivoID;
            ChavePrimariaTabela = sumarioAnexo.ChavePrimariaTabela;
            NomeTabela = sumarioAnexo.NomeTabela;
            NomeArquivo = sumarioAnexo.NomeArquivo;
            NomeBanco = sumarioAnexo.NomeBanco;
            DataCadastro = sumarioAnexo.DataCadastro;
            DataAtualizacao = sumarioAnexo.DataAtualizacao;
            UsuarioCadastroID = sumarioAnexo.UsuarioCadastroID;
            UsuarioCadastro = sumarioAnexo.UsuarioCadastro;
            UsuarioAtualizacaoID = sumarioAnexo.UsuarioAtualizacaoID;
            UsuarioAtualizacao = sumarioAnexo.UsuarioAtualizacao;
            TipoArmazenamentoArquivoValorID = sumarioAnexo.TipoArmazenamentoArquivoValorID;
        }


        public int AnexoID { get; set; }
        public Guid ArquivoID { get; set; }
        public string NomeArquivo { get; set; }
        public string NomeTabela { get; set; }
        public string NomeBanco { get; set; }
        public byte[] Arquivo { get; set; }
        public byte[] Miniatura { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int ChavePrimariaTabela { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public ETipoArmazenamentoArquivo TipoArmazenamentoArquivoValorID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }

        public bool PodeSerVisualizado => new[] { "pdf", "p7s", "jpg", "png", "jpeg" }.Contains(Extensao);
        public bool EhPdf => new[] { "pdf", "p7s" }.Contains(Extensao);
        public string Extensao => !string.IsNullOrWhiteSpace(NomeArquivo) ? NomeArquivo.Split('.').Last().ToLower() : string.Empty;
        public string NomeAnexo => SolicitacaoItem != null ? $"{SolicitacaoItem.TipoAnexoValorID.Descricao()} - {NomeArquivo}" : NomeArquivo;
        public string NomeAnexoSemExtensao => $"{NomeArquivo.Replace($".{Extensao}", string.Empty)}";

        public SolicitacaoItem SolicitacaoItem { get; set; }
        public AnexoProcesso AnexoProcesso { get; set; }
        public SumarioAnexo SumarioAnexo { get; set; }

        public void VerificaSeOAnexoNaoEhMaiorQueTamanhoMaximoPadrao()
        {
            if (Arquivo.Length <= tamanhoMaximoAnexoPadrao) return;

            AdicionarQuebraDeRegra($"{NomeAnexo} excedeu o Tamanho Máximo de {tamanhoMaximoAnexoPadrao/1000} KB!");
        }


        public void Cancelar(UsuarioLogado usuario)
        {
            if (SituacaoValorID == ESituacao.CANCELADO) return;

            SituacaoValorID = ESituacao.CANCELADO;
            Arquivo = null;
            InformarUsuarioEDataAtualizacao(usuario);
        }

        public void InformarUsuarioEDataAtualizacao(UsuarioLogado usuario)
        {
            UsuarioAtualizacaoID = usuario.UsuarioID;
            UsuarioAtualizacao = usuario.Nome;
            DataAtualizacao = DateTime.Now;
        }

        public override bool EstadoValido()
        {
            if (string.IsNullOrWhiteSpace(NomeArquivo))
                AdicionarQuebraDeRegra("Informe o nome do arquivo.");

            if (string.IsNullOrWhiteSpace(NomeTabela))
                AdicionarQuebraDeRegra("Informe o nome da tabela proprietária do anexo.");

            if (ChavePrimariaTabela == 0)
                AdicionarQuebraDeRegra("Informe a chave primária da tabela proprietária do anexo.");

            if (Arquivo == null)
                AdicionarQuebraDeRegra("Informe o arquivo (anexo).");

            if (UsuarioCadastroID == 0)
                AdicionarQuebraDeRegra("Informe o usuário do cadastro.");

            if (string.IsNullOrWhiteSpace(UsuarioCadastro))
                AdicionarQuebraDeRegra("Informe o usuário do cadastro.");

            if (ArquivoID == Guid.Empty)
                AdicionarQuebraDeRegra("Chave ArquivoID não pode estar vazia!");


            return EhValido;
        }

        public ETipoExtensaoDocumento ObterTipoExtensaoDocumento()
        {
            var extencao = Funcoes.InterpretarNomeEnum(typeof(EExtensaoDocumento), Extensao);

            if (extencao == null) return ETipoExtensaoDocumento.NÃO_IDENTIFICADO;

            switch ((EExtensaoDocumento)extencao)
            {
                case EExtensaoDocumento.TXT:
                    return ETipoExtensaoDocumento.TEXTO;
                case EExtensaoDocumento.ZIP:
                case EExtensaoDocumento.RAR:
                    return ETipoExtensaoDocumento.ARQUIVO_COMPACTADO;

                case EExtensaoDocumento.PDF:
                case EExtensaoDocumento.P7S:
                    return ETipoExtensaoDocumento.PDF;

                case EExtensaoDocumento.DOC:
                case EExtensaoDocumento.DOCX:
                    return ETipoExtensaoDocumento.WORD;

                case EExtensaoDocumento.PPT:
                case EExtensaoDocumento.PPS:
                    return ETipoExtensaoDocumento.POWER_POINT;
                case EExtensaoDocumento.XLS:
                case EExtensaoDocumento.XLSX:
                    return ETipoExtensaoDocumento.EXCEL;

                case EExtensaoDocumento.JPG:
                case EExtensaoDocumento.JPEG:
                case EExtensaoDocumento.GIF:
                case EExtensaoDocumento.SVG:
                case EExtensaoDocumento.PNG:
                case EExtensaoDocumento.BMP:
                    return ETipoExtensaoDocumento.IMAGEM;

                case EExtensaoDocumento.MP3:
                case EExtensaoDocumento.WAV:
                case EExtensaoDocumento.MID:
                    return ETipoExtensaoDocumento.ÁUDIO;

                case EExtensaoDocumento.AVI:
                case EExtensaoDocumento.MPG:
                case EExtensaoDocumento.WMV:
                case EExtensaoDocumento.MOV:
                case EExtensaoDocumento.MP4:
                    return ETipoExtensaoDocumento.VÍDEO;

                default:
                    return ETipoExtensaoDocumento.NÃO_IDENTIFICADO;
            }
        }

        internal void ConfigurarNomeArquvio()
        {
            NomeArquivo = $"{ArquivoID}.{Extensao}";
        }

        public void ConfigurarParaInserir(UsuarioLogado usuarioLogado)
        {
            ArquivoID = Guid.NewGuid();
            UsuarioCadastroID = usuarioLogado.UsuarioID;
            UsuarioCadastro = usuarioLogado.Nome;
            DataCadastro = DateTime.Now;
            SituacaoValorID = ESituacao.ATIVO;
            TipoArmazenamentoArquivoValorID = ETipoArmazenamentoArquivo.FileTable;
            ConfigurarNomeArquvio();
        }

        public bool PodeConverterEmPdf()
        {
            return new[] { ETipoExtensaoDocumento.PDF, ETipoExtensaoDocumento.IMAGEM, ETipoExtensaoDocumento.TEXTO }.Contains(ObterTipoExtensaoDocumento());
        }

        internal void PreencherCamposNomeChavePrimariaTabela(string nomeTabela, int chavePrimariaTabela)
        {
            NomeTabela = nomeTabela;
            ChavePrimariaTabela = chavePrimariaTabela;
        }
    }
}