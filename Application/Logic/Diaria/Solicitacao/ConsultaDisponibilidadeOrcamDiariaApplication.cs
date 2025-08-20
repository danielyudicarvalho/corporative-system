namespace Application.Logic.Diaria.Solicitacao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using global::AutoMapper;
    using Interfaces.Modules.Diaria.Solicitacao;
    using LinqKit;
    using System.Collections.Generic;
    using ViewModel.Diaria.Solicitacao.DisponibilidadeOrcam.Manutencao;

    public class ConsultaDisponibilidadeOrcamDiariaApplication : BasePaginacaoPredicadoApplication<ConsultaDisponibilidadeOrcamDiariaViewModel, DiariaSolicitacao>, IConsultaDisponibilidadeOrcamDiariaApplication
    {
        private readonly IDiariaSolicitacaoRepository _repository;

        public ConsultaDisponibilidadeOrcamDiariaApplication(IDiariaSolicitacaoRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaDisponibilidadeOrcamDiariaViewModel ConsultarPaginacao(ConsultaDisponibilidadeOrcamDiariaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Solicitacoes = Mapper.Map<List<ResultadoConsultaDisponibilidadeOrcamDiariaViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.DiariaSolicitacaoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaDisponibilidadeOrcamDiariaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            Predicado = Predicado.And(d => d.SituacaoValorID == ESituacaoDiariaSolicitacao.AGUARDANDO_DISPONIBILIDADE_ORÇAMENTÁRIA);

            if (viewModel == null) return;

            viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo))
                Predicado = Predicado.And(ds => ds.Protocolo.NumeroProtocolo.Equals(viewModel.NumeroProtocolo));

            viewModel.CPFBeneficiario = viewModel.CPFBeneficiario.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CPFBeneficiario))
                Predicado = Predicado.And(ds => ds.PessoaFisica.CpfCnpj.Equals(viewModel.CPFBeneficiario));

            if (!string.IsNullOrWhiteSpace(viewModel.NomeBeneficiario))
                Predicado = Predicado.And(ds => ds.PessoaFisica.Nome.Contains(viewModel.NomeBeneficiario) || ds.Nome.Contains(viewModel.NomeBeneficiario));

            if (viewModel.TipoBeneficiarioValorID.HasValue)
                Predicado = Predicado.And(ds => ds.TipoBeneficiarioValorID == viewModel.TipoBeneficiarioValorID);

            if (viewModel.TipoParticipacaoValorID.HasValue)
                Predicado = Predicado.And(ds => ds.TipoParticipacaoValorID == viewModel.TipoParticipacaoValorID);
        }
    }
}