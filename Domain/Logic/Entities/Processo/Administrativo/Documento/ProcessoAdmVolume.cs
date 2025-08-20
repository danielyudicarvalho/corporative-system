namespace Domain.Logic.Entities.Processo.Administrativo.Documento
{
    using Commons.Util;
    using Architecture;
    using Autenticacao;
    using System.Collections.Generic;
    using System;
    using static System.DateTime;
    public class ProcessoAdmVolume : BaseEntity
    {
        public ProcessoAdmVolume() { }

        public ProcessoAdmVolume(int ordem, int usuarioID)
        {
            Ordem = ordem;
            Descricao = ordem.IntToRomano();
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public int ProcessoAdmVolumeID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public int Ordem { get; set; }
        public string Descricao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual ProcessoAdministrativo ProcessoAdm { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual ICollection<ProcessoAdmDocumento> Documentos { get; set; } = new List<ProcessoAdmDocumento>();


        public int CalcularSaldo(int quantidadeDeDocumentosPorVolume)
        {
            return quantidadeDeDocumentosPorVolume - Documentos.Count;
        }

        public override bool EstadoValido()
        {
            if (Ordem <= 0)
                AdicionarQuebraDeRegra("Informe a ordem!");

            if (string.IsNullOrEmpty(Descricao))
                AdicionarQuebraDeRegra("Informe a descrição!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");


            return EhValido;
        }
    }
}
