namespace Business.Logic.Atendimento.MontagemProcesso
{
    using Application.ViewModel.Administracao.Servico;
    using Architecture;
    using AutoMapper;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Poco.Atendimento;
    using LinqKit;
    using Repository.Logic.Modules.Administracao;
    using Repository.Logic.Modules.Atendimento;
    using Repository.Logic.Modules.IAdministracao;
    using Repository.Logic.Modules.IAtendimento;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;

    public class ConsultaMontagemProcessoBusiness : BaseBusiness<Solicitacao>
    {
        private readonly ISolicitacaoRepository _repository;
        private readonly IServicoRepository _servicoRepository;
        private Expression<Func<Solicitacao, bool>> _predicado;
        public IQueryable<Solicitacao> Solicitacoes { get; set; }
        public ConsultaSolicitacaoProcesso ConsultaSolicitacaoProcesso { get; set; }

        public ConsultaMontagemProcessoBusiness()
        {
            _repository = new SolicitacaoRepository();
            _servicoRepository = new ServicoRepository();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public List<ServicoViewModel> ObterServicosUtilizados()
        {
            return Mapper.Map<List<ServicoViewModel>>(_servicoRepository.ObterServicosNaSolicitacaoAtendimento());
        }

        public override void ConsultarPaginacao()
        {
            PrepararParametrosDaConsulta();

            QtdtItens = ContarPaginacao();
            QtdPaginas = QtdtItens > (int)ELimite.MAXIMO_POR_PAGINA ? QtdtItens / (int)ELimite.MAXIMO_POR_PAGINA : 0;

            if (QtdtItens % (int)ELimite.MAXIMO_POR_PAGINA > 0) QtdPaginas++;

            if (QtdtItens <= 0) return;

            var inicioPesquisa = PaginaAtual > 0 ? (PaginaAtual - 1) * (int)ELimite.MAXIMO_POR_PAGINA : 0;
            Solicitacoes = _repository.ObterUtlilizandoPredicadoPaginandoDecrescente(_predicado, r => r.SolicitacaoID, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
        }

        protected override int ContarPaginacao()
        {
            return _repository.ContarUtilizandoPredicado(_predicado);
        }

        protected override void PrepararParametrosDaConsulta()
        {
            _predicado = PredicateBuilder.New<Solicitacao>();
            _predicado = c => true;
            _predicado = _predicado.And(d => (d.SituacaoValorID == ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO || !d.Itens.Any() && d.SituacaoValorID == ESituacaoSolicitacao.PAGO) && (d.Processo == null || d.Processo.SituacaoValorID == ESituacaoProcessoAtendimento.PRÉ_CADASTRO));
            // pode não gerar guia // tem solicitacoes que nao geram // tem que estar tudo pago

            var servicosInterrupcao = new[] { EServicoPF.Interrupção_de_Registro.ToInt32(), EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica.ToInt32() };

            _predicado = _predicado.And(d => servicosInterrupcao.Contains(d.ServicoID) || !d.Titulos.Any() || d.Titulos.Where(u => u.SituacaoValorID == ESituacaoTitulo.ATIVO).All(x => x.Saldo <= 0));
            // solicitações que não montam processo
            _predicado = _predicado.And(d => d.ServicoID != (int)EServicoPF.Excepcionalidade);

            ConsultaSolicitacaoProcesso.CpfCnpj = ConsultaSolicitacaoProcesso.CpfCnpj.RemoveMascara();
            if (!string.IsNullOrEmpty(ConsultaSolicitacaoProcesso.CpfCnpj))
                _predicado = _predicado.And(e => e.Pessoa.CpfCnpj == ConsultaSolicitacaoProcesso.CpfCnpj);

            if (!string.IsNullOrEmpty(ConsultaSolicitacaoProcesso.Nome))
                _predicado = _predicado.And(e => e.Pessoa.Nome.Contains(ConsultaSolicitacaoProcesso.Nome));

            if (!string.IsNullOrEmpty(ConsultaSolicitacaoProcesso.NumeroProtocolo))
            {
                ConsultaSolicitacaoProcesso.NumeroProtocolo = ConsultaSolicitacaoProcesso.NumeroProtocolo.RemoveMascara();
                _predicado = _predicado.And(e => e.Protocolo.NumeroProtocolo == ConsultaSolicitacaoProcesso.NumeroProtocolo);
            }

            if (ConsultaSolicitacaoProcesso.ServicoID.HasValue)
            {
                _predicado = _predicado.And(e => e.ServicoID == ConsultaSolicitacaoProcesso.ServicoID);

                if (ConsultaSolicitacaoProcesso.ServicoID.Value == (int)EServicoPF.Registro && ConsultaSolicitacaoProcesso.EhSecai != null)
                {
                    var ehSecai = ConsultaSolicitacaoProcesso.EhSecai == EBoleano.SIM;
                    _predicado = _predicado.And(e => e.Processo is ProcessoPessoaFisica && (e.Processo as ProcessoPessoaFisica).EhSecai == ehSecai);
                }
            }

            if (ConsultaSolicitacaoProcesso.UsuarioMontagemID.HasValue)
                _predicado = _predicado.And(e => e.Processo.UsuarioCadastroID == ConsultaSolicitacaoProcesso.UsuarioMontagemID);

            if (!string.IsNullOrEmpty(ConsultaSolicitacaoProcesso.NumeroRegistro))
                _predicado = _predicado.And(e => e.Pessoa is ProfissionalSistema && (e.Pessoa as ProfissionalSistema).NumeroRegistro == ConsultaSolicitacaoProcesso.NumeroRegistro
                    || e.Processo is ProcessoPessoaFisica && (e.Processo as ProcessoPessoaFisica).NumeroRegistro == ConsultaSolicitacaoProcesso.NumeroRegistro);
        }
    }
}