using System;
using System.Collections.Generic;
using Core.Logic.Administracao;
using Core.Logic.ConstantTypes;
using Core.Logic.ConstantTypes.Cadastro;

namespace Core.Logic.Cadastro
{
    public class Tarefa
    {
        public Tarefa()
        {
            Anexos = new List<Anexo>();
            Apontamentos = new List<Apontamento>();
        }

        public int TarefaID { get; set; }
        public int AreaOrigemID { get; set; }
        public int AreaDestinoID { get; set; }
        public int ServicoID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public EPrioridade PrioridadeValorID { get; set; }
        public int? EmpresaProfissionalPessoaID { get; set; }
        public string Descricao { get; set; }
        public DateTime DataAbertura { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime DataPrevisaoAtendimento { get; set; }
        public string Contato { get; set; }
        public int UsuarioCadastroID { get; set; }
        public bool EhOrigemExterna { get; set; }
        public bool PossuiAnexo { get; set; }
        public bool EncerradaLida { get; set; }
        public List<Anexo> Anexos { get; set; }
        public virtual Area AreaOrigem { get; set; }
        public virtual Area AreaDestino { get; set; }
        public virtual Pessoa Pessoa { get; set; }
        public virtual  Servico  Servico { get; set; }

        public virtual ICollection<Apontamento> Apontamentos { get; set; }
       
    }
}
