using Core.Logic.ConstantTypes.Cadastro;

namespace Core.Logic.Cadastro
{
    using Art;
    using Autenticacao;
    using ConstantTypes;
    using Atendimento;
    using System;
    using System.Collections.Generic;

    public class ProfissionalTitulo
    {
        public ProfissionalTitulo()
        {
            TitulosArt = new List<TituloProfissionalArt>();
            TitulosFilhos = new List<ProfissionalTitulo>();
        }

        public int ProfissionalTituloID { get; set; }
        public int PessoaID { get; set; }
        public int TituloProfissionalID { get; set; }
        public DateTime DataColacaoConclusaoCurso { get; set; }
        public DateTime? DataFim { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public int? InstituicaoCursoID { get; set; }
        public int? ProfissionalTituloPaiID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string Atribuicao { get; set; }
        public string Restricao { get; set; }
        public bool PossuiGeorreferenciamento { get; set; }
        public int? ExercicioCadastro { get; set; }
        public int? ProcessoID { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual ProfissionalTitulo TituloPai { get; set; }
        public virtual InstituicaoCurso InstituicaoCurso { get; set; }
        public virtual ProfissionalSistema Profissional { get; set; }
        public virtual TituloProfissional TituloProfissional { get; set; }
        public virtual Processo Processo { get; set; }
        public virtual ICollection<TituloProfissionalArt> TitulosArt { get; set; }
        public virtual ICollection<ProfissionalTitulo> TitulosFilhos { get; set; }

        public bool EhProvisorio { get; set; }
        public string DescricaoTitulo => Profissional.TipoSexoID.HasValue && Profissional.TipoSexoID.Value == ETipoSexo.MASCULINO ? TituloProfissional.TituloMasculino :
            Profissional.TipoSexoID.HasValue && Profissional.TipoSexoID.Value == ETipoSexo.FEMININO ? TituloProfissional.TituloFeminino : TituloProfissional.Abreviacao;
    }
}
