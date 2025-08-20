namespace Business.Logic.Galera
{
    using Application.ViewModel.Art.Visualizar;
    using Architecture;
    using AutoMapper;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Galera;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Galera;
    using LinqKit;
    using Repository.Logic.Modules.Galera;
    using Repository.Logic.Modules.IGalera;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;

    public class ConsultaArtGaleraFiscalizacaoBusiness : BaseBusiness<ConsultaArtFiscalizacao>
    {
        private IArtGaleraRepository _repository;
        private Expression<Func<ArtSistemaLegado, bool>> _predicado;

        protected IArtGaleraRepository repository => _repository ?? (_repository = new ArtGaleraRepository());

        public List<VisualizarArtViewModel> Arts { get; set; } = new List<VisualizarArtViewModel>();

        public override void ConsultarPaginacao()
        {
            Consultar(ELimite.MAXIMO_POR_PAGINA);
        }

        public void ConsultarPaginacaoModal()
        {
            Consultar(ELimite.MINIMO_POR_PAGINA);
        }

        private void Consultar(ELimite limite)
        {
            LimitePorPagina = (int)limite;
            PrepararParametrosDaConsulta();

            QtdtItens = ContarPaginacao();
            QtdPaginas = QtdtItens > LimitePorPagina ? QtdtItens / LimitePorPagina : 0;

            if (QtdtItens % LimitePorPagina > 0) QtdPaginas++;

            if (QtdtItens <= 0) return;

            var inicioPesquisa = PaginaAtual > 0 ? (PaginaAtual - 1) * LimitePorPagina : 0;
            Arts = Mapper.Map<List<VisualizarArtViewModel>>(repository.ObterUtlilizandoPredicadoPaginandoDecrescente(_predicado, r => r.NumeroArtVinculada, inicioPesquisa, LimitePorPagina).ToList().Select(art => art.CopiarArt()));
        }

        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(_predicado);
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            _predicado = PredicateBuilder.New<ArtSistemaLegado>();
            if (Entidade == null) return;

            var situacoesPermitidas = new[] { (byte)ESituacaoArtGalera.VÁLIDA, (byte)ESituacaoArtGalera.BAIXADA }.AsEnumerable();
            var situacaoConsultaArt = Entidade.SituacaoValorID.HasValue ? Entidade.SituacaoValorID == ESituacaoART.BAIXADA ? (byte)ESituacaoArtGalera.BAIXADA : (byte)ESituacaoArtGalera.VÁLIDA : (byte?)null;
            _predicado = c => true;
            _predicado = situacaoConsultaArt.HasValue ? _predicado.And(a => a.SituacaoAtual == situacaoConsultaArt) : _predicado.And(a => situacoesPermitidas.Contains(a.SituacaoAtual));

            if (!string.IsNullOrEmpty(Entidade.NumeroART))
                _predicado = _predicado.And(a => a.NumeroArt.Equals(Entidade.NumeroART));

            if (Entidade.DataInicioEmissao != null)
                _predicado = _predicado.And(a => a.DataCadastro >= Entidade.DataInicioEmissao);

            if (Entidade.DataFinalEmissao != null)
            {
                var dataFim = Entidade.DataFinalEmissao.Value.AddDays(1);
                _predicado = _predicado.And(a => a.DataCadastro <= dataFim);
            }

            Entidade.CpfProfissional = Entidade.CpfProfissional.RemoveMascara();
            if (!string.IsNullOrEmpty(Entidade.CpfProfissional))
                _predicado = _predicado.And(a => a.Profissional.CPF.Contains(Entidade.CpfProfissional));

            if (!string.IsNullOrEmpty(Entidade.NomeProfissional))
                _predicado = _predicado.And(a => a.Profissional.Nome.Contains(Entidade.NomeProfissional));

            if (!string.IsNullOrEmpty(Entidade.NumeroRegistroVisto))
                _predicado = _predicado.And(a => a.Profissional.NumeroRegistro.Contains(Entidade.NumeroRegistroVisto) || a.Profissional.NumeroVisto.Contains(Entidade.NumeroRegistroVisto));

            // enderecos
            Entidade.CEPObraServico = Entidade.CEPObraServico.RemoveMascara();

            if (!string.IsNullOrEmpty(Entidade.CEPObraServico))
                _predicado = _predicado.And(a => a.CepObra.Equals(Entidade.CEPObraServico));

            if (!string.IsNullOrEmpty(Entidade.LogradouroObraServico))
                _predicado = _predicado.And(a => a.LogradouroObra.Equals(Entidade.LogradouroObraServico));

            Entidade.CpfCnpjContratante = Entidade.CpfCnpjContratante.RemoveMascara();
            if (!string.IsNullOrEmpty(Entidade.CpfCnpjContratante))
                _predicado = _predicado.And(a => a.CpfCnpjContratante.Equals(Entidade.CpfCnpjContratante));

            if (!string.IsNullOrEmpty(Entidade.NomeContratante))
                _predicado = _predicado.And(a => a.Contratante.Contains(Entidade.NomeContratante));

            Entidade.CnpjEmpresaContratada = Entidade.CnpjEmpresaContratada.RemoveMascara();
            if (!string.IsNullOrEmpty(Entidade.CnpjEmpresaContratada))
                _predicado = _predicado.And(a => a.EmpresaContratada.CNPJ.Contains(Entidade.CnpjEmpresaContratada));

            if (!string.IsNullOrEmpty(Entidade.NomeEmpresaContratada))
                _predicado = _predicado.And(a => a.EmpresaContratada.RazaoSocial.Contains(Entidade.NomeEmpresaContratada) || a.EmpresaContratada.NomeFantasia.Contains(Entidade.NomeEmpresaContratada));
        }
    }
}