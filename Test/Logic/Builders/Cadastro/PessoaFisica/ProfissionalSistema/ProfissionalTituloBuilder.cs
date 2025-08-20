namespace Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using System;
    using System.Collections.Generic;

    internal class ProfissionalTituloBuilder
    {
        private int _ProfissionalTituloID;
        private int _pessoaID;
        private int _tituloProfissionalID;
        private DateTime _dataColacaoConclusaoCurso;
        private DateTime? _dataFim;
        private ESituacaoProfissionalTitulo _situacaoValorID;
        private int? _instituicaoCursoID;
        private int? _ProfissionalTituloPaiID;
        private string _atribuicao;
        private string _restricao;
        private bool _possuiGeorreferenciamento;
        private int? _exercicioCadastro;
        private int? _processoID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private ProfissionalTitulo _tituloPai;
        private InstituicaoCurso _instituicaoCurso;
        private TituloProfissional _tituloProfissional;
        private Processo _processo;
        private readonly List<TituloProfissionalArt> _titulosArt = new List<TituloProfissionalArt>();
        private readonly List<ProfissionalTitulo> _titulosFilhos = new List<ProfissionalTitulo>();

        internal static ProfissionalTituloBuilder CriarUmnovoProfissionalTitulo()
        {
            return new ProfissionalTituloBuilder();
        }

        internal ProfissionalTituloBuilder ComProfissionalTituloID(int ProfissionalTituloID)
        {
            _ProfissionalTituloID = ProfissionalTituloID;
            return this;
        }

        internal ProfissionalTituloBuilder ComPessoaID(int pessoaID)
        {
            _pessoaID = pessoaID;
            return this;
        }

        internal ProfissionalTituloBuilder ComTituloProfissionalID(int tituloProfissionalID)
        {
            _tituloProfissionalID = tituloProfissionalID;
            return this;
        }

        internal ProfissionalTituloBuilder ComDataColacaoConclusaoCurso(DateTime dataColacaoConclusaoCurso)
        {
            _dataColacaoConclusaoCurso = dataColacaoConclusaoCurso;
            return this;
        }

        internal ProfissionalTituloBuilder ComDataFim(DateTime dataFim)
        {
            _dataFim = dataFim;
            return this;
        }

        internal ProfissionalTituloBuilder ComSituacao(ESituacaoProfissionalTitulo situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ProfissionalTituloBuilder ComInstituicaoCursoID(int instituicaoCursoID)
        {
            _instituicaoCursoID = instituicaoCursoID;
            return this;
        }

        internal ProfissionalTituloBuilder ComProfissionalTituloPaiID(int ProfissionalTituloPaiID)
        {
            _ProfissionalTituloPaiID = ProfissionalTituloPaiID;
            return this;
        }

        internal ProfissionalTituloBuilder ComAtribuicao(string atribuicao)
        {
            _atribuicao = atribuicao;
            return this;
        }

        internal ProfissionalTituloBuilder ComRestricao(string restricao)
        {
            _restricao = restricao;
            return this;
        }

        internal ProfissionalTituloBuilder ComGeorreferenciamento()
        {
            _possuiGeorreferenciamento = true;
            return this;
        }

        internal ProfissionalTituloBuilder ComExercicioCadastro(int exercicioCadastro)
        {
            _exercicioCadastro = exercicioCadastro;
            return this;
        }

        internal ProfissionalTituloBuilder ComProcessoID(int processoID)
        {
            _processoID = processoID;
            return this;
        }

        internal ProfissionalTituloBuilder ComTituloPai(ProfissionalTitulo tituloPai)
        {
            _tituloPai = tituloPai;
            _ProfissionalTituloPaiID = tituloPai.ProfissionalTituloID;
            return this;
        }

        internal ProfissionalTituloBuilder ComInstituicaoCurso(InstituicaoCurso instituicaoCurso)
        {
            _instituicaoCurso = instituicaoCurso;
            _instituicaoCursoID = instituicaoCurso.InstituicaoCursoID;
            return this;
        }

        internal ProfissionalTituloBuilder ComTituloProfissional(TituloProfissional tituloProfissional)
        {
            _tituloProfissional = tituloProfissional;
            _tituloProfissionalID = tituloProfissional.TituloProfissionalID;
            return this;
        }

        internal ProfissionalTituloBuilder ComProcesso(Processo processo)
        {
            _processo = processo;
            _processoID = processo.ProcessoID;
            return this;
        }

        internal ProfissionalTituloBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal ProfissionalTituloBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal ProfissionalTitulo Criar()
        {
            return new ProfissionalTitulo
            {
                ProfissionalTituloID = _ProfissionalTituloID,
                PessoaID = _pessoaID,
                TituloProfissionalID = _tituloProfissionalID,
                DataColacaoConclusaoCurso = _dataColacaoConclusaoCurso,
                DataFim = _dataFim,
                SituacaoValorID = _situacaoValorID,
                InstituicaoCursoID = _instituicaoCursoID,
                ProfissionalTituloPaiID = _ProfissionalTituloPaiID,
                Atribuicao = _atribuicao,
                Restricao = _restricao,
                PossuiGeorreferenciamento = _possuiGeorreferenciamento,
                ExercicioCadastro = _exercicioCadastro,
                ProcessoID = _processoID,
                TituloPai = _tituloPai ?? new ProfissionalTitulo(),
                InstituicaoCurso = _instituicaoCurso ?? new InstituicaoCurso(),
                TituloProfissional = _tituloProfissional ?? new TituloProfissional(),
                Processo = _processo ?? new Processo { Solicitacao = new Solicitacao() },
                TitulosArt = _titulosArt,
                TitulosFilhos = _titulosFilhos,
                UsuarioCadastroID = _usuarioCadastroID,
                DataCadastro = _dataCadastro
            };
        }
    }
}