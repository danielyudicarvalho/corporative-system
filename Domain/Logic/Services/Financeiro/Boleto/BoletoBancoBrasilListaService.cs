namespace Domain.Logic.Services.Financeiro.Boleto
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Financeiro.Boleto.BancoBrasil;
    using Entities.Financeiro.Poco.Boleto.BB.Lista;
    using Interfaces.Repository.Modules.Financeiro.Boleto;
    using Interfaces.Service.Modules.Financeiro.Boleto;

    public class BoletoBancoBrasilListaService : BaseService<BoletoBancoBrasilLista>, IBoletoBancoBrasilListaService
    {
        private new readonly IBoletoBancoBrasilListaRepository _repository;

        public BoletoBancoBrasilListaService(IBoletoBancoBrasilListaRepository repository) : base(repository)
        {
            _repository = repository;
        }

        public BoletoBancoBrasilConsultaLista InserirBoletos(RetornoListaBoletosBB retorno, ConsultaListaBoletosBB consulta, UsuarioLogado usuarioLogado)
        {
            var boletoBancoBrasilConsultaLista = new BoletoBancoBrasilConsultaLista(retorno, consulta, usuarioLogado.UsuarioID);
            if (!boletoBancoBrasilConsultaLista.EstadoValido()) return boletoBancoBrasilConsultaLista;

            if (_repository.InserirLista(boletoBancoBrasilConsultaLista.Boletos))
                boletoBancoBrasilConsultaLista.AdicionarMensagemDeSucesso("Boletos inseridos com sucesso!");
            else
                boletoBancoBrasilConsultaLista.AdicionarQuebraDeRegra("Não foi possível inserir os boletos!");

            return boletoBancoBrasilConsultaLista;
        }

        public BoletoBancoBrasilLista MarcarComoProcessadoNaoLiquidado(int boletoBancoBrasilListaID, string mensagem, UsuarioLogado usuarioLogado)
        {
            var boletoLista = _repository.ObterPorID(boletoBancoBrasilListaID);
            if (boletoLista == null)
            {
                boletoLista = new BoletoBancoBrasilLista();
                boletoLista.AdicionarQuebraDeRegra("Boleto não localizado!");
                return boletoLista;
            }

            boletoLista.MarcarComoProcessadoNaoLiquidado(mensagem, usuarioLogado.UsuarioID);
            if (!boletoLista.EhValido) return boletoLista;

            if (_repository.Atualizar(boletoLista))
                boletoLista.AdicionarMensagemDeSucesso("Boleto marcado com processado com sucesso!");
            else
                boletoLista.AdicionarQuebraDeRegra("Não foi possível marcar o boleto como processado!");

            return boletoLista;
        }
    }
}