namespace Application.Logic.Financeiro.Boleto
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Financeiro.Boleto.BancoBrasil;
    using Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Lista;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro.Boleto;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using global::AutoMapper;
    using Interfaces.Modules.Financeiro.Boleto;
    using System.Collections.Generic;
    using ViewModel.Financeiro.Boleto.BancoBrasil;

    public class BoletoBancoBrasilListaApplication : BaseApplication<BoletoBancoBrasilLista>, IBoletoBancoBrasilListaApplication
    {
        private readonly IBoletoBancoBrasilListaService _service;
        private readonly IBoletoBancoBrasilListaRepository _repository;

        public BoletoBancoBrasilListaApplication(IBoletoBancoBrasilListaService service, IBoletoBancoBrasilListaRepository repository)
        {
            _service = service;
            _repository = repository;
        }

        public BoletoBancoBrasilConsultaLista InserirBoletos(RetornoListaBoletosBB retorno, ConsultaListaBoletosBB consulta, UsuarioLogado usuarioLogado)
        {
            return _service.InserirBoletos(retorno, consulta, usuarioLogado);
        }

        public int ObterTotalDeBoletosJaInseridos(ConsultaListaBoletosBB consultaBoleto)
        {
            return _repository.ObterTotalDeBoletosJaInseridos(consultaBoleto);
        }

        public List<ConsultaBoletoAgendadoOuLiquidadoDetalheViewModel> ObterBoletosAgendadosOuLiquidadosNaoProcessados()
        {
            return Mapper.Map<List<ConsultaBoletoAgendadoOuLiquidadoDetalheViewModel>>(_repository.ObterBoletosAgendadosOuLiquidadosNaoProcessados());
        }

        public void MarcarComoProcessadoNaoLiquidado(int boletoBancoBrasilListaID, string mensagem, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.MarcarComoProcessadoNaoLiquidado(boletoBancoBrasilListaID, mensagem, usuarioLogado);
        }
    }
}