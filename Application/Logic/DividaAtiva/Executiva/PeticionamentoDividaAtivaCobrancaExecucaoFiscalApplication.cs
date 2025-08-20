namespace Application.Logic.DividaAtiva.Executiva
{
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using global::AutoMapper;
    using System.Linq;
    using ViewModel.DividaAtiva.Executiva.Peticionamento;

    public partial class DividaAtivaCobrancaExecucaoFiscalApplication
    {
        public GerarPeticionamentoDividaAtivaExecutivaViewModel ObterParaGerarPeticionamento(int dividaAtivaCobrancaExecucaoFiscalID)
        {
            Entidade = _service.ObterPorID(dividaAtivaCobrancaExecucaoFiscalID);

            var viewModel = Mapper.Map<GerarPeticionamentoDividaAtivaExecutivaViewModel>(Entidade);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public GerarPeticionamentoDividaAtivaExecutivaViewModel GerarPeticionamento(GerarPeticionamentoDividaAtivaExecutivaViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarPeticionamento(viewModel.DividaAtivaCobrancaExecucaoFiscalID, Mapper.Map<Anexo>(viewModel.Anexo), nomeDoBancoArquivoAtivo, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public EmissorDeRelatorio EmitirRelatorioPeticionamento(GerarPeticionamentoDividaAtivaExecutivaViewModel viewModel)
        {
            var relatorio = new EmissorDeRelatorio
            {
                Formato = EFormatoImpressao.PDF,
                Arquivo = "DividaAtiva/Executiva/Peticao"
            };

            if (viewModel.DividaAtivaCobrancaExecucaoFiscalID >= 0)
                relatorio.AdicionarParametro("DividaAtivaCobrancaExecucaoFiscalID", viewModel.DividaAtivaCobrancaExecucaoFiscalID.ToString());

            if (viewModel.OrgaoJulgadorID.HasValue)
                relatorio.AdicionarParametro("OrgaoJulgadorID", viewModel.OrgaoJulgadorID.ToString());

            foreach (var colaborador in viewModel.Colaboradores.Where(c => c.Selecionado))
            {
                relatorio.AdicionarParametro("Colaboradores", colaborador.ColaboradorID.ToString());
            }

            return relatorio;
        }
    }
}