using System;
using System.Linq;
using Business.Architecture;
using Commons.Util;
using Domain.Logic.Entities.Cadastro;
using Domain.Logic.ConstantTypes;
using Repository.Logic.Modules.Cadastro;
using Repository.Logic.Modules.ICadastro;
using Domain.Logic.ConstantTypes.Administracao;
using Domain.Logic.Entities.Cadastro.PF.Profissional;

namespace Business.Logic.Cadastro.ProfissionalSistema
{
    public class ProfissionalTituloBusiness : BaseBusiness<ProfissionalTitulo>
    {
        private readonly IProfissionalTituloRepository repository;
        public ProfissionalTituloBusiness()
        {
            repository = new ProfissionalTituloRepository();
        }

        public IQueryable<ProfissionalTitulo> ObterTitulosPorProfissional(int profissionalID)
        {

            return repository.ObterSomente(pt => pt.PessoaID == profissionalID && (pt.DataFim == null || pt.DataFim >= DateTime.Today) && pt.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO);
        }

        public IQueryable<ProfissionalTitulo> ObterTitulosPorProfissionalEmpresaEspecial(int profissionalID)
        {
            return repository.ObterSomente(pt => pt.PessoaID == profissionalID && (pt.DataFim == null || pt.DataFim >= DateTime.Today) && pt.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO
                && pt.TituloProfissional.ModalidadeCurso.AreasModalidadesCurso.Any(x => x.AreaID == (int)EAreaInstancia.Câmara_Especializada_de_Engenharia_Elétrica_e_Mecânica));
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        public bool Validar()
        {
            return EstadoValido();
        }

        protected override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Entidade.Atribuicao))
            {
                AdicionarMensagem("Informe a atribuição.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.DataColacaoConclusaoCurso == new DateTime())
            {
                AdicionarMensagem("Informe a data de colação ou conclusão do curso.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.TituloProfissionalID == 0)
            {
                AdicionarMensagem("Informe o título do profissional.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.InstituicaoCursoID == null || Entidade.InstituicaoCursoID == 0)
            {
                AdicionarMensagem("Informe a Instituição de ensino.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }


            return EhValido;
        }

        public ProfissionalTitulo AtribuirExercicioCadastro(int profissionalTituloID)
        {
            Entidade = repository.Obter(x => x.ProfissionalTituloID == profissionalTituloID);

            if (!Entidade.ExercicioCadastro.HasValue)
            {
                Entidade.ExercicioCadastro = ObterExercicioCadastro(Entidade);
                repository.Atualizar(Entidade);
            }

            return Entidade;
        }

        public int ObterExercicioCadastro(ProfissionalTitulo profissionalTitulo)
        {
            if (profissionalTitulo.ProfissionalTituloPaiID.HasValue)
                return ObterExercicioCadastro(profissionalTitulo.TituloPai);

            return profissionalTitulo.DataCadastro.Year;
        }

        public IQueryable<TituloProfissional> ObterTitulosCurriculosValidos(int municipioID)
        {
           return repository.ObterTitulosCurriculosValidos(municipioID).OrderBy(t => t.TituloMasculino).AsQueryable();
        }
    }
}
