namespace Application.Logic.Processo.Administrativo.Manutencao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using global::AutoMapper;
    using Interfaces.Modules.Processo.Administrativo.Manutencao;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Processo.Administrativo.Manutencao;

    public class ConsultaProcessoAdministrativoApplication : BasePaginacaoPredicadoApplication<ConsultaProcessoAdministrativoViewModel, ProcessoAdministrativo>, IConsultaProcessoAdministrativoApplication
    {
        private readonly IProcessoAdministrativoRepository _repository;

        public ConsultaProcessoAdministrativoApplication(IProcessoAdministrativoRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaProcessoAdministrativoViewModel ConsultarPaginacao(ConsultaProcessoAdministrativoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Processos = Mapper.Map<IEnumerable<ResultadoConsultaProcessoAdministrativoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.ProcessoAdministrativoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaProcessoAdministrativoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (viewModel == null) return;

            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo))
            {
                var numeroProtocoloSemMascara = viewModel.NumeroProtocolo.RemoveMascara();
                var soNumeros = viewModel.NumeroProtocolo.SoNumeros();
                Predicado = Predicado.And(x => x.NumeroProtocolo.Equals(viewModel.NumeroProtocolo) || x.NumeroProtocolo.Equals(soNumeros) || x.NumeroProtocolo.Equals(numeroProtocoloSemMascara));
            }

            viewModel.CpfCnpjInteressado = viewModel.CpfCnpjInteressado.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CpfCnpjInteressado))
                Predicado = Predicado.And(x => x.Interessados.Any(i => i.CpfCnpj.Equals(viewModel.CpfCnpjInteressado) && i.SituacaoValorID == ESituacao.ATIVO));

            if (!string.IsNullOrWhiteSpace(viewModel.Assunto))
                Predicado = Predicado.And(x => x.Assunto.ToLower().Contains(viewModel.Assunto.ToLower()));

            if (!string.IsNullOrWhiteSpace(viewModel.NomeInteressado))
                Predicado = Predicado.And(x => x.Interessados.Any(i => i.Nome.ToLower().Contains(viewModel.NomeInteressado.ToLower())));

            if (viewModel.ServicoID.HasValue)
                Predicado = Predicado.And(x => x.ServicoID == viewModel.ServicoID);

            if (viewModel.SituacaoProcesso.HasValue)
                Predicado = Predicado.And(x => x.SituacaoValorID == viewModel.SituacaoProcesso);

            if (viewModel.AreaOrigemID.HasValue)
                Predicado = Predicado.And(x => x.AreaOrigemID == viewModel.AreaOrigemID);

            if (viewModel.AreaAtualID.HasValue)
                Predicado = Predicado.And(x => x.AreaAtualID == viewModel.AreaAtualID);

            if (viewModel.AreaInteressadaID.HasValue)
                Predicado = Predicado.And(x => x.AreaInteressadaID == viewModel.AreaInteressadaID);

            if (viewModel.NaturezaProcesso.HasValue)
                Predicado = viewModel.NaturezaProcesso == ENaturezaProcessoAdministrativo.Digital ? Predicado.And(x => x.ProtocoloID != null) : Predicado.And(x => x.ProtocoloID == null);

            if (viewModel.NivelAcessoValorID.HasValue)
                Predicado = Predicado.And(x => x.NivelAcessoValorID == viewModel.NivelAcessoValorID);

            if (viewModel.UsuarioAtribuicaoID.HasValue)
                Predicado = Predicado.And(x => x.UsuarioAtribuicaoID == viewModel.UsuarioAtribuicaoID);

            if (viewModel.ClassificacaoProcessoAdmID.HasValue)
                Predicado = Predicado.And(x => x.ClassificacaoProcessoAdmID == viewModel.ClassificacaoProcessoAdmID);

            if (viewModel.AguardandoRecebimento.HasValue)
                Predicado = Predicado.And(x => viewModel.AguardandoRecebimento == EBoleano.SIM ? !x.UsuarioRecebimentoAtualID.HasValue : x.UsuarioRecebimentoAtualID.HasValue);

            if (viewModel.DataInicio.HasValue)
                Predicado = Predicado.And(x => x.DataCadastro >= viewModel.DataInicio);
            if (viewModel.DataFim.HasValue)
            {
                var dataFim = viewModel.DataFim.Value.AddDays(1);
                Predicado = Predicado.And(x => x.DataCadastro < dataFim);
            }
        }
    }
}