namespace Domain.Logic.Entities.Cadastro.Arquivo
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro.Arquivo;
    using System;
    using System.Linq;

    public class SumarioAnexo : BaseEntity
    {
        public SumarioAnexo() {}

        public SumarioAnexo(Anexo anexo)
        {
            ConfigurarCamposParaInserir(anexo);
        }

        public int SumarioAnexoID { get; set; }
        public int? AnexoID { get; set; }
        public Guid ArquivoID{ get; set; }
        public string NomeArquivo { get; set; }
        public string NomeBanco { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public string NomeTabela { get; set; }
        public int ChavePrimariaTabela { get; set; }
        public ESituacaoSumarioAnexo SituacaoValorID { get; set; }
        public ETipoArmazenamentoArquivo TipoArmazenamentoArquivoValorID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }

        public string Extensao => !string.IsNullOrWhiteSpace(NomeArquivo) ? NomeArquivo.Split('.').Last().ToLower() : string.Empty;
        public bool EhPdf => new[] { "pdf", "p7s" }.Contains(Extensao);

        public void VerificaSeEstaComSituacao(ESituacaoSumarioAnexo situacao)
        {
            if(SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"O {NomeArquivo} não está {situacao.Descricao()}");
        }

        public void Cancelar(UsuarioLogado usuario)
        {
            if(SituacaoValorID == ESituacaoSumarioAnexo.CANCELADO) return;

            SituacaoValorID = ESituacaoSumarioAnexo.CANCELADO;
            InformarUsuarioEDataAtualizacao(usuario);
        }

        public void InformarUsuarioEDataAtualizacao(UsuarioLogado usuario)
        {
            DataAtualizacao = DateTime.Now;
            UsuarioAtualizacaoID = usuario.UsuarioID;
            UsuarioAtualizacao = usuario.Nome;
        }

        public override bool EstadoValido()
        {
            if (string.IsNullOrWhiteSpace(NomeArquivo))
                AdicionarQuebraDeRegra("Informe o nome do arquivo.");

            if (string.IsNullOrWhiteSpace(NomeTabela))
                AdicionarQuebraDeRegra("Informe o nome da tabela proprietária do anexo.");

            if (ChavePrimariaTabela == 0)
                AdicionarQuebraDeRegra("Informe a chave primária da tabela proprietária do anexo.");

            if (UsuarioCadastroID == 0)
                AdicionarQuebraDeRegra("Informe o usuário do cadastro.");

            if (string.IsNullOrWhiteSpace(UsuarioCadastro))
                AdicionarQuebraDeRegra("Informe o usuário do cadastro.");

            if (ArquivoID == Guid.Empty)
                AdicionarQuebraDeRegra("Chave ArquivoID não pode estar vazia!");

            if(TipoArmazenamentoArquivoValorID == 0)
                AdicionarQuebraDeRegra("Informe o Tipo de Armazenamento!");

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

        public bool PodeConverterEmPdf()
        {
            return new[] { ETipoExtensaoDocumento.PDF, ETipoExtensaoDocumento.IMAGEM, ETipoExtensaoDocumento.TEXTO }.Contains(ObterTipoExtensaoDocumento());
        }

        private void ConfigurarCamposParaInserir(Anexo anexo)
        {
            if(anexo.AnexoID > 0)
                AnexoID = anexo.AnexoID;

            ArquivoID = anexo.ArquivoID;
            ChavePrimariaTabela = anexo.ChavePrimariaTabela;
            NomeTabela = anexo.NomeTabela;
            NomeArquivo = anexo.NomeArquivo;
            UsuarioCadastroID = anexo.UsuarioCadastroID;
            UsuarioCadastro = anexo.UsuarioCadastro;
            DataCadastro = anexo.DataCadastro;
            SituacaoValorID = (ESituacaoSumarioAnexo)anexo.SituacaoValorID;
            NomeBanco = anexo.NomeBanco;
            TipoArmazenamentoArquivoValorID =  anexo.AnexoID > 0 ? ETipoArmazenamentoArquivo.Convencional : ETipoArmazenamentoArquivo.FileTable;
        }

        public EIcone ObterIcone()
        {
            switch (ObterTipoExtensaoDocumento())
            {
                case ETipoExtensaoDocumento.ÁUDIO:
                    return EIcone.fa__fa_file_audio_o;
                case ETipoExtensaoDocumento.TEXTO:
                    return EIcone.fa__fa_file_text_o;
                case ETipoExtensaoDocumento.ARQUIVO_COMPACTADO:
                    return EIcone.fa__fa_file_archive_o;
                case ETipoExtensaoDocumento.PDF:
                    return EIcone.fa__fa_file_pdf_o;
                case ETipoExtensaoDocumento.WORD:
                    return EIcone.fa__fa_file_word_o;
                case ETipoExtensaoDocumento.EXCEL:
                    return EIcone.fa__fa_file_excel_o;
                case ETipoExtensaoDocumento.POWER_POINT:
                    return EIcone.fa__fa_file_powerpoint_o;
                case ETipoExtensaoDocumento.IMAGEM:
                    return EIcone.fa__fa_file_image_o;
                case ETipoExtensaoDocumento.VÍDEO:
                    return EIcone.fa__fa_file_video_o;
                case ETipoExtensaoDocumento.NÃO_IDENTIFICADO:
                    return EIcone.fa__fa_file_o;
            }

            return EIcone.fa__fa_file_o;
        }
    }
}