namespace Application.Logic.Anuidade.Cobranca
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Anuidade.Cobranca;
    using Domain.Logic.Entities.Anuidade.Cobranca;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Anuidade.Cobranca;
    using global::AutoMapper;
    using Interfaces.Modules.Anuidade.Cobranca;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Anuidade.Cobranca.Manutencao;

    public class ConsultaAnuidadeCobrancaApplication : BasePaginacaoPredicadoApplication<ConsultaAnuidadeCobrancaViewModel, AnuidadeCobranca>, IConsultaAnuidadeCobrancaApplication
    {
        private readonly IAnuidadeCobrancaRepository _repository;
        private readonly IAnuidadeCobrancaExercicioRepository _anuidadeCobrancaExercicioRepository;

        public ConsultaAnuidadeCobrancaApplication(IAnuidadeCobrancaRepository repository, IAnuidadeCobrancaExercicioRepository anuidadeCobrancaExercicioRepository)
        {
            _repository = repository;
            _anuidadeCobrancaExercicioRepository = anuidadeCobrancaExercicioRepository;
        }

        public new ConsultaAnuidadeCobrancaViewModel ConsultarPaginacao(ConsultaAnuidadeCobrancaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Cobrancas = Mapper.Map<IEnumerable<ResultadoConsultaAnuidadeCobrancaViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.AnuidadeCobrancaID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        public List<int> ObterExerciciosUtilizados()
        {
            return _anuidadeCobrancaExercicioRepository.ObterExerciciosUtilizados();
        }

        protected override void PrepararParametrosDaConsulta(ConsultaAnuidadeCobrancaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (viewModel == null) return;

            viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();
            viewModel.CpfCnpj = viewModel.CpfCnpj.RemoveMascara();

            if (!string.IsNullOrWhiteSpace(viewModel.NumeroProtocolo))
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.NumeroProtocolo == viewModel.NumeroProtocolo);

            if (!string.IsNullOrWhiteSpace(viewModel.CpfCnpj))
                Predicado = Predicado.And(x => x.ProfissionalSistema != null && x.ProfissionalSistema.CpfCnpj == viewModel.CpfCnpj || x.EmpresaSistema != null && x.EmpresaSistema.CpfCnpj == viewModel.CpfCnpj);

            if (!string.IsNullOrWhiteSpace(viewModel.Nome))
                Predicado = Predicado.And(x => x.ProfissionalSistema != null && x.ProfissionalSistema.Nome.ToLower().Contains(viewModel.Nome.ToLower()) || x.EmpresaSistema != null && x.EmpresaSistema.Nome.ToLower().Contains(viewModel.Nome.ToLower()));

            if (!string.IsNullOrWhiteSpace(viewModel.RazaoSocial))
                Predicado = Predicado.And(x => x.EmpresaSistema != null && x.EmpresaSistema.RazaoSocial.ToLower().Contains(viewModel.RazaoSocial.ToLower()));

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(x => x.SituacaoValorID == (ESituacaoAnuidadeCobranca)viewModel.SituacaoValorID);

            if (viewModel.SituacaoPostagemValorID.HasValue)
                Predicado = Predicado.And(x => x.UltimaAnuidadeCobrancaNotificacao.Postagem.SituacaoPostagemValorID == viewModel.SituacaoPostagemValorID);

            if (viewModel.Exercicio.HasValue)
                Predicado = Predicado.And(x => x.Exercicios.Any(cp => cp.Exercicio == viewModel.Exercicio && cp.SituacaoValorID == ESituacaoAnuidadeCobrancaExercicio.ATIVO));

            if (viewModel.NovaAcaoValorID.HasValue)
                Predicado = Predicado.And(x => x.NovaAcaoValorID == viewModel.NovaAcaoValorID);

            switch (viewModel.FiltroPesquisaDocumentoAnuidadeCobrancaID)
            {
                case EFiltroPesquisaDocumentoAnuidadeCobranca.Notificação_de_Lançamento_Gerada:
                    Predicado = Predicado.And(x => x.UltimaAnuidadeCobrancaNotificacao != null);
                    break;
                case EFiltroPesquisaDocumentoAnuidadeCobranca.Notificação_de_Lançamento_Aguardando_Assinatura:
                    Predicado = Predicado.And(x => x.UltimaAnuidadeCobrancaNotificacao != null && !x.UltimaAnuidadeCobrancaNotificacao.ProcessoAdmDocumento.DataAssinatura.HasValue);
                    break;
                case EFiltroPesquisaDocumentoAnuidadeCobranca.Notificação_de_Lançamento_Assinada:
                    Predicado = Predicado.And(x => x.UltimaAnuidadeCobrancaNotificacao != null && x.UltimaAnuidadeCobrancaNotificacao.ProcessoAdmDocumento.DataAssinatura.HasValue);
                    break;
                case EFiltroPesquisaDocumentoAnuidadeCobranca.Despacho_de_Cancelamento_Gerado:
                    Predicado = Predicado.And(x => x.UltimaAnuidadeCobrancaDespacho != null && x.UltimaAnuidadeCobrancaDespacho.ProcessoAdmDocumento.DataAssinatura.HasValue);
                    break;
                case EFiltroPesquisaDocumentoAnuidadeCobranca.Despacho_de_Cancelamento_Aguardando_Assinatura:
                    Predicado = Predicado.And(x => x.UltimaAnuidadeCobrancaDespacho != null && !x.UltimaAnuidadeCobrancaDespacho.ProcessoAdmDocumento.DataAssinatura.HasValue);
                    break;
                case EFiltroPesquisaDocumentoAnuidadeCobranca.Despacho_de_Cancelamento_Assinado:
                    Predicado = Predicado.And(x => x.UltimaAnuidadeCobrancaDespacho != null && x.UltimaAnuidadeCobrancaDespacho.ProcessoAdmDocumento.DataAssinatura.HasValue);
                    break;
            }
        }
    }
}