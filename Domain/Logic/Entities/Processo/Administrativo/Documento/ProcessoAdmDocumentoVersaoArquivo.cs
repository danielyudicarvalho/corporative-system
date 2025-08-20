namespace Domain.Logic.Entities.Processo.Administrativo.Documento
{
    using System;
    using Cadastro.Arquivo;
    public class ProcessoAdmDocumentoVersaoArquivo 
    {

        public ProcessoAdmDocumentoVersaoArquivo(){ }


        public ProcessoAdmDocumentoVersaoArquivo(int sumarioAnexoID, int? processoAdmControleAssinaturaID = null)
        {
            SumarioAnexoID = sumarioAnexoID;
            ProcessoAdmControleAssinaturaID = processoAdmControleAssinaturaID;
            DataVersao =  DateTime.Now;
        }

        public int ProcessoAdmDocumentoVersaoArquivoID { get; set; }
        public int ProcessoAdmDocumentoID { get; set; }
        public int SumarioAnexoID { get; set; }
        public DateTime DataVersao { get; set; }
        public int? ProcessoAdmControleAssinaturaID { get; set; }

        public ProcessoAdmDocumentoVersaoArquivo Clone()
        {
            return new ProcessoAdmDocumentoVersaoArquivo
            {
                SumarioAnexoID = SumarioAnexoID,
                DataVersao = DataVersao,
            };
        }

        public virtual ProcessoAdmDocumento Documento { get; set; }
        public virtual SumarioAnexo SumarioAnexo { get; set; }
        public virtual ProcessoAdmControleAssinatura ControleAssinatura { get; set; }

    }
}
