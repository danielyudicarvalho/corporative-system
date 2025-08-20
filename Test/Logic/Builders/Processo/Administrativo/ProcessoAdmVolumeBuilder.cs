namespace Test.Logic.Builders.Processo.Administrativo
{
    using System;
    using System.Collections.Generic;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    public class ProcessoAdmVolumeBuilder
    {

        private int processoAdmVolumeID ;
        private int processoAdministrativoID ;
        private int ordem ;
        private string descricao ;
        private int usuarioCadastroID ;
        private DateTime dataCadastro ;
        private readonly IList<ProcessoAdmDocumento> documentos  = new List<ProcessoAdmDocumento>();

        public static ProcessoAdmVolumeBuilder CriarUmNovoVolume()
        {
            return new ProcessoAdmVolumeBuilder();
        }

        public ProcessoAdmVolumeBuilder ComProcessoAdmVolumeID(int processoAdmVolumeID)
        {
            this.processoAdmVolumeID = processoAdmVolumeID;
            return this;
        }

        public ProcessoAdmVolumeBuilder ComProcessoAdministrativoID(int processoAdministrativoID)
        {
            this.processoAdministrativoID = processoAdministrativoID;
            return this;
        }

        public ProcessoAdmVolumeBuilder ComOrdem(int ordem)
        {
            this.ordem = ordem;
            return this;
        }

        public ProcessoAdmVolumeBuilder ComDescricao(string descricao)
        {
            this.descricao = descricao;
            return this;
        }

        public ProcessoAdmVolumeBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        public ProcessoAdmVolumeBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        public ProcessoAdmVolumeBuilder AdicionarDocumento(ProcessoAdmDocumento documento)
        {
            documentos.Add(documento);
            return this;
        }

        public ProcessoAdmVolume Criar()
        {
            return new ProcessoAdmVolume
            {
                ProcessoAdministrativoID = processoAdministrativoID,
                ProcessoAdmVolumeID = processoAdmVolumeID,
                Ordem = ordem,
                Descricao = descricao,
                UsuarioCadastroID = usuarioCadastroID,
                DataCadastro = dataCadastro,
                Documentos = documentos

            };
        }
    }
}
