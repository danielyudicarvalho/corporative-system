namespace Core.Logic.Administracao
{
    using Cadastro;
    using ConstantTypes;
    using System.Collections.Generic;

    public class Area
    {
        public Area()
        {
            AreasFilhas = new List<Area>();
            PessoasAreas = new List<PessoaArea>();
            Servicos = new List<Servico>();
            TarefasOrigem = new List<Tarefa>();
            TarefasDestino = new List<Tarefa>();
            Cargos = new List<Cargo>();            
            AreasOrigemTarefa = new List<Area>();
            AreasDestinoTarefa = new List<Area>();
        }

        public int AreaID { get; set; }
        public string Sigla { get; set; }
        public string Descricao { get; set; }
        public string Email { get; set; }
        public int? AreaPaiID { get; set; }
        public int? MunicipioID { get; set; }

        public ESituacao SituacaoValorID { get; set; }

        public bool PermiteTarefaExterna { get; set; }

        public virtual ICollection<Area> AreasOrigemTarefa { get; set; }
        public virtual ICollection<Area> AreasDestinoTarefa { get; set; }

        public virtual ICollection<Area> AreasFilhas { get; set; }
        public virtual Area AreaPai { get; set; }
        public virtual ICollection<PessoaArea> PessoasAreas { get; set; }
        public virtual ICollection<Servico> Servicos { get; set; }
        public virtual ICollection<Servico> ServicosPermitidos { get; set; }
        public virtual ICollection<Tarefa> TarefasOrigem { get; set; }
        public virtual ICollection<Tarefa> TarefasDestino { get; set; }
        public virtual ICollection<Cargo> Cargos { get; set; }
        public virtual Municipio Municipio { get; set; }

        public virtual ICollection<AreaModalidadeCurso> ModalidadesCursoValor { get; set; }
    }
}
