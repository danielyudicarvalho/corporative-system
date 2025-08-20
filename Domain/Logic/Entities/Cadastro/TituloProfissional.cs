namespace Domain.Logic.Entities.Cadastro
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using PF.Profissional;
    using RenovacaoTerco;
    using System.Collections.Generic;
    using System.Linq;

    public class TituloProfissional : BaseEntity
    {
        public int TituloProfissionalID { get; set; }
        public string Codigo { get; set; }
        public string TituloMasculino { get; set; }
        public string TituloFeminino { get; set; }
        public string Abreviacao { get; set; }
        public int ModalidadeCursoValorID { get; set; }
        public ENivelFormacao NivelFormacaoID { get; set; }
        public EGrupoCurso GrupoCursoValorID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public bool PodeEmitirRA { get; set; }

        public virtual Valor ModalidadeCurso { get; set; }
        public virtual ICollection<ProfissionalTituloRenovacaoTerco> Renovacoes { get; set; } = new List<ProfissionalTituloRenovacaoTerco>();
        public virtual ICollection<Restricao> Restricoes { get; set; } = new List<Restricao>();

        public IEnumerable<Restricao> RestricoesAtivas => Restricoes.Where(x => x.SituacaoValorID == ESituacaoRestricao.ATIVO);

        public bool PossuiRestricaoAtiva(ETipoRestricao tipoRestricao)
        {
            return RestricoesAtivas.Any(r => r.Tipos.Any(t => t.ValorID == tipoRestricao.ToInt16()));
        }

        public Restricao ObterRestricaoPorTipo(ETipoRestricao tipoRestricao)
        {
            return RestricoesAtivas.LastOrDefault(x => x.Tipos.Any(t => t.ValorID == tipoRestricao.ToInt16()));
        }

        public override bool EstadoValido()
        {
            throw new System.NotImplementedException();
        }

        public string ObterDescricaoTitulo(ETipoSexo? tipoSexo)
        {
            return tipoSexo == ETipoSexo.MASCULINO ? TituloMasculino : tipoSexo == ETipoSexo.FEMININO ? TituloFeminino : Abreviacao;
        }

        public bool EhDeEngenhariaComNivelGraduacao()
        {
            return GrupoCursoValorID == EGrupoCurso.ENGENHARIA && NivelFormacaoID == ENivelFormacao.GRADUAÇÃO;
        }

        public void VerificaSeProfissionalPodeIncluirTituloDeEspecializacao(ETipoSexo? tipoSexo, IEnumerable<ProfissionalTitulo> titulosValidos)
        {
            if (NivelFormacaoID != ENivelFormacao.ESPECIALIZAÇÃO || titulosValidos.Any(titulo => new[] { ENivelFormacao.GRADUAÇÃO, ENivelFormacao.TECNÓLOGO }.Contains(titulo.TituloProfissional.NivelFormacaoID))) return;

            AdicionarQuebraDeRegra($"O título {ObterDescricaoTitulo(tipoSexo)} é uma {ENivelFormacao.ESPECIALIZAÇÃO.Descricao()}, para adicionar esse título o profissional deve ter um título válido de '{string.Join(",", ENivelFormacao.GRADUAÇÃO.Descricao(), ENivelFormacao.TECNÓLOGO.Descricao())}'!");
        }

        public override string ToString()
        {
            return  $"{GrupoCursoValorID.Descricao()} - {ModalidadeCurso?.Descricao} - {TituloMasculino}";
        }
    }
}