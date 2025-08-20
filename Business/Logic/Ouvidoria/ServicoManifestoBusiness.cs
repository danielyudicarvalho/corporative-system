namespace Business.Logic.Ouvidoria
{
    using Application.ViewModel.Administracao.Servico;
    using Architecture;
    using AutoMapper;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Ouvidoria;
    using Repository.Logic.Modules.IOuvidoria;
    using Repository.Logic.Modules.Ouvidoria;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class ServicoManifestoBusiness : BaseBusiness<ServicoManifesto>
    {
        private readonly IServicoManifestoRepository _repository;

        private ManifestoBusiness _manifestoBusiness;
        private ManifestoBusiness manifestoBusiness => _manifestoBusiness ?? (_manifestoBusiness = new ManifestoBusiness());

        public IQueryable<Manifesto> Manifestos { get; set; }

        public ServicoManifestoBusiness()
        {
            _repository = new ServicoManifestoRepository();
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

        public IQueryable<Servico> ObterAssuntosAtivos()
        {
            return _repository.ObterSomente(x => x.Servico.SituacaoValorID == ESituacao.ATIVO).Select(x => x.Servico);
        }

        public List<ServicoViewModel> ObterAssuntosServicosCadastradosNoManifesto()
        {
            return Mapper.Map<List<ServicoViewModel>>(manifestoBusiness.ObterTodos().GroupBy(s => s.ServicoIDAssunto).ToList().Select(s => s.First().ServicoAssunto).OrderBy(s => s.Descricao));
        }

        public List<ServicoViewModel> ObterAssuntosServicosCadastradosNoManifestoPorInteressado(UsuarioLogado usuarioLogado)
        {
            return Mapper.Map<List<ServicoViewModel>>(manifestoBusiness.ObterTodosPorInteressado(usuarioLogado).GroupBy(s => s.ServicoIDAssunto).ToList().Select(s => s.First().ServicoAssunto).OrderBy(s => s.Descricao));
        }
    }
}