namespace Application.Logic.Processo.Administrativo.ControlePostagem.Manutencao
{
    using Domain.Logic.ConstantTypes;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.Administrativo.Postagem;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using global::AutoMapper;
    using Interfaces.Modules.Processo.Administrativo.ControlePostagem.Manutencao;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Processo.Administrativo.Postagem.Consulta;

    public class ConsultaControlePostagemProcessoAdmApplication : BasePaginacaoPredicadoApplication<ConsultaProcessoAdmPostagemViewModel, ProcessoAdmPostagem>, IConsultaControlePostagemProcessoAdmApplication
    {
        private readonly IProcessoAdmPostagemRepository _repository;

        public ConsultaControlePostagemProcessoAdmApplication(IProcessoAdmPostagemRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaProcessoAdmPostagemViewModel ConsultarPaginacao(ConsultaProcessoAdmPostagemViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Postagens = Mapper.Map<IEnumerable<ResultadoConsultaProcessoAdmPostagemViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.ProcessoAdmPostagemID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaProcessoAdmPostagemViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            Predicado = Predicado.And(x => x.SituacaoValorID == ESituacaoProcessoAdmPostagem.ATIVO);

            if (viewModel == null) return;

            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo))
            {
                viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();
                var soNumeros = viewModel.NumeroProtocolo.SoNumeros();
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.NumeroProtocolo.Equals(viewModel.NumeroProtocolo) || x.ProcessoAdministrativo.NumeroProtocolo.Equals(soNumeros));
            }

            if (!string.IsNullOrEmpty(viewModel.NumeroAR))
            {
                viewModel.NumeroAR = viewModel.NumeroAR.RemoveMascara();
                Predicado = Predicado.And(x => x.ControleDePostagens.Any(t => t.NumeroAR == viewModel.NumeroAR));
            }

            if (viewModel.NaturezaProcesso.HasValue)
                Predicado = viewModel.NaturezaProcesso == ENaturezaProcessoAdministrativo.Digital ? Predicado.And(x => x.ProcessoAdministrativo.ProtocoloID != null) : Predicado.And(x => x.ProcessoAdministrativo.ProtocoloID == null);

            viewModel.CpfCnpjInteressado = viewModel.CpfCnpjInteressado.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CpfCnpjInteressado))
                Predicado = Predicado.And(x => x.Pessoa.CpfCnpj.Equals(viewModel.CpfCnpjInteressado));

            if (!string.IsNullOrWhiteSpace(viewModel.NomeInteressado))
                Predicado = Predicado.And(x => x.Pessoa.Nome.ToLower().Contains(viewModel.NomeInteressado.ToLower()));

            if (viewModel.DataInicioEmissaoProcesso.HasValue)
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.DataCadastro >= viewModel.DataInicioEmissaoProcesso);

            if (viewModel.DataFinalEmissaoProcesso.HasValue)
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.DataCadastro <= viewModel.DataFinalEmissaoProcesso);

            if (viewModel.DataInicioPostagem.HasValue)
                Predicado = Predicado.And(x => x.UltimoControlePostagem.DataPostagem >= viewModel.DataInicioPostagem);

            if (viewModel.DataFinalPostagem.HasValue)
                Predicado = Predicado.And(x => x.UltimoControlePostagem.DataPostagem <= viewModel.DataFinalPostagem);

            if (viewModel.SituacaoProcesso.HasValue)
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.SituacaoValorID == viewModel.SituacaoProcesso);

            if (viewModel.SituacaoPostagemValorID.HasValue)
                Predicado = Predicado.And(x => x.SituacaoPostagemValorID == viewModel.SituacaoPostagemValorID);

            if (viewModel.UfID.HasValue && !viewModel.MunicipioID.HasValue)
                Predicado = Predicado.And(x => x.UltimoControlePostagem.Municipio.UnidadeFederativaID == (int)viewModel.UfID);

            if (viewModel.MunicipioID.HasValue)
                Predicado = Predicado.And(x => x.UltimoControlePostagem.MunicipioID == viewModel.MunicipioID);

            if (viewModel.MotivoDevolucaoARID.HasValue)
                Predicado = Predicado.And(x => x.UltimoControlePostagem.MotivosDevolucaoAR.Any(u => u.MotivoDevolucaoARID == viewModel.MotivoDevolucaoARID));

            if (viewModel.AreaID.HasValue)
                Predicado = Predicado.And(x => x.AreaCadastroID == viewModel.AreaID);

            if (viewModel.UsuarioCadastroDocumentoID.HasValue)
                Predicado = Predicado.And(x => x.ProcessoAdmDocumento.UsuarioCadastroID == viewModel.UsuarioCadastroDocumentoID);
        }
    }
}