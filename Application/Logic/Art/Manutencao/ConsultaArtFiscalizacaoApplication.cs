namespace Application.Logic.Art.Manutencao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.ConstantTypes.Galera;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Galera;
    using Domain.Logic.Interfaces.Repository.Modules.Art;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Art;
    using global::AutoMapper;
    using Interfaces.Modules.Art;
    using LinqKit;
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using System.Linq.Expressions;
    using ViewModel.Art.Visualizar;
    using ViewModel.Fiscalizacao.FichaVisita;
    using static System.DateTime;

    public class ConsultaArtFiscalizacaoApplication : BasePaginacaoPredicadoApplication<PesquisarModalArtViewModel, Art>, IConsultaArtFiscalizacaoApplication
    {
        private readonly IArtRepository _repository;
        private readonly IArtSistemaLegadoRepository _artSistemaLegadoRepository;
        private Expression<Func<ArtSistemaLegado, bool>> _predicadoArtGalera;

        public ConsultaArtFiscalizacaoApplication(IArtRepository repository, IArtSistemaLegadoRepository artSistemaLegadoRepository)
        {
            _repository = repository;
            _artSistemaLegadoRepository = artSistemaLegadoRepository;
        }

        public new PesquisarModalArtViewModel ConsultarPaginacao(PesquisarModalArtViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            return ConsultarPaginacao(usuarioLogado, viewModel);
        }

        public PesquisarModalArtViewModel ConsultarPaginacaoModal(PesquisarModalArtViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            QuantidadePorPagina = (int)ELimite.MINIMO_POR_PAGINA;
            return ConsultarPaginacao(usuarioLogado, viewModel);
        }

        public PesquisarModalArtViewModel ConsultarPaginacaoModalArtGaleraAtividade(PesquisarModalArtViewModel viewModel)
        {
            PrepararParametrosDaConsultaArtGalera(viewModel);
            if (!viewModel.EhValido) return viewModel;

            viewModel.QtdItens = _artSistemaLegadoRepository.ContarUtilizandoPredicado(_predicadoArtGalera);
            viewModel.QtdPaginas = viewModel.QtdItens > QuantidadePorPagina ? viewModel.QtdItens / QuantidadePorPagina : 0;

            if (viewModel.QtdItens % QuantidadePorPagina > 0) viewModel.QtdPaginas++;

            if (viewModel.QtdItens <= 0) return viewModel;

            var inicioPesquisa = viewModel.PaginaAtual > 0 ? (viewModel.PaginaAtual - 1) * QuantidadePorPagina : 0;
            viewModel.ARTs = Mapper.Map<List<VisualizarArtViewModel>>(_artSistemaLegadoRepository.ObterUtlilizandoPredicadoPaginandoCrescente(_predicadoArtGalera, a => a.NumeroArt, inicioPesquisa, QuantidadePorPagina).ToList().Select(a => a.CopiarArt()).ToList());
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(PesquisarModalArtViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var situacoesPermitidas = new[] { ESituacaoART.ATIVA, ESituacaoART.BAIXADA };
            var data = Today.AddDays(10);

            Predicado = p => true;
            Predicado = Predicado.And(a => a.DataConclusao.HasValue);
            Predicado = viewModel.SituacaoValorID.HasValue ? Predicado.And(a => a.SituacaoValorID == (ESituacaoART)viewModel.SituacaoValorID) : Predicado.And(a => situacoesPermitidas.Contains(a.SituacaoValorID) || a.SituacaoValorID == ESituacaoART.CONCLUÍDA && DbFunctions.TruncateTime(a.DataConclusao).Value <= data);

            if (viewModel.ArtsExcecao.Any())
                Predicado = Predicado.And(a => viewModel.ArtsExcecao.All(num => a.Numero != num));

            viewModel.NumeroART = viewModel.NumeroART.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.NumeroART))
                Predicado = Predicado.And(a => a.Numero.StartsWith(viewModel.NumeroART));

            if (viewModel.DataInicioEmissao.HasValue)
                Predicado = Predicado.And(a => DbFunctions.TruncateTime(a.DataConclusao).Value >= viewModel.DataInicioEmissao);

            if (viewModel.DataFinalEmissao.HasValue)
                Predicado = Predicado.And(a => DbFunctions.TruncateTime(a.DataConclusao).Value <= viewModel.DataFinalEmissao);

            viewModel.CpfProfissional = viewModel.CpfProfissional.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.CpfProfissional))
                Predicado = Predicado.And(a => a.Profissional.CpfCnpj == viewModel.CpfProfissional || a.CpfProfissional == viewModel.CpfProfissional);

            if (!string.IsNullOrEmpty(viewModel.NomeProfissional))
                Predicado = Predicado.And(a => a.Profissional.Nome.Contains(viewModel.NomeProfissional) || a.NomeProfissional.Contains(viewModel.NomeProfissional));

            if (!string.IsNullOrEmpty(viewModel.NumeroRegistroVisto))
                Predicado = Predicado.And(a => a.Profissional.NumeroRegistro.StartsWith(viewModel.NumeroRegistroVisto) || a.Profissional.NumeroVisto.StartsWith(viewModel.NumeroRegistroVisto) || a.NumeroRegistroProfissional.StartsWith(viewModel.NumeroRegistroVisto) || a.NumeroVistoProfissional.StartsWith(viewModel.NumeroRegistroVisto));

            // enderecos
            viewModel.CEPObraServico = viewModel.CEPObraServico.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.CEPObraServico))
                Predicado = Predicado.And(x => x.TipoArtValorID == ETipoArt.OBRA_SERVIÇO && x.Contratantes.Any(c => c.ObraServicoArt.Enderecos.Any(e => e.Cep == viewModel.CEPObraServico))
                    || x.TipoArtValorID == ETipoArt.MULTIPLA_MENSAL && x.Contratantes.Any(c => c.EnderecoArt.Cep == viewModel.CEPObraServico)
                    || x.TipoArtValorID == ETipoArt.CARGO__FUNÇÃO && x.Contratantes.Any(c => c.VinculoContratual.EnderecoArt.Cep == viewModel.CEPObraServico));

            if (viewModel.MunicipioObraServicoID.HasValue)
                Predicado = Predicado.And(x => x.TipoArtValorID == ETipoArt.OBRA_SERVIÇO && x.Contratantes.Any(c => c.ObraServicoArt.Enderecos.Any(e => e.MunicipioID == viewModel.MunicipioObraServicoID))
                    || x.TipoArtValorID == ETipoArt.MULTIPLA_MENSAL && x.Contratantes.Any(c => c.EnderecoArt.MunicipioID == viewModel.MunicipioObraServicoID)
                    || x.TipoArtValorID == ETipoArt.CARGO__FUNÇÃO && x.Contratantes.Any(c => c.VinculoContratual.EnderecoArt.MunicipioID == viewModel.MunicipioObraServicoID));

            if (!string.IsNullOrEmpty(viewModel.LogradouroObraServico))
                Predicado = Predicado.And(x => x.TipoArtValorID == ETipoArt.OBRA_SERVIÇO && x.Contratantes.Any(c => c.ObraServicoArt.Enderecos.Any(e => e.Logradouro.Contains(viewModel.LogradouroObraServico)))
                    || x.TipoArtValorID == ETipoArt.MULTIPLA_MENSAL && x.Contratantes.Any(c => c.EnderecoArt.Logradouro.Contains(viewModel.LogradouroObraServico))
                    || x.TipoArtValorID == ETipoArt.CARGO__FUNÇÃO && x.Contratantes.Any(c => c.VinculoContratual.EnderecoArt.Logradouro.Contains(viewModel.LogradouroObraServico)));


            if (!string.IsNullOrEmpty(viewModel.BairroObraServico))
                Predicado = Predicado.And(x => x.TipoArtValorID == ETipoArt.OBRA_SERVIÇO && x.Contratantes.Any(c => c.ObraServicoArt.Enderecos.Any(e => e.Bairro.Contains(viewModel.BairroObraServico)))
                                               || x.TipoArtValorID == ETipoArt.MULTIPLA_MENSAL && x.Contratantes.Any(c => c.EnderecoArt.Bairro.Contains(viewModel.BairroObraServico))
                                               || x.TipoArtValorID == ETipoArt.CARGO__FUNÇÃO && x.Contratantes.Any(c => c.VinculoContratual.EnderecoArt.Bairro.Contains(viewModel.BairroObraServico)));


            viewModel.CpfCnpjContratante = viewModel.CpfCnpjContratante.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.CpfCnpjContratante))
                Predicado = Predicado.And(a => a.Contratantes.Any(c => c.CpfCnpjContratante.StartsWith(viewModel.CpfCnpjContratante)));

            if (!string.IsNullOrEmpty(viewModel.NomeContratante))
                Predicado = Predicado.And(a => a.Contratantes.Any(c => c.NomeContratante.Contains(viewModel.NomeContratante)));

            viewModel.CnpjEmpresaContratada = viewModel.CnpjEmpresaContratada.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.CnpjEmpresaContratada))
                Predicado = Predicado.And(a => a.EmpresaContratada.CpfCnpj == viewModel.CnpjEmpresaContratada || a.CnpjEmpresaContratada == viewModel.CnpjEmpresaContratada);

            if (!string.IsNullOrEmpty(viewModel.NomeEmpresaContratada))
                Predicado = Predicado.And(a => a.EmpresaContratada.Nome.Contains(viewModel.NomeEmpresaContratada) || a.EmpresaContratada.RazaoSocial.Contains(viewModel.NomeEmpresaContratada) || a.NomeEmpresaContratada.Contains(viewModel.NomeEmpresaContratada) || a.RazaoSocialEmpresaContratada.Contains(viewModel.NomeEmpresaContratada));
        }

        private PesquisarModalArtViewModel ConsultarPaginacao(UsuarioLogado usuarioLogado, PesquisarModalArtViewModel viewModel)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.ARTs = Mapper.Map<List<VisualizarArtViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, a => a.Numero, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }
        private void PrepararParametrosDaConsultaArtGalera(PesquisarModalArtViewModel viewModel)
        {
            viewModel = viewModel ?? new PesquisarModalArtViewModel();
            if (string.IsNullOrEmpty(viewModel.NomeProfissional.RemoveMascara()) && string.IsNullOrEmpty(viewModel.CpfProfissional.RemoveMascara()))
            {
                viewModel.AdicionarQuebraDeRegra("Informe ao menos o nome ou cpf do profissional!");
                return;
            }

            var situacoesPermitidas = new[] { (byte)ESituacaoArtGalera.VÁLIDA, (byte)ESituacaoArtGalera.BAIXADA }.AsEnumerable();
            var situacaoConsultaArt = viewModel.SituacaoValorID.HasValue ? viewModel.SituacaoValorID == ESituacaoARTFiltroPesquisa.BAIXADA ? (byte)ESituacaoArtGalera.BAIXADA : (byte)ESituacaoArtGalera.VÁLIDA : (byte?)null;

            _predicadoArtGalera = c => true;
            _predicadoArtGalera = situacaoConsultaArt.HasValue ? _predicadoArtGalera.And(a => a.SituacaoAtual == situacaoConsultaArt) : _predicadoArtGalera.And(a => situacoesPermitidas.Contains(a.SituacaoAtual));

            foreach (var numeroArt in viewModel.ArtsExcecao)
                _predicadoArtGalera = _predicadoArtGalera.And(a => a.NumeroArt != numeroArt);

            viewModel.NumeroART = viewModel.NumeroART.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.NumeroART))
                _predicadoArtGalera = _predicadoArtGalera.And(a => a.NumeroArt.StartsWith(viewModel.NumeroART));

            if (viewModel.DataInicioEmissao.HasValue)
                _predicadoArtGalera = _predicadoArtGalera.And(a => a.DataCadastro != MinValue && viewModel.DataInicioEmissao >= DbFunctions.TruncateTime(a.DataCadastro).Value);

            if (viewModel.DataFinalEmissao.HasValue)
                _predicadoArtGalera = _predicadoArtGalera.And(a => a.DataCadastro != MinValue && DbFunctions.TruncateTime(a.DataCadastro).Value <= viewModel.DataFinalEmissao);

            viewModel.CpfProfissional = viewModel.CpfProfissional.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.CpfProfissional))
                _predicadoArtGalera = _predicadoArtGalera.And(a => a.Profissional.CPF.StartsWith(viewModel.CpfProfissional));

            if (!string.IsNullOrEmpty(viewModel.NomeProfissional))
                _predicadoArtGalera = _predicadoArtGalera.And(a => a.Profissional.Nome.Contains(viewModel.NomeProfissional));

            if (!string.IsNullOrEmpty(viewModel.NumeroRegistroVisto) && string.IsNullOrEmpty(viewModel.CpfProfissional))
                _predicadoArtGalera = _predicadoArtGalera.And(a => a.Profissional.NumeroRegistro.StartsWith(viewModel.NumeroRegistroVisto) || a.Profissional.NumeroVisto.StartsWith(viewModel.NumeroRegistroVisto));

            if (!string.IsNullOrEmpty(viewModel.LogradouroObraServico))
                _predicadoArtGalera = _predicadoArtGalera.And(a => a.LogradouroObra.Contains(viewModel.LogradouroObraServico));

            viewModel.CEPObraServico = viewModel.CEPObraServico.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.CEPObraServico))
                _predicadoArtGalera = _predicadoArtGalera.And(a => a.CepObra.Contains(viewModel.CEPObraServico));

            viewModel.CpfCnpjContratante = viewModel.CpfCnpjContratante.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.CpfCnpjContratante))
                _predicadoArtGalera = _predicadoArtGalera.And(a => a.CpfCnpjContratante.StartsWith(viewModel.CpfCnpjContratante));

            if (!string.IsNullOrEmpty(viewModel.NomeContratante))
                _predicadoArtGalera = _predicadoArtGalera.And(a => a.Contratante.Contains(viewModel.NomeContratante));
        }
    }
}