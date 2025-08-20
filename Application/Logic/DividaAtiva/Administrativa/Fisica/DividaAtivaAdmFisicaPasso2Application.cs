namespace Application.Logic.DividaAtiva.Administrativa.Fisica
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva;
    using global::AutoMapper;
    using System;
    using ViewModel.DividaAtiva.Administrativa.Passo2;

    public partial class DividaAtivaAdmFisicaApplication
    {
        public DividaAtivaFisicaPasso2ViewModel ObterParaInformarDadosPasso2(int dividaAtivaID)
        {
            Entidade = _service.ObterParaInformarDadosPasso1Ou2(dividaAtivaID);

            var viewModel = Mapper.Map<DividaAtivaFisicaPasso2ViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public DividaAtivaAnuidadeFisicaPasso2ViewModel ConfigurarValoresDataPrescricaoAnuidadePasso2(DividaAtivaAnuidadeFisicaPasso2ViewModel viewModel)
        {
            var dividaAtivaAnuidade = _service.ConfigurarValoresPasso2(viewModel.ExercicioAnuidade, viewModel.ValorDevidoAnuidade, viewModel.DataRecebimento);

            viewModel.DataPrescricao = dividaAtivaAnuidade.DataPrescricao;
            viewModel.ValorCorrigido = dividaAtivaAnuidade.ValorCorrigido;
            viewModel.EhValido = dividaAtivaAnuidade.EhValido;
            viewModel.AdicionarMensagens(dividaAtivaAnuidade.ObterMensagens());
            return viewModel;
        }

        public decimal ObterValorAnuidadePasso2(int dividaAtivaID, int exercicio)
        {
            return _service.ObterValorAnuidadePasso2(dividaAtivaID, exercicio);
        }

        public DividaAtivaFisicaPasso2ViewModel SalvarDadosPasso2(DividaAtivaFisicaPasso2ViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.SalvarDadosPasso2(Mapper.Map<DividaAtiva>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public DateTime CalcularDataTermoInicialPasso2(DateTime data)
        {
            return _service.CalcularDataTermoInicialPasso2(data);
        }

        public decimal CalcularValorAtualizadoMultaAIPasso2(DateTime dataTermoInicial, DateTime dataAutuacao, decimal valorMulta)
        {
            return _service.CalcularValorAtualizadoMultaAIPasso2(dataTermoInicial, dataAutuacao, valorMulta);
        }
    }
}