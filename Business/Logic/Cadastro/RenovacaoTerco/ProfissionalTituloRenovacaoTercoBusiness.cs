namespace Business.Logic.Cadastro.RenovacaoTerco
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using ProfissionalSistema;
    using Repository.Logic.Modules.Cadastro.RenovacaoTerco;
    using Repository.Logic.Modules.ICadastro.RenovacaoTerco;
    using System;
    using System.Linq;

    public class ProfissionalTituloRenovacaoTercoBusiness : BaseBusiness<ProfissionalTituloRenovacaoTerco>
    {
        private readonly IProfissionalTituloRenovacaoTercoRepository _repository;
        private readonly ProfissionalTituloBusiness _profissionalTituloBusiness;
        private readonly FeriadoBusiness _feriadoBusiness;

        public ProfissionalTituloRenovacaoTercoBusiness()
        {
            _repository = new ProfissionalTituloRenovacaoTercoRepository();
            _profissionalTituloBusiness = new ProfissionalTituloBusiness();
            _feriadoBusiness = new FeriadoBusiness();
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public void Inserir(int exercicio, ProfissionalTitulo profissionalTitulo, Func<string, ETipoMensagem, int> emitirMensagem)
        {
            var titulo = profissionalTitulo;
            if (Existe(profissionalTitulo.PessoaID, titulo.TituloProfissionalID, exercicio))
            {
                emitirMensagem($"Registro do profissional {titulo.Profissional.Nome} com o Título de {titulo.DescricaoTitulo} já cadastrado para o exercício de {exercicio}!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            //Atualizar título, atribuindo o exercício de cadastro
            if (!titulo.ExercicioCadastro.HasValue) titulo = _profissionalTituloBusiness.AtribuirExercicioCadastro(titulo.ProfissionalTituloID);

            //Somente pode adicionar se o título for menor ou igual ao exercício específicado
            if (titulo.ExercicioCadastro <= exercicio)
            {
                var dataLimite = _feriadoBusiness.ObterDiaUtilMaisProximo(new DateTime(exercicio, 12, 31).AddDays(1));
                var data = new AnuidadeProfissional().ObterDataDePagamentoParaRenovacaoDoTerco(titulo.Profissional, exercicio, dataLimite);
                if (!data.HasValue)
                    EhValido = false;
                else
                {
                    Entidade = new ProfissionalTituloRenovacaoTerco(titulo.PessoaID, titulo.TituloProfissionalID, exercicio, data.Value);
                    EhValido = _repository.Inserir(Entidade);
                }

                if (EhValido)
                    emitirMensagem($"Registro do profissional {titulo.Profissional.Nome} com o Título de {titulo.DescricaoTitulo} cadastrado com sucesso!", ETipoMensagem.SUCESSO);
                else
                    emitirMensagem($"Não foi possível cadastrar as informações do profissional {titulo.Profissional.Nome} com o Título de {titulo.DescricaoTitulo}!", ETipoMensagem.ERRO);
            }
        }

        public bool Existe(int profissionalSistemaID, int tituloProfissionalID, int exercicio)
        {
            return _repository.Existe(x => x.ProfissionalSistemaID == profissionalSistemaID && x.TituloProfissionalID == tituloProfissionalID && x.Exercicio == exercicio);
        }

        public IQueryable<ProfissionalTituloRenovacaoTerco> ObterTodosPorProfissionalPorExercicio(int profissionalSistemaID, int exercicio)
        {
            return _repository.ObterTodosPorProfissionalPorExercicioQuitacaoAnuidade(profissionalSistemaID, exercicio).OrderBy(x => x.TituloProfissional.TituloMasculino);
        }
    }
}