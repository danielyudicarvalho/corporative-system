namespace Application.ViewModel.Cadastro.Arquivo.Anexo
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using System;
    using System.Linq;

    public class NovoAnexoViewModel
    {
        public int Identificador  { get; set; }
        public Guid ArquivoID { get; set; }
        public int AnexoID { get; set; }
        public string NomeArquivo { get; set; }
        public byte[] Arquivo { get; set; }
        public string Extensao => !string.IsNullOrWhiteSpace(NomeArquivo) ? NomeArquivo.Split('.').Last().ToLower() : string.Empty;
        public bool EhPdf => new[] { "pdf", "p7s" }.Contains(Extensao);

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
    }
}