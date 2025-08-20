namespace Application.Logic.Anuidade.Profissional
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Domain.Logic.Interfaces.Service.Modules.Anuidade.Profissional;
    using Interfaces.Modules.Anuidade.Profissional;
    using System.Collections.Generic;
    using ViewModel.Anuidade;

    public class GeraAnuidadeProfissionalApplication : BaseApplication<Titulo>, IGeraAnuidadeProfissionalApplication
    {
        private readonly IGeraAnuidadeProfissionalService _service;
        private readonly IProfissionalSistemaRepository _profissionalSistemaRepository;

        public GeraAnuidadeProfissionalApplication(IGeraAnuidadeProfissionalService service, IProfissionalSistemaRepository profissionalSistemaRepository)
        {
            _service = service;
            _profissionalSistemaRepository = profissionalSistemaRepository;
        }

        public void GerarAnuidadeIndividual(ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarAnuidadeIndividual(profissionalSistema, exercicioGerarAnuidade, usuarioLogado);
        }

        public void GerarAnuidadeIndividualAutomatica(ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarAnuidadeIndividualAutomatica(profissionalSistema, exercicioGerarAnuidade, usuarioLogado);
        }
        public void GerarAnuidadeRegistro(int profissionalPessoaID, int exercicioGerarAnuidade, EMes eMesRegistro, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarAnuidadeRegistro(_profissionalSistemaRepository.ObterPorID(profissionalPessoaID), exercicioGerarAnuidade, eMesRegistro, usuarioLogado);
        }
        public void GerarAnuidadeReabilitacaoRegistro(int profissionalPessoaID, int exercicioGerarAnuidade, EMes eMesRegistro, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarAnuidadeReabilitacaoRegistro(_profissionalSistemaRepository.ObterPorID(profissionalPessoaID), exercicioGerarAnuidade, eMesRegistro, usuarioLogado);
        }

        public void GerarAnuidadeInterrupcao(int profissionalSistema, int exercicioGerarAnuidade, EMes eMesInterrupcao, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarAnuidadeInterrupcao(profissionalSistema, exercicioGerarAnuidade, eMesInterrupcao, usuarioLogado);
        }

        public void AtualizarAnuidadeInterrupcao(int tituloID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AtualizarAnuidadeInterrupcao(tituloID, usuarioLogado);
        }

        public void GerarAnuidadeInclusaoDeTitulo(int profissionalPessoaID, int exercicioGerarAnuidade, EMes eMesInclusao, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarAnuidadeInclusaoDeTitulo(_profissionalSistemaRepository.ObterPorID(profissionalPessoaID), exercicioGerarAnuidade, eMesInclusao, usuarioLogado);
        }

        public void GerarAnuidadeConversaoProrrogacao(int profissionalSistemaPessoaID, ProfissionalTitulo profissionalTitulo, int exercicioAnuidade, EMes mes, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarAnuidadeConversaoProrrogacao(_profissionalSistemaRepository.ObterPorID(profissionalSistemaPessoaID), profissionalTitulo, exercicioAnuidade, mes, usuarioLogado);
        }

        public void GerarDividaAnuidade(GerarDividaAnuidadeViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarDividaAnuidade(_profissionalSistemaRepository.ObterPorID(viewModel.PessoaID), viewModel.Exercicio ?? 0, usuarioLogado);
        }

        public void GerarDividaAnuidadeProporcional(int profissionalSistemaID, ETipoAnuidade tipoAnuidade, int ano, EMes eMesRegistro, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarDividaAnuidadeProporcional(_profissionalSistemaRepository.ObterPorID(profissionalSistemaID), tipoAnuidade, ano, eMesRegistro, usuarioLogado);
        }

        public bool InserirAnuidadeEmLote(List<Titulo> anuidades)
        {
            return _service.InserirAnuidadeEmLote(anuidades);
        }
    }
}