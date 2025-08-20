namespace Application.Logic.DividaAtiva.Administrativa.Fisica
{
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva;
    using global::AutoMapper;
    using ViewModel.DividaAtiva.Administrativa;

    public partial class DividaAtivaAdmFisicaApplication
    {
        public DividaAtivaFisicaPasso5ViewModel ObterParaInformarCadin(int dividaAtivaID)
        {
            Entidade = _service.ObterParaInformarDadosDosPassosMaioresQue2(dividaAtivaID);

            var viewModel = Mapper.Map<DividaAtivaFisicaPasso5ViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public DividaAtivaFisicaPasso5ViewModel InformarCadin(DividaAtivaFisicaPasso5ViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var cadin = Mapper.Map<DividaAtivaCADIN>(viewModel);

            if (viewModel.DataInclusao.HasValue)
                cadin.Historicos.Add(new DividaAtivaCADINHistorico(EAcaoDividaAtivaCADIN.Atualizar_Data, ETipoDataCADIN.Inclusão, viewModel.DataInclusao.Value, usuarioLogado.UsuarioID));

            if (viewModel.DataSuspensao.HasValue)
                cadin.Historicos.Add(new DividaAtivaCADINHistorico(EAcaoDividaAtivaCADIN.Atualizar_Data, ETipoDataCADIN.Suspensão, viewModel.DataSuspensao.Value, usuarioLogado.UsuarioID));

            if (viewModel.DataReativacao.HasValue)
                cadin.Historicos.Add(new DividaAtivaCADINHistorico(EAcaoDividaAtivaCADIN.Atualizar_Data, ETipoDataCADIN.Reativação, viewModel.DataReativacao.Value, usuarioLogado.UsuarioID));

            if (viewModel.DataExclusao.HasValue)
                cadin.Historicos.Add(new DividaAtivaCADINHistorico(EAcaoDividaAtivaCADIN.Atualizar_Data, ETipoDataCADIN.Exclusão, viewModel.DataExclusao.Value, usuarioLogado.UsuarioID));

            Entidade = _service.InformarCadin(viewModel.DividaAtivaID, viewModel.FoiEnviadoAoCadin, cadin, usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }
    }
}