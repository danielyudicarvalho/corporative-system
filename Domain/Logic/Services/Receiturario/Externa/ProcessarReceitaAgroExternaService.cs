namespace Domain.Logic.Services.Receiturario.Externa
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using Entities.Autenticacao;
    using Entities.Receituario;
    using Entities.Receituario.Externa;
    using Interfaces.Repository.Modules.Cadastro.Municipio;
    using Interfaces.Repository.Modules.Receiturario;
    using Interfaces.Repository.Modules.Receiturario.Externa;
    using Interfaces.Service.Modules.Receiturario.Externa;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class ProcessarReceitaAgroExternaService : BaseService<ReceitaAgroExterna>, IProcessarReceitaAgroExternaService
    {
        private new readonly IReceitaAgroExternaRepository _repository;
        private readonly IReceitaAgronomicaRepository _receitaAgronomicaRepository;
        private readonly IReceitaAgronomicaRecomendacaoTecnicaRepository _receitaAgroRecomendacaoTecnicaRepository;
        private readonly IUnidadeMedidaAgrotoxicoRepository _unidadeMedidaAgrotoxicoRepository;
        private readonly IMunicipioRepository _municipioRepository;
        private readonly ILocalDescarteEmbalagemRepository _localDescarteEmbalagemRepository;

        public ProcessarReceitaAgroExternaService(IReceitaAgroExternaRepository repository, IMunicipioRepository municipioRepository, IReceitaAgronomicaRepository receitaAgronomicaRepository, IReceitaAgronomicaRecomendacaoTecnicaRepository receitaAgroRecomendacaoTecnicaRepository, IUnidadeMedidaAgrotoxicoRepository unidadeMedidaAgrotoxicoRepository, ILocalDescarteEmbalagemRepository localDescarteEmbalagemRepository) : base(repository)
        {
            _repository = repository;
            _municipioRepository = municipioRepository;
            _receitaAgronomicaRepository = receitaAgronomicaRepository;
            _receitaAgroRecomendacaoTecnicaRepository = receitaAgroRecomendacaoTecnicaRepository;
            _unidadeMedidaAgrotoxicoRepository = unidadeMedidaAgrotoxicoRepository;
            _localDescarteEmbalagemRepository = localDescarteEmbalagemRepository;
        }

        public List<Mensagem> ProcessarReceitas(int quantidadeRegistros, UsuarioLogado usuarioLogado)
        {
            var mensagens = new List<Mensagem>();
            var receitas = _repository.ObterReceitasQueEstaoAguardandoProcessamento(quantidadeRegistros).ToList();

            if (!receitas.Any())
            {
                mensagens.Add(new Mensagem("Não foi encontrada receita aguardando processamento!", ETipoMensagem.INFORMATIVO));
                return mensagens;
            }

            var totalReceitasAtualizadas = 0;
            mensagens.Add(new Mensagem($"Total de receitas a processar {receitas.Count}.", ETipoMensagem.INFORMATIVO));

            foreach (var receita in receitas)
            {
                ValidarReceita(receita);
                ConfigurarSituacaoMensagem(receita, usuarioLogado);
                ConfigurarReceitaCrea(receita, usuarioLogado);

                if (_repository.Atualizar(receita))
                    totalReceitasAtualizadas++;
                else
                    mensagens.Add(new Mensagem($"Não foi possível atualizar a  ReceitaAgroExternaID = {receita.ReceitaAgroExternaID}!", ETipoMensagem.ERRO_DE_VALIDAÇÃO));
            }

            mensagens.Add(new Mensagem($"Foram atualizadas  {totalReceitasAtualizadas} receitas.", ETipoMensagem.INFORMATIVO));
            return mensagens;
        }

        public List<Mensagem> ReprocessarReceitas(int quantidadeRegistros, UsuarioLogado usuarioLogado)
        {
            var mensagens = new List<Mensagem>();
            var receitas = _repository.ObterReceitasQueEstaoPendentes(quantidadeRegistros).ToList();

            if (!receitas.Any())
            {
                mensagens.Add(new Mensagem("Não foi encontrada receita com a situação pendente!", ETipoMensagem.INFORMATIVO));
                return mensagens;
            }

            var totalReceitasAtualizadas = 0;
            mensagens.Add(new Mensagem($"Total de receitas a reprocessar {receitas.Count}.", ETipoMensagem.INFORMATIVO));

            foreach (var receita in receitas)
            {
                ValidarEConfigurarReprocessarReceita(receita, usuarioLogado);

                if (_repository.Atualizar(receita))
                    totalReceitasAtualizadas++;
                else
                    mensagens.Add(new Mensagem($"Não foi possível atualizar a  ReceitaAgroExternaID = {receita.ReceitaAgroExternaID}!", ETipoMensagem.ERRO_DE_VALIDAÇÃO));
            }

            mensagens.Add(new Mensagem($"Foram atualizadas  {totalReceitasAtualizadas} receitas.", ETipoMensagem.INFORMATIVO));
            return mensagens;
        }

        public ReceitaAgroExterna ReprocessarReceita(int receitaAgroExternaID, UsuarioLogado usuarioLogado)
        {
            var receita = _repository.ObterPorID(receitaAgroExternaID);
            if (receita == null)
            {
                receita = new ReceitaAgroExterna();
                receita.AdicionarQuebraDeRegra("Receita não encontrada!");
                return receita;
            }

            ValidarEConfigurarReprocessarReceita(receita, usuarioLogado);

            if (_repository.Atualizar(receita))
                receita.AdicionarMensagem($"Receita nº { receita.NumeroReceita} reprocessada com sucesso!", ETipoMensagem.SUCESSO);
            else
                receita.AdicionarQuebraDeRegra($"Não foi possível reprocessar a receita nº { receita.NumeroReceita}");

            return receita;
        }

        public List<Mensagem> ProcessarReceitasQueForamValidadasNoWbsIagro(List<ReceitaAgroExterna> receitas, UsuarioLogado usuarioLogado)
        {
            var mensagens = new List<Mensagem>();
            var totalReceitasAtualizadas = 0;

            foreach (var receitaAgroExterna in receitas)
            {
                var receitaExternaBD = _repository.ObterPorID(receitaAgroExterna.ReceitaAgroExternaID);

                if (receitaExternaBD == null)
                {
                    mensagens.Add(new Mensagem($"Não foi possível obter a   ReceitaAgroExternaID = {receitaAgroExterna.ReceitaAgroExternaID}!", ETipoMensagem.ERRO_DE_VALIDAÇÃO));
                    continue;
                }

                if (receitaExternaBD.SituacaoValorID != ESituacaoReceitaAgroExterna.AGUARDANDO_PROCESSAMENTO)
                {
                    mensagens.Add(new Mensagem($"Não foi possível processar a  ReceitaAgroExternaID = {receitaExternaBD.ReceitaAgroExternaID} pois sua situação era {receitaExternaBD.SituacaoValorID.Descricao()}!", ETipoMensagem.ERRO_DE_VALIDAÇÃO));
                    continue;
                }

                receitaExternaBD.AdicionarMensagens(receitaAgroExterna.ObterMensagens());

                foreach (var recomendacao in receitaExternaBD.Recomendacoes)
                {
                    var recomendacaoView = receitaAgroExterna.Recomendacoes.FirstOrDefault(t => t.ReceitaAgroExternaRecomendacaoTecnicaID == recomendacao.ReceitaAgroExternaRecomendacaoTecnicaID);
                    if (recomendacaoView == null)
                    {
                        mensagens.Add(new Mensagem($"Recomendação técnica não encontrada na view id {recomendacao.ReceitaAgroExternaRecomendacaoTecnicaID }", ETipoMensagem.ERRO_DE_VALIDAÇÃO));
                        break;
                    }

                    recomendacao.AdicionarMensagens(recomendacaoView.ObterMensagens());
                }

                ValidarCredenciamento(receitaExternaBD);
                ValidarAnuidadeEProfissionalDoSistema(receitaExternaBD);
                ConfigurarReceitaExternaValidadaNoWbsIagro(receitaAgroExterna, receitaExternaBD);
                ConfigurarSituacaoMensagem(receitaExternaBD, usuarioLogado);
                ConfigurarReceitaCrea(receitaExternaBD, usuarioLogado);

                if (_repository.Atualizar(receitaExternaBD))
                    totalReceitasAtualizadas++;
                else
                    mensagens.Add(new Mensagem($"Não foi possível atualizar a  ReceitaAgroExternaID = {receitaExternaBD.ReceitaAgroExternaID}!", ETipoMensagem.ERRO_DE_VALIDAÇÃO));
            }

            mensagens.Add(new Mensagem($"Foram atualizadas  {totalReceitasAtualizadas} receitas.", ETipoMensagem.INFORMATIVO));
            return mensagens;
        }

        private void ValidarEConfigurarReprocessarReceita(ReceitaAgroExterna receita, UsuarioLogado usuarioLogado)
        {
            ValidarCredenciamento(receita);
            ValidarAnuidadeEProfissionalDoSistema(receita);
            ConfigurarSituacaoMensagem(receita, usuarioLogado);
            ConfigurarReceitaCrea(receita, usuarioLogado);
        }
        private void ValidarReceita(ReceitaAgroExterna receita)
        {
            if (!_municipioRepository.PertenceAoMatoGrossoDoSulCodigoIBGE(receita.CodigoIBGE))
                receita.AdicionarQuebraDeRegra(EMensagemValidacao.Municipio_informado_não_pertence_a_Mato_Grosso_do_Sul__________);

            if (!_localDescarteEmbalagemRepository.ExisteLocal(receita.LocalDescarteEmbalagemID))
                receita.AdicionarQuebraDeRegra(EMensagemValidacao.Local_de_descarte_da_embalagem_não_encontrado_na_base_de_dados__________);

            receita.CulturaValidarIagro = !_receitaAgronomicaRepository.ExisteParaCulturaIDIAGRO(receita.CulturaIDIAGRO);

            ValidarCredenciamento(receita);

            foreach (var recomendacao in receita.Recomendacoes)
            {
                recomendacao.DiagnosticoValidarIagro = !_receitaAgroRecomendacaoTecnicaRepository.ExisteDiagnosticoIDIAGRO(recomendacao.DiagnosticoIDIAGRO);
                recomendacao.ProdutoValidarIagro = !_receitaAgroRecomendacaoTecnicaRepository.ExisteProdutoIDIAGRO(recomendacao.ProdutoIDIAGRO);
                recomendacao.ModalidadeValidarIagro = !_receitaAgroRecomendacaoTecnicaRepository.ExisteModalidadeIDIAGRO(recomendacao.ModalidadeIDIAGRO);
                recomendacao.ClasseAgronomicaValidarIagro = !_receitaAgroRecomendacaoTecnicaRepository.ExisteClasseAgronomicaIDIAGRO(recomendacao.ClasseAgronomicaIDIAGRO);

                ValidarUnidadesDeMedida(recomendacao);
            }

            ValidarAnuidadeEProfissionalDoSistema(receita);
        }
        private void ValidarCredenciamento(ReceitaAgroExterna receita)
        {
            receita.ProfissionalCredenciado.ReceitaAgroCredenciamento.VerificaSeEstaComSituacao(ESituacaoReceitaAgroCredenciamento.ATIVO);

            if (!receita.ProfissionalCredenciado.ReceitaAgroCredenciamento.EhValido)
                receita.AdicionarQuebraDeRegra(EMensagemValidacao.Credenciado_não_está_ativo);

            if (receita.ProfissionalCredenciado.SituacaoValorID != ESituacaoReceitaAgroCredenciamentoProfissional.ATIVO)
                receita.AdicionarQuebraDeRegra(EMensagemValidacao.Profissional_não_autorizado_à_transmitir_receitas_pelo_credenciado);
        }
        private void ValidarAnuidadeEProfissionalDoSistema(ReceitaAgroExterna receita)
        {
            if (!receita.ProfissionalCredenciado.ProfissionalSistema.EmiteRA)
                receita.AdicionarQuebraDeRegra(EMensagemValidacao.Profissional_não_está_habilitado_para_emitir_receita_agronômica__________);

            //receita.ProfissionalCredenciado.ProfissionalSistema.EstaEmDiaComAnuidade();

            if (!receita.ProfissionalCredenciado.ProfissionalSistema.EhValido)
                receita.AdicionarQuebraDeRegra(EMensagemValidacao.Profissional_possui_pendencia_referente_a_anuidade__________);

            if (!receita.ProfissionalCredenciado.ProfissionalSistema.PossuiArtComSaldoParaEmissaoDeRA())
                receita.AdicionarQuebraDeRegra(EMensagemValidacao.Profissional_não_possui_saldo_para_emissão_de_RA);
        }
        private void ValidarUnidadesDeMedida(ReceitaAgroExternaRecomendacaoTecnica recomendacao)
        {
            if (!_unidadeMedidaAgrotoxicoRepository.ExisteUnidadeMedidaDoseOuVolumeDeCalda(recomendacao.UnidadeMedidaVolumeCaldaID))
                recomendacao.AdicionarQuebraDeRegra(EMensagemValidacao.Unidade_do_volume_de_calda_não_encontrado_na_base_de_dados__________);

            if (!_unidadeMedidaAgrotoxicoRepository.ExisteUnidadeMedidaDoseOuVolumeDeCalda(recomendacao.UnidadeMedidaDoseID))
                recomendacao.AdicionarQuebraDeRegra(EMensagemValidacao.Unidade_da_dose_não_encontrado_na_base_de_dados__________);

            if (!_unidadeMedidaAgrotoxicoRepository.ExisteUnidadeMedidaQuantidadeTotal(recomendacao.UnidadeMedidaTotalID))
                recomendacao.AdicionarQuebraDeRegra(EMensagemValidacao.Unidade_da_quantidade_total_não_encontrado_na_base_de_dados__________);
        }
        private void ConfigurarSituacaoMensagem(ReceitaAgroExterna receitaAgroExterna, UsuarioLogado usuarioLogado)
        {
            var situacaoMensagem = new ReceitaAgroExternaSituacao { DataCadastro = Now, UsuarioCadastroID = usuarioLogado.UsuarioID };

            if (receitaAgroExterna.PossuiQuebraDeRegras())
            {
                foreach (var mensagem in receitaAgroExterna.ObterMensagens()) situacaoMensagem.AdicionarMensagemValidacao((EMensagemValidacao)mensagem.CodigoMensagem, null);

                foreach (var recomendacao in receitaAgroExterna.Recomendacoes)
                {
                    foreach (var mensagem in recomendacao.ObterMensagens())
                        situacaoMensagem.AdicionarMensagemValidacao((EMensagemValidacao)mensagem.CodigoMensagem, recomendacao.ReceitaAgroExternaRecomendacaoTecnicaID);
                }

                situacaoMensagem.SituacaoValorID = situacaoMensagem.PossuiSomenteMensagemDeAnuidadeOuDeSaldoDeRA() ? ESituacaoReceitaAgroExterna.PENDENTE : ESituacaoReceitaAgroExterna.ERRO_DE_VALIDAÇÃO;
            }
            else if (receitaAgroExterna.ValidarNoWebServiceDaIAGRO())
            {
                situacaoMensagem.AdicionarMensagemValidacao(EMensagemValidacao.Aguardando_validação_no_Web_Service_da_IAGRO__________, null);
                situacaoMensagem.SituacaoValorID = ESituacaoReceitaAgroExterna.AGUARDANDO_PROCESSAMENTO;
            }
            else
                situacaoMensagem.SituacaoValorID = ESituacaoReceitaAgroExterna.PROCESSADA;

            receitaAgroExterna.AdicionarSituacao(situacaoMensagem);
        }
        private void ConfigurarReceitaCrea(ReceitaAgroExterna receitaAgroExterna, UsuarioLogado usuarioLogado)
        {
            if (receitaAgroExterna.SituacaoValorID != ESituacaoReceitaAgroExterna.PROCESSADA) return;

            var receitaCrea = new ReceitaAgronomica(receitaAgroExterna);
            var municipio = _municipioRepository.ObterPorCodigoIBGE(receitaAgroExterna.CodigoIBGE);

            if (municipio != null) receitaCrea.ReceitaAgronomicaProdutor.MunicipioID = municipio.MunicipioID;

            if (string.IsNullOrEmpty(receitaAgroExterna.CulturaDescricao))
                receitaCrea.CulturaDescricao = _receitaAgronomicaRepository.ObterPorCulturaIDIAGRO(receitaAgroExterna.CulturaIDIAGRO)?.CulturaDescricao;

            foreach (var recomendacao in receitaCrea.RecomendacoesTecnicas)
            {
                if (string.IsNullOrEmpty(recomendacao.DiagnosticoDescricao))
                    recomendacao.DiagnosticoDescricao = _receitaAgroRecomendacaoTecnicaRepository.ObterPorDiagnosticoIDIAGRO(recomendacao.DiagnosticoIDIAGRO ?? 0)?.DiagnosticoDescricao;

                if (string.IsNullOrEmpty(recomendacao.ProdutoDescricao))
                {
                    var produto = _receitaAgroRecomendacaoTecnicaRepository.ObterPorProdutoIDIAGRO(recomendacao.ProdutoIDIAGRO ?? 0);
                    if (produto != null)
                    {
                        recomendacao.ProdutoDescricao = produto.ProdutoDescricao;
                        recomendacao.ClasseToxicologicaIDIAGRO = produto.ClasseToxicologicaIDIAGRO;
                        recomendacao.ClasseToxicologicaDescricao = produto.ClasseToxicologicaDescricao;
                    }
                }

                if (string.IsNullOrEmpty(recomendacao.ModalidadeDescricao))
                    recomendacao.ModalidadeDescricao = _receitaAgroRecomendacaoTecnicaRepository.ObterPorModalidadeIDIAGRO(recomendacao.ModalidadeIDIAGRO ?? 0)?.ModalidadeDescricao;

                if (string.IsNullOrEmpty(recomendacao.ClasseAgronomicaDescricao))
                    recomendacao.ClasseAgronomicaDescricao = _receitaAgroRecomendacaoTecnicaRepository.ObterPorClasseAgronomicaIDIAGRO(recomendacao.ClasseAgronomicaIDIAGRO ?? 0)?.ClasseAgronomicaDescricao;
            }

            receitaCrea.FinalizarExterna(_receitaAgronomicaRepository.ObterMaiorNumeroReceitaAtivaDoAno(receitaCrea.ProfissionalID), usuarioLogado.UsuarioID);
            if (receitaCrea.EhValido)
                receitaAgroExterna.ReceitaCrea.Add(receitaCrea);
            else
                receitaAgroExterna.AdicionarSituacao(new ReceitaAgroExternaSituacao(ESituacaoReceitaAgroExterna.PENDENTE, usuarioLogado.UsuarioID));
        }
        private void ConfigurarReceitaExternaValidadaNoWbsIagro(ReceitaAgroExterna receitaAgroExterna, ReceitaAgroExterna receitaAgroExternaBD)
        {
            receitaAgroExternaBD.CulturaDescricao = receitaAgroExterna.CulturaDescricao;
            receitaAgroExternaBD.CulturaValidarIagro = false;

            foreach (var recomendacao in receitaAgroExterna.Recomendacoes)
            {
                var recomendacaoBD = receitaAgroExternaBD.Recomendacoes.FirstOrDefault(x => x.ReceitaAgroExternaRecomendacaoTecnicaID == recomendacao.ReceitaAgroExternaRecomendacaoTecnicaID);
                if (recomendacaoBD == null) continue;

                recomendacaoBD.ClasseAgronomicaDescricao = recomendacao.ClasseAgronomicaDescricao;
                recomendacaoBD.ClasseAgronomicaValidarIagro = false;
                recomendacaoBD.ClasseToxicologicaDescricao = recomendacao.ClasseToxicologicaDescricao;
                recomendacaoBD.ClasseToxicologicaIDIAGRO = recomendacao.ClasseToxicologicaIDIAGRO;
                recomendacaoBD.ProdutoValidarIagro = false;
                recomendacaoBD.ProdutoDescricao = recomendacao.ProdutoDescricao;
                recomendacaoBD.DiagnosticoDescricao = recomendacao.DiagnosticoDescricao;
                recomendacaoBD.DiagnosticoValidarIagro = false;
                recomendacaoBD.ModalidadeDescricao = recomendacao.ModalidadeDescricao;
            }
        }
    }
}