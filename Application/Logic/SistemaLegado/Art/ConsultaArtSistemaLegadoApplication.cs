namespace Application.Logic.SistemaLegado.Art
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Galera;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Galera;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Art;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Cadastro;
    using global::AutoMapper;
    using Interfaces.Modules.SistemaLegado.Art;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.SistemaLegado.Art.Manutencao;
    using ViewModel.SistemaLegado.Art.Visualizar;

    public class ConsultaArtSistemaLegadoApplication : BasePaginacaoPredicadoApplication<ConsultaArtSistemaLegadoViewModel, ArtSistemaLegado>, IConsultaArtSistemaLegadoApplication
    {
        private readonly IArtSistemaLegadoRepository _repository;
        private readonly IProfissionalSistemaLegadoRepository _profissionalSistemaLegadoRepository;
        private readonly IEmpresaSistemaLegadoRepository _empresaSistemaLegadoRepository;

        public ConsultaArtSistemaLegadoApplication(IArtSistemaLegadoRepository repository, IProfissionalSistemaLegadoRepository profissionalSistemaLegadoRepository,
            IEmpresaSistemaLegadoRepository empresaSistemaLegadoRepository)
        {
            _repository = repository;
            _profissionalSistemaLegadoRepository = profissionalSistemaLegadoRepository;
            _empresaSistemaLegadoRepository = empresaSistemaLegadoRepository;
        }

        public new ConsultaArtSistemaLegadoViewModel ConsultarPaginacao(ConsultaArtSistemaLegadoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            var arts = _repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.NumeroArt, viewModel.InicioPesquisa, QuantidadePorPagina).ToList();
            arts.ForEach(PreencherRelacionamentosArtGaleraPoco);

            viewModel.Arts = Mapper.Map<List<ResultadoConsultaArtSistemaLegadoViewModel>>(arts);
            return viewModel;
        }

        public ConsultaPublicaArtSistemaLegadoViewModel ObterPorCodigoVerificacaoParaExibicaoNaConsultaPublica(ConsultaPublicaArtSistemaLegadoViewModel viewModel)
        {
            viewModel.ValidaConsultaPublica();
            if (!viewModel.EhValido) return viewModel;

            var art = _repository.ObterPorCodigoVerificacao(viewModel.CodigoVerificacao);
            if (art == null || !new[] { (byte)ESituacaoArtGalera.VÁLIDA, (byte)ESituacaoArtGalera.BAIXADA }.Contains(art.SituacaoAtual)) return viewModel;

            viewModel.ART = Mapper.Map<VisualizarArtSistemaLegadoViewModel>(art);
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaArtSistemaLegadoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            if (!usuarioLogado.EhFuncionarioDoCrea)
            {
                if(usuarioLogado.PessoaJuridicaID.HasValue)
                    Predicado = Predicado.And(x => x.EmpresaContratada.CNPJ == usuarioLogado.CNPJ && ((byte)ESituacaoArtGalera.BAIXADA == x.SituacaoAtual || (byte)ESituacaoArtGalera.VÁLIDA == x.SituacaoAtual));
                else
                    Predicado = Predicado.And(x => x.Profissional.CPF == usuarioLogado.CPF && ((byte)ESituacaoArtGalera.BAIXADA == x.SituacaoAtual || (byte)ESituacaoArtGalera.VÁLIDA == x.SituacaoAtual));
            }
            if (viewModel == null) return;

            viewModel.CpfProfissional = viewModel.CpfProfissional.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CpfProfissional))
                Predicado = Predicado.And(x => x.Profissional.CPF == viewModel.CpfProfissional);

            if (!string.IsNullOrWhiteSpace(viewModel.NomeProfissional))
                Predicado = Predicado.And(x => x.Profissional.Nome.Contains(viewModel.NomeProfissional));

            if (!string.IsNullOrWhiteSpace(viewModel.NumeroRegistroVistoProfissional))
                Predicado = Predicado.And(x => x.Profissional.NumeroRegistro.Contains(viewModel.NumeroRegistroVistoProfissional) || x.Profissional.NumeroVisto.Contains(viewModel.NumeroRegistroVistoProfissional));

            if (!string.IsNullOrWhiteSpace(viewModel.Numero))
                Predicado = Predicado.And(x => x.NumeroArt == viewModel.Numero);

            viewModel.CpfCnpjContratante = viewModel.CpfCnpjContratante.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CpfCnpjContratante))
                Predicado = Predicado.And(x => x.CpfCnpjContratante == viewModel.CpfCnpjContratante);

            if (!string.IsNullOrWhiteSpace(viewModel.NomeContratante))
                Predicado = Predicado.And(x => x.Contratante.Contains(viewModel.NomeContratante));

            viewModel.CpfCnpjProprietario = viewModel.CpfCnpjProprietario.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CpfCnpjProprietario))
                Predicado = Predicado.And(x => x.CpfCnpjProprietario == viewModel.CpfCnpjProprietario);

            if (!string.IsNullOrWhiteSpace(viewModel.NomeProprietario))
                Predicado = Predicado.And(x => x.NomeProprietario.Contains(viewModel.NomeProprietario));

            if (viewModel.TipoArtValorID.HasValue)
                Predicado = Predicado.And(x => x.TipoArt == viewModel.TipoArtValorID);

            if (viewModel.ModeloArtValorID.HasValue)
                Predicado = Predicado.And(x => x.ModeloArt == viewModel.ModeloArtValorID);

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(x => x.SituacaoAtual == (byte)viewModel.SituacaoValorID);

            if (viewModel.SituacaoValorIDPesquisaProfissional.HasValue)
                Predicado = Predicado.And(x => x.SituacaoAtual == (byte)viewModel.SituacaoValorIDPesquisaProfissional);

            viewModel.CnpjEmpresaContratada = viewModel.CnpjEmpresaContratada.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CnpjEmpresaContratada))
                Predicado = Predicado.And(x => x.EmpresaContratada.CNPJ == viewModel.CnpjEmpresaContratada);

            if (!string.IsNullOrWhiteSpace(viewModel.RazaoSocialEmpresaContratada))
                Predicado = Predicado.And(x => x.EmpresaContratada.RazaoSocial.Contains(viewModel.RazaoSocialEmpresaContratada));

            if (viewModel.SistemaValorID.HasValue)
                Predicado = Predicado.And(x => x.Sistema == viewModel.SistemaStr);
        }

        private void PreencherRelacionamentosArtGaleraPoco(ArtSistemaLegado art)
        {
            art.Profissional = _profissionalSistemaLegadoRepository.ObterPorID(art.ProfissionalID);
            art.EmpresaContratada = art.EmpresaID > 0 ? _empresaSistemaLegadoRepository.ObterPorID(art.EmpresaID) : null;
        }
    }
}