namespace Domain.Logic.Entities.Cadastro.PJ.Empresa
{
    using Atendimento;
    using ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class EmpresaSistemaMovimento
    {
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

        public virtual ICollection<QuadroTecnico> QuadrosTecnicos { get; set; } = new List<QuadroTecnico>();
        public virtual ICollection<FaixaPontuacaoEmpresaEspecial> FaixasPontuacao { get; set; } = new List<FaixaPontuacaoEmpresaEspecial>();

        public bool Equals(EmpresaSistemaMovimento movimento)
        {
            return NumeroRegistro == movimento.NumeroRegistro
                && NumeroVisto == movimento.NumeroVisto
                && Pontuacao == movimento.Pontuacao
                && Nullable.Equals(DataEmissaoVisto, movimento.DataEmissaoVisto)
                && Nullable.Equals(DataValidadeVisto, movimento.DataValidadeVisto)
                && SituacaoEmpresaSistemaValorID == movimento.SituacaoEmpresaSistemaValorID
                && MotivoSituacaoValorID == movimento.MotivoSituacaoValorID
                && TipoEmpresaSistemaValorID == movimento.TipoEmpresaSistemaValorID
                && Restricao == movimento.Restricao;
        }
    }
}