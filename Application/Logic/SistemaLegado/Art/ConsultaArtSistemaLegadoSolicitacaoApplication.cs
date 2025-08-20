namespace Application.Logic.SistemaLegado.Art
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.ConstantTypes.Galera;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Galera;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Art;
    using global::AutoMapper;
    using Interfaces.Modules.SistemaLegado.Art;
    using LinqKit;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using ViewModel.Art;
    using static System.DateTime;

    public class ConsultaArtSistemaLegadoSolicitacaoApplication : IConsultaArtSistemaLegadoSolicitacaoApplication
    {
        private readonly IArtSistemaLegadoRepository _repository;
        Expression<Func<ArtSistemaLegado, bool>> _predicadoArt = PredicateBuilder.New<ArtSistemaLegado>();

        public ConsultaArtSistemaLegadoSolicitacaoApplication(IArtSistemaLegadoRepository repository)
        {
            _repository = repository;
        }

        public PesquisaArtViewModel ObterArtsBaixadasParaEfetuarSolicitacao(PesquisaArtViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel.ValidarPesquisaArtSolicitacao(usuarioLogado);

            if (!viewModel.EhValido) return viewModel;

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            _predicadoArt = _predicadoArt.And(a => a.SituacaoAtual == (byte)ESituacaoArtGalera.BAIXADA);

            var arts = _repository.ObterSomenteComPredicado(_predicadoArt).ToList();

            if (arts.Any())
                viewModel.Resultado.AddRange(Mapper.Map<List<ResultadoConsultaArtSolicitacaoViewModel>>(arts));

            return viewModel;
        }

        public PesquisaArtViewModel ObterArtsAtivasParaEfetuarSolicitacao(PesquisaArtViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel.ValidarPesquisaArtSolicitacao(usuarioLogado);

            if (!viewModel.EhValido) return viewModel;

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);
            _predicadoArt = _predicadoArt.And(a => a.SituacaoAtual == (byte)ESituacaoArtGalera.VÁLIDA);

            var arts = _repository.ObterSomenteComPredicado(_predicadoArt);
            if (arts.Any())
                viewModel.Resultado.AddRange(Mapper.Map<List<ResultadoConsultaArtSolicitacaoViewModel>>(arts.ToList()));
            return viewModel;
        }

        private void PrepararParametrosDaConsulta(PesquisaArtViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            _predicadoArt = c => true;

            if (!usuarioLogado.EhFuncionarioDoCrea)
            {
                if (usuarioLogado != null && usuarioLogado.GrupoAcessoID == (int)EGrupoAcesso.EXTERNO)
                    _predicadoArt = _predicadoArt.And(a => a.Profissional.CPF == usuarioLogado.CPF);
                else
                    _predicadoArt = _predicadoArt.And(a => a.EmpresaContratada.CNPJ == usuarioLogado.CNPJ);
            }

            if (viewModel == null) return;

            if (!string.IsNullOrWhiteSpace(viewModel.Numero))
                _predicadoArt = _predicadoArt.And(a => a.NumeroArt == viewModel.Numero);

            viewModel.CpfProfissional = viewModel.CpfProfissional.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CpfProfissional))
                _predicadoArt = _predicadoArt.And(a => a.Profissional.CPF == viewModel.CpfProfissional);

            if (!string.IsNullOrWhiteSpace(viewModel.NomeProfissional))
                _predicadoArt = _predicadoArt.And(a => a.Profissional.Nome.Contains(viewModel.NomeProfissional));

            if (!string.IsNullOrWhiteSpace(viewModel.NomeContratante))
                _predicadoArt = _predicadoArt.And(a => a.Contratante.Contains(viewModel.NomeContratante));

            if (!string.IsNullOrWhiteSpace(viewModel.CpfCnpjContratante))
            {
                viewModel.CpfCnpjContratante = viewModel.CpfCnpjContratante.RemoveMascara();
                _predicadoArt = _predicadoArt.And(a => a.CpfCnpjContratante == viewModel.CpfCnpjContratante);
            }

            if (viewModel.DataConclusaoInicial.HasValue && viewModel.DataConclusaoInicial != MinValue)
            {
                var dtIni = viewModel.DataConclusaoInicial.Value.Date;
                _predicadoArt = _predicadoArt.And(a => a.DataCadastro >= dtIni);
            }

            if (viewModel.DataConclusaoFinal.HasValue && viewModel.DataConclusaoFinal != MinValue)
            {
                var dataFinal = viewModel.DataConclusaoFinal.Value.AddDays(1);
                _predicadoArt = _predicadoArt.And(a => a.DataCadastro < dataFinal);
            }

            if (viewModel.TipoArtValorID.HasValue && viewModel.TipoArtValorID != 0)
            {
                var modelo = viewModel.TipoArtValorID == ETipoArt.MULTIPLA_MENSAL ? EModeloARTGalera.ART_MM : EModeloARTGalera.ART;
                _predicadoArt = _predicadoArt.And(a => a.ModeloArt == modelo);
            }
        }
    }
}