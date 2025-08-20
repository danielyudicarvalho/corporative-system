namespace Application.Logic.Autenticacao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using Domain.Logic.Interfaces.Service.Modules.Autenticacao;
    using global::AutoMapper;
    using Interfaces.Modules.Autenticacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using ViewModel.Administracao;
    using ViewModel.Autenticacao.Usuario;
    using ViewModel.Processo.Administrativo.Documento.Ciencia;
    using ViewModel.Processo.AutoInfracao.Manutencao;

    public class UsuarioApplication : BaseApplication<Usuario>, IUsuarioApplication
    {
        private readonly IUsuarioService _service;
        private readonly IUsuarioRepository _repository;

        public UsuarioApplication(IUsuarioService service, IUsuarioRepository repository)
        {
            _service = service;
            _repository = repository;
        }

        public Usuario AutenticarApp(string cpf, string senha)
        {
            return _service.AutenticarApp(cpf, senha);
        }
        public Usuario Autenticar(string cpf, string senha)
        {
            return _service.Autenticar(cpf, senha);
        }

        public void ConfirmarAutenticacao(string cpf, string senha)
        {
            Entidade = _service.Autenticar(cpf, senha);
        }

        public List<SelectListItem> ObterUsuariosSelectListPorIds(List<int> ids)
        {
            return _repository.ObterUsuariosPorIds(ids).ToList().Select(x => new SelectListItem { Text = x.NomeEmail, Value = x.UsuarioID.ToString() }).ToList();
        }

        public List<SelectListItem> ObterUsuariosLotadosEmAreasAtivas()
        {
            return _repository.ObterUsuariosLotadosEmAreasAtivas().ToList().Select(x => new SelectListItem { Text = x.NomeEmail, Value = x.UsuarioID.ToString() }).ToList();
        }

        public List<SelectListItem> ObterUsuariosColaboradoresAtivos()
        {
            return _repository.ObterUsuariosColaboradoresAtivos().ToList().Select(x => new SelectListItem { Text = x.NomeEmail, Value = x.UsuarioID.ToString() }).ToList();
        }

        public List<SelectListItem> ObterUsuariosLotadosNaAreaSelectList(int areaID)
        {
            return _repository.ObterUsuariosLotadosNaArea(areaID).ToList().Select(x => new SelectListItem { Text = x.NomeEmail, Value = x.UsuarioID.ToString() }).ToList();
        }

        public List<Select2> ObterUsuariosLotadosNaAreaSelect2(int areaID)
        {
            return _repository.ObterUsuariosLotadosNaArea(areaID).ToList().Select(x => new Select2(x.UsuarioID, x.NomeEmail)).ToList();
        }

        public List<SelectListItem> ObterUsuariosCoordenadorDeCamaraOuAdjuntoOuConselheiroLotadosNaAreaSelectList(int areaID)
        {
            return _repository.ObterUsuariosLotadosNaArea(areaID).ToList().Where(x => x.PessoaFisica.EhCoordenadorDaCamaraOuAdjuntoOuConselheiro(areaID)).Select(x => new SelectListItem { Text = x.Nome, Value = x.UsuarioID.ToString() }).OrderBy(t => t.Text).ToList();
        }

        public List<SelectListItem> ObterUsuariosComDocumentoPendenteDeAssinaturaNoProcessoAISelectList()
        {
            return _repository.ObterUsuariosComDocumentoPendenteDeAssinaturaNoProcessoAI().ToList().Select(x => new SelectListItem { Text = x.Nome, Value = x.UsuarioID.ToString() }).OrderBy(t => t.Text).ToList();
        }

        public List<SelectListItem> ObterUsuariosQueClassificaramTarefa()
        {
            return _repository.ObterUsuariosQueClassificaramTarefa().ToList().Select(x => new SelectListItem { Text = x.Nome, Value = x.UsuarioID.ToString() }).OrderBy(t => t.Text).ToList();
        }

        public List<SelectListItem> ObterUsuariosQueAnotaramTarefa()
        {
            return _repository.ObterUsuariosQueAnotaramTarefa().ToList().Select(x => new SelectListItem { Text = x.Nome, Value = x.UsuarioID.ToString() }).OrderBy(t => t.Text).ToList();
        }

        public IEnumerable<VisualizarUsuarioViewModel> ObterUsuariosLotadosNaArea(int areaID)
        {
            return Mapper.Map<IEnumerable<VisualizarUsuarioViewModel>>(_repository.ObterUsuariosLotadosNaArea(areaID));
        }

        public IEnumerable<VisualizarUsuarioViewModel> ObterUsuariosAtivosDaEmpresaGrupoAcesso(int pessoaJuridicaID)
        {
            return Mapper.Map<IEnumerable<VisualizarUsuarioViewModel>>(_repository.ObterUsuariosAtivosDaEmpresaGrupoAcesso(pessoaJuridicaID));
        }

        public List<SelectListItem> ObterUsuariosAtivosDaEmpresaGrupoAcessoSelectList(int pessoaJuridicaID)
        {
            return _repository.ObterUsuariosAtivosDaEmpresaGrupoAcesso(pessoaJuridicaID).ToList().Select(x => new SelectListItem { Text = x.Nome, Value = x.UsuarioID.ToString() }).OrderBy(t => t.Text).ToList();
        }

        public IEnumerable<Select2> ObterUsuariosAtivosPorNomeCpfEmailSelect2(Select2Query nomeCpfEmail)
        {
            var usuarios = Enumerable.Empty<Select2>();

            if (string.IsNullOrWhiteSpace(nomeCpfEmail?.q.RemoveMascara())) return usuarios;

            usuarios = _repository.ObterUsuariosAtivosPorNomeCpfEmail(nomeCpfEmail.q.RemoveMascara()).Select(x => new Select2 { id = x.UsuarioID, text = $"{x.PessoaFisica.CpfCnpj.FormatarCPF()} - {x.PessoaFisica.Nome} / E-mail: {x.Email}" });

            return usuarios;
        }

        public IEnumerable<Select2> ObterUsuariosLotadosEmAreasAtivasPorNomeCpfEmailSelect2(Select2Query nomeCpfEmail)
        {
            var usuarios = Enumerable.Empty<Select2>();
            if (string.IsNullOrWhiteSpace(nomeCpfEmail?.q.RemoveMascara())) return usuarios;

            usuarios = _repository.ObterUsuariosLotadosEmAreasAtivasPorNomeCpfEmail(nomeCpfEmail.q.RemoveMascara()).Select(x => new Select2 { id = x.UsuarioID, text = $"{x.PessoaFisica.CpfCnpj.FormatarCPF()} - {x.PessoaFisica.Nome} / E-mail: {x.Email}" });
            return usuarios;
        }

        public UsuarioViewModel ObterPorID(int usuarioID)
        {
            return Mapper.Map<UsuarioViewModel>(_repository.ObterPorID(usuarioID));
        }

        public List<UsuarioSolicitarCienciaViewModel> ObterUsuariosLotadosEmAreasAtivasParaSolicitarCiencia()
        {
            return _repository.ObterUsuariosLotadosEmAreasAtivas().ToList().Select(x => new UsuarioSolicitarCienciaViewModel
            {
                Nome = x.Nome,
                UsuarioID = x.UsuarioID,
                Areas = Mapper.Map<List<AreaViewModel>>(x.PessoaFisica.PessoasAreasValidas.Select(pa => pa.Area))
            }).ToList();
        }

        public IList<SelectListItem> ObterUsuariosQueCadastraramDocumentoDoProcessoAdmQueEstaoNoControleDePostagem()
        {
            return _repository.ObterUsuariosQueCadastraramDocumentoDoProcessoAdmQueEstaoNoControleDePostagem().ToList().Select(x => new SelectListItem { Text = x.Nome, Value = x.UsuarioID.ToString() }).OrderBy(t => t.Text).ToList();
        }

        public IList<Select2> ObterParaGerarRelatorioPostagemPorAreaSelect2(int areaCadastroID)
        {
            var usuarios = _repository.ObterParaGerarRelatorioPostagemPorArea(areaCadastroID).ToList();
            return usuarios.Select(x => new Select2(x.UsuarioID, x.Nome)).OrderBy(x => x.text).ToList();
        }

        public VisualizarUsuarioViewModel ObterParaVisualizar(UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterParaVisualizar(usuarioLogado);

            var viewModel = Mapper.Map<VisualizarUsuarioViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ConfiguracaoNotificacaoViewModel ObterParaConfigurarNotificacao(UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterParaVisualizar(usuarioLogado);

            var viewModel = new ConfiguracaoNotificacaoViewModel { EhValido = Entidade.EhValido };
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            if (!viewModel.EhValido) return viewModel;

            foreach (var item in typeof(ETipoConfiguracaoNotificacao).GetEnumValues().Cast<ETipoConfiguracaoNotificacao>().OrderBy(c => c.Descricao()))
            {
                var viewModelConfiguracao = new InserirUsuarioConfiguracaoNotificacaoViewModel
                {
                    TipoValorID = item,
                    ReceberNotificacaoEmail = Entidade.ConfiguracoesNotificacaoAtivas.All(c => c.TipoValorID != item) || Entidade.ConfiguracoesNotificacaoAtivas.Any(c => c.TipoValorID == item && c.ReceberNotificacaoEmail),
                    ReceberNotificacaoSistema = Entidade.ConfiguracoesNotificacaoAtivas.All(c => c.TipoValorID != item) || Entidade.ConfiguracoesNotificacaoAtivas.Any(c => c.TipoValorID == item && c.ReceberNotificacaoSistema)
                };
                viewModel.Configuracoes.Add(viewModelConfiguracao);
            }

            return viewModel;
        }

        public ConfiguracaoNotificacaoViewModel InserirConfiguracaoNotificacao(ConfiguracaoNotificacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InserirConfiguracaoNotificacao(Mapper.Map<List<UsuarioConfiguracaoNotificacao>>(viewModel.Configuracoes), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public void AdicionarHistoricoLogin(AdicionarUsuarioHistoricoLoginViewModel viewModel)
        {
            Entidade = _service.AdicionarHistoricoLogin(Mapper.Map<UsuarioHistoricoLogin>(viewModel));
        }

        public UsuarioSenhaViewModel AlterarSenha(UsuarioSenhaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AlterarSenha(viewModel.SenhaAtual, viewModel.Senha, usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public UsuarioSenhaViewModel AlterarSenhaExterno(UsuarioSenhaViewModel viewModel)
        {
            Entidade = _service.AlterarSenhaExterno(viewModel.Codigo, viewModel.Senha);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public RecuperarSenhaViewModel SolicitarRecuperacaoDeSenha(RecuperarSenhaViewModel viewModel)
        {
            if (!viewModel.EstadoValido()) return viewModel;
            Entidade = _service.SolicitarRedefinicaoSenha(viewModel.Cpf, viewModel.Ip);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public IEnumerable<Select2> ObterUsuarioAssinadoresPorTipoDocumentoProcessoAutoInfracaoSelect2(ETipoDocumentoProcessoAutoInfracao tipoDocumento)
        {
            if (tipoDocumento <= 0) return Enumerable.Empty<Select2>();

            switch (tipoDocumento)
            {
                case ETipoDocumentoProcessoAutoInfracao.Decisão:
                    return _repository.ObterUsuariosAssinadoresDeDecisoesProcessoAI().Select(x => new Select2(x.UsuarioID, x.Nome));
                case ETipoDocumentoProcessoAutoInfracao.Ofício:
                    return _repository.ObterUsuariosAssinadoresDeOficiosProcessoAI().Select(x => new Select2(x.UsuarioID, x.Nome));
                case ETipoDocumentoProcessoAutoInfracao.Instrução_Técnica:
                    return _repository.ObterUsuariosAssinadoresDeInstrucoesTecnicasProcessoAI().Select(x => new Select2(x.UsuarioID, x.Nome));
                default:
                    return Enumerable.Empty<Select2>();
            }
        }

        public AlterarFotoViewModel SalvarAvatar(AlterarFotoViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.SalvarAvatar(Mapper.Map<Anexo>(viewModel.Anexo), nomeBanco, usuarioLogado);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.Anexo.ArquivoID = Entidade.AvatarArquivoID ?? Guid.Empty;
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public VisualizarUsuarioViewModel ValidarAcesso(int grupoAcessoPerfilID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ValidarAcesso(grupoAcessoPerfilID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarUsuarioViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;

        }
    }
}