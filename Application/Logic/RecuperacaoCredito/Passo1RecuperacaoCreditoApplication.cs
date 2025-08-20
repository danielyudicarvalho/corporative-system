namespace Application.Logic.RecuperacaoCredito
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using global::AutoMapper;
    using System.Collections.Generic;
    using ViewModel.Anuidade.Empresa;
    using ViewModel.Anuidade.Profissional;
    using ViewModel.RecuperacaoCredito.Passo1;

    public partial class RecuperacaoCreditoApplication 
    {
        public RecuperacaoCreditoPasso1ViewModel ObterEValidarDevedorESuasDividas(int pessoaID)
        {
            Entidade = _service.ObterEValidarDevedor(pessoaID);
            Entidade.Calendario = _calendarioRepository.ObterCalendarioVigente();
            var viewModel = Mapper.Map<RecuperacaoCreditoPasso1ViewModel>(Entidade);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());

            if (!viewModel.EhValido) return viewModel;

            if (Entidade.Pessoa is ProfissionalSistema profissional)
                viewModel.AnuidadesProfissionalValidas = Mapper.Map<IEnumerable<AnuidadeProfissionalViewModel>>(profissional.ObterAnuidadesEmAbertoApartirDoExercicio(Entidade.Calendario.DataLimiteDebito.Year));
            else if (Entidade.Pessoa is EmpresaSistema empresa)
                viewModel.AnuidadesEmpresaValidas = Mapper.Map<IEnumerable<AnuidadeEmpresaViewModel>>(empresa.ObterAnuidadesEmAbertoApartirDoExercicio(Entidade.Calendario.DataLimiteDebito.Year));

            return viewModel;
        }

        public RecuperacaoCreditoPasso1ViewModel SalvarDadosPasso1(RecuperacaoCreditoPasso1ViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.SalvarPasso1(viewModel.PessoaID ?? 0, viewModel.TipoDividaRecuperacaoCreditoValorID ?? 0, viewModel.AnuidadeID, usuarioLogado);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.RecuperacaoCreditoID = Entidade.RecuperacaoCreditoID;
            return viewModel;
        }

    }
}