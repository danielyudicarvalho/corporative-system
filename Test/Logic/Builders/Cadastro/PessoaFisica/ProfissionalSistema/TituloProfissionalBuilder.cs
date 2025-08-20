namespace Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using System.Collections.Generic;

    internal class TituloProfissionalBuilder
    {
        private int _tituloProfissionalID;
        private string _codigo;
        private string _tituloMasculino;
        private string _tituloFeminino;
        private string _abreviacao;
        private int _modalidadeCursoValorID;
        private ENivelFormacao _nivelFormacaoID;
        private EGrupoCurso _grupoCursoValorID;
        private ESituacao _situacaoValorID;
        private bool _podeEmitirRA;
        private Valor _modalidadeCurso;
        private readonly List<ProfissionalTituloRenovacaoTerco> _renovacoes = new List<ProfissionalTituloRenovacaoTerco>();
        private readonly List<Restricao> _restricoes = new List<Restricao>();

        internal static TituloProfissionalBuilder CriarUmNovoTitulo()
        {
            return new TituloProfissionalBuilder();
        }

        internal TituloProfissionalBuilder ComTituloProfissionalID(int tituloProfissionalID)
        {
            _tituloProfissionalID = tituloProfissionalID;
            return this;
        }

        internal TituloProfissionalBuilder ComCodigo(string codigo)
        {
            _codigo = codigo;
            return this;
        }

        internal TituloProfissionalBuilder ComTituloMasculino(string tituloMasculino)
        {
            _tituloMasculino = tituloMasculino;
            return this;
        }

        internal TituloProfissionalBuilder ComTituloFeminino(string tituloFeminino)
        {
            _tituloFeminino = tituloFeminino;
            return this;
        }

        internal TituloProfissionalBuilder ComAbreviacao(string abreviacao)
        {
            _abreviacao = abreviacao;
            return this;
        }

        internal TituloProfissionalBuilder ComModalidadeCursoValorID(int modalidadeCursoValorID)
        {
            _modalidadeCursoValorID = modalidadeCursoValorID;
            return this;
        }

        internal TituloProfissionalBuilder ComModalidadeCurso(Valor modalidadeCurso)
        {
            _modalidadeCurso = modalidadeCurso;
            _modalidadeCursoValorID = modalidadeCurso.ValorID;
            return this;
        }

        internal TituloProfissionalBuilder ComNivelFormacao(ENivelFormacao nivelFormacaoID)
        {
            _nivelFormacaoID = nivelFormacaoID;
            return this;
        }

        internal TituloProfissionalBuilder ComGrupoCurso(EGrupoCurso grupoCursoValorID)
        {
            _grupoCursoValorID = grupoCursoValorID;
            return this;
        }

        internal TituloProfissionalBuilder ComSituacao(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal TituloProfissionalBuilder EmitindoRA()
        {
            _podeEmitirRA = true;
            return this;
        }

        internal TituloProfissionalBuilder AdicionarTituloRenovacaoTerco(ProfissionalTituloRenovacaoTerco tituloRenovacao)
        {
            _renovacoes.Add(tituloRenovacao);
            return this;
        }

        internal TituloProfissionalBuilder AdicionarRestricao(Restricao restricao)
        {
            _restricoes.Add(restricao);
            return this;
        }

        internal TituloProfissional Criar()
        {
            return new TituloProfissional
            {
                Abreviacao = _abreviacao,
                Codigo = _codigo,
                GrupoCursoValorID = _grupoCursoValorID,
                ModalidadeCurso = _modalidadeCurso,
                ModalidadeCursoValorID = _modalidadeCursoValorID,
                NivelFormacaoID = _nivelFormacaoID,
                PodeEmitirRA = _podeEmitirRA,
                Renovacoes = _renovacoes,
                Restricoes = _restricoes,
                SituacaoValorID = _situacaoValorID,
                TituloFeminino = _tituloFeminino,
                TituloMasculino = _tituloMasculino,
                TituloProfissionalID = _tituloProfissionalID
            };
        }
    }
}