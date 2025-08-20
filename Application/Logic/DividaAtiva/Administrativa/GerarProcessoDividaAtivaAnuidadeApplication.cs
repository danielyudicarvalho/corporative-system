namespace Application.Logic.DividaAtiva.Administrativa
{
    using Application.ViewModel.Anuidade.Cobranca.Divida;
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using global::AutoMapper;
    using Interfaces.Modules.DividaAtiva.Administrativa;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Anuidade.Cobranca.EnviarDividaAtiva;

    public class GerarProcessoDividaAtivaAnuidadeApplication : BaseApplication<DividaAtiva>, IGerarProcessoDividaAtivaAnuidadeApplication
    {
        private readonly IGerarProcessoDividaAtivaAnuidadeService _service;

        public GerarProcessoDividaAtivaAnuidadeApplication(IGerarProcessoDividaAtivaAnuidadeService service)
        {
            _service = service;
        }

        public EnviarDividaAtivaAnuidadeCobrancaViewModel ObterPorIDParaEncaminharParaDividaAtiva(int anuidadeCobrancaID, UsuarioLogado usuarioLogado)
        {
            var anuidadeCobranca = _service.ObterPorIDParaEncaminharParaDividaAtiva(anuidadeCobrancaID, usuarioLogado);

            var viewModel = anuidadeCobranca.EhValido ? Mapper.Map<EnviarDividaAtivaAnuidadeCobrancaViewModel>(anuidadeCobranca) : new EnviarDividaAtivaAnuidadeCobrancaViewModel();

            viewModel.AdicionarMensagens(anuidadeCobranca.ObterMensagens());
            viewModel.EhValido = anuidadeCobranca.EhValido;
            return viewModel;
        }

        public void Gerar(int anuidadeCobrancaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Gerar(anuidadeCobrancaID, usuarioLogado);
        }

        public EnviarDividaAtivaAnuidadeCobrancaViewModel CalcularValorDevidoAnuidade(EnviarDividaAtivaAnuidadeCobrancaViewModel viewModel, int usuarioID)
        {
            if (viewModel == null) return null;

            foreach (var anuidadeCobrancaExercicioViewModel in viewModel.Exercicios)
            {
                var valorCorrigidoAnuidadeEPrescricao = _service.ObterValorCorrigidoAnuidadeEPrescricao(viewModel.AnuidadeCobrancaID, anuidadeCobrancaExercicioViewModel.Exercicio, anuidadeCobrancaExercicioViewModel.ValorDevido, usuarioID);
                anuidadeCobrancaExercicioViewModel.DataPrescricao = valorCorrigidoAnuidadeEPrescricao.DataPrescricao;
                anuidadeCobrancaExercicioViewModel.ValorCorrigido = valorCorrigidoAnuidadeEPrescricao.ValorCorrigido;
            }

            return viewModel;
        }
        

        public ConsultaCobrancaParaEnviarParaDividaAtivaViewModel Gerar(ConsultaCobrancaParaEnviarParaDividaAtivaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            if (!viewModel.Ids.Any()) 
            {
                viewModel.AdicionarQuebraDeRegra("Selecione ao menos uma anuidade para gerar a cobrança em dívida!");
                return viewModel;
            }

            int countSucesso =0, countErro = 0;
           List<string> msgs = new List<string>();

            foreach ( var id in viewModel.Ids)
            {
                Gerar(id, usuarioLogado);

                if (Entidade.EhValido)
                    countSucesso++;
                else
                {
                    countErro++;
                    msgs.Add(Entidade.ObterMensagensPorExtenso());                    
                }
            }

            if (countSucesso > 0)
                viewModel.AdicionarMensagemDeSucesso($"{countSucesso} Dívida(s) cadastrada(s) com sucesso!");

            if (countErro > 0)
                viewModel.AdicionarQuebraDeRegra(string.Join(",", msgs));

            return viewModel;
        }
    }
}