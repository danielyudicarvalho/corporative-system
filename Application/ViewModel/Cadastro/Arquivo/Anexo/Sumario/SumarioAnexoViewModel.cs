namespace Application.ViewModel.Cadastro.Arquivo.Anexo.Sumario
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using System;
    using System.Linq;

    public class SumarioAnexoViewModel
    {
        public int SumarioAnexoID { get; set; }
        public int AnexoID { get; set; }
        public Guid ArquivoID { get; set; }
        public string NomeArquivo { get; set; }
        public string NomeBanco { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public string NomeTabela { get; set; }
        public int ChavePrimariaTabela { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public string Extensao { get; protected set; }

        public bool PodeSerVisualizado => new[] { "pdf", "p7s", "jpg", "png", "jpeg" }.Contains(Extensao);
        public bool EhPdf => new[] { "pdf", "p7s" }.Contains(Extensao);
        public string NomeAnexo => NomeArquivo;
        public string NomeAnexoSemExtensao => $"{NomeArquivo.Replace($".{Extensao}", string.Empty)}";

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
