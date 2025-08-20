using System;
using System.Collections.Generic;
using Core.Logic.ConstantTypes;
using Core.Logic.Administracao;
using Core.Logic.Autenticacao;
using Core.Logic.ConstantTypes.Cadastro;

namespace Core.Logic.Cadastro
{
    public class Apontamento
    {
        public Apontamento()
        {
            Anexos = new List<Anexo>();
        }

        public int ApontamentoID { get; set; }
        public int TarefaID { get; set; }
        public ESituacao SituacaoValorApontamentoID { get; set; }
        public ESituacao SituacaoValorAcaoID { get; set; }
        public EPrioridade? PrioridadeValorID { get; set; }
        public int? PrevisaoDeAtendimento { get; set; }
        public int? ApontamentoPaiID { get; set; }
        public int? UsuarioID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int AreaID { get; set; }
        public int? ServicoID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataApontamento { get; set; }
        public TimeSpan? HoraGastaApontamento { get; set; }
        public string Descricao { get; set; }

        public virtual Tarefa Tarefa { get; set; }
        public virtual Servico Servico { get; set; }
        public virtual Area Area { get; set; }
        public virtual Usuario Usuario { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Apontamento ApontamentoPai { get; set; }

        public virtual ICollection<Apontamento> ApontamentosFilhos { get; set; }
        public List<Anexo> Anexos { get; set; }

    }
}
