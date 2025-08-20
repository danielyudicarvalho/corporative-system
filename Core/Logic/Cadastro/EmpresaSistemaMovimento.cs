namespace Core.Logic.Cadastro
{
    using ConstantTypes;
    using System;
    using Atendimento;
    using System.Collections.Generic;

    public class EmpresaSistemaMovimento
    {
        public EmpresaSistemaMovimento()
        {
            QuadrosTecnicos = new List<QuadroTecnico>();
        }

        public int EmpresaSistemaMovimentoID { get; set; }
        public int EmpresaSistemaID { get; set; }
        public string NumeroRegistro { get; set; }
        public string NumeroVisto { get; set; }
        public DateTime? DataEmissaoVisto { get; set; }
        public DateTime? DataValidadeVisto { get; set; }
        public ESituacaoEmpresaSistema SituacaoEmpresaSistemaValorID { get; set; }
        public EMotivoSituacaoEmpresaSistema? MotivoSituacaoValorID { get; set; }
        public ETipoEmpresaSistema TipoEmpresaSistemaValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? ProcessoID { get; set; }
        public int Pontuacao { get; set; }
        public string Restricao { get; set; }

        public virtual EmpresaSistema EmpresaSistema { get; set; }
        public virtual Processo Processo { get; set; }

        public virtual ICollection<QuadroTecnico> QuadrosTecnicos { get; set; }
    }
}
