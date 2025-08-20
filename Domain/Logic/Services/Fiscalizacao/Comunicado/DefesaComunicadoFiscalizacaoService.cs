namespace Domain.Logic.Services.Fiscalizacao.Comunicado
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Fiscalizacao;
    using Entities.Autenticacao;
    using Entities.Cadastro;
    using Entities.Fiscalizacao.Comunicado;
    using Entities.Fiscalizacao.DefesaRecurso;
    using Interfaces.Infra.Architecture;
    using Interfaces.Repository.Modules.Fiscalizacao.Comunicado;
    using Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using Interfaces.Service.Modules.Fiscalizacao.Comunicado;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public class DefesaComunicadoFiscalizacaoService : BaseService<DefesaComunicadoFiscalizacao>, IDefesaComunicadoFiscalizacaoService
    {
        private new readonly IDefesaComunicadoFiscalizacaoRepository _repository;
        private readonly IAcaoComunicadoFiscalizacaoRepository _acaoComunicadoFiscalizacaoRepository;
        private readonly IEnviarEmail _enviarEmail;
        private readonly IAnexoService _anexoService;

        public DefesaComunicadoFiscalizacaoService(IDefesaComunicadoFiscalizacaoRepository repository, IAcaoComunicadoFiscalizacaoRepository acaoComunicadoFiscalizacaoRepository, IEnviarEmail enviarEmail, IAnexoService anexoService) : base(repository)
        {
            _repository = repository;
            _acaoComunicadoFiscalizacaoRepository = acaoComunicadoFiscalizacaoRepository;
            _enviarEmail = enviarEmail;
            _anexoService = anexoService;
        }

        public void ApresentarDefesa(DefesaRecurso defesaRecurso, Protocolo protocolo, string enderecoDaAplicacao)
        {
            var defesaRecursoComunicadoFiscalizacao = new DefesaComunicadoFiscalizacao
            {
                DefesaRecurso = defesaRecurso,
                ComunicadoFiscalizacao = protocolo.Comunicados.Last()
            };

            defesaRecurso.EhValido = _repository.Inserir(defesaRecursoComunicadoFiscalizacao);
            if (!defesaRecurso.EhValido)
            {
                defesaRecurso.AdicionarMensagem("Não foi possível salvar a defesa/recurso!", ETipoMensagem.ERRO);
                return;
            }

            defesaRecursoComunicadoFiscalizacao.ComunicadoFiscalizacao.DataAtualizacao = defesaRecurso.DataDefesa;
            defesaRecursoComunicadoFiscalizacao.ComunicadoFiscalizacao.UsuarioAtualizacaoID = defesaRecurso.UsuarioLogado?.UsuarioID;
            defesaRecursoComunicadoFiscalizacao.ComunicadoFiscalizacao.SituacaoValorID = ESituacaoComunicado.AGUARDANDO_APROVAÇÃO_DA_DEFESA;
            defesaRecursoComunicadoFiscalizacao.ComunicadoFiscalizacao.HistoricoComunicados = defesaRecursoComunicadoFiscalizacao.ComunicadoFiscalizacao.HistoricoComunicados.Union(HistoricoComunicadoFiscalizacao.MontarHistoricosApresentarDefesa(defesaRecursoComunicadoFiscalizacao.ComunicadoFiscalizacao, defesaRecursoComunicadoFiscalizacao, defesaRecurso.UsuarioLogado?.UsuarioID ?? 1)).ToList();

            if (!defesaRecursoComunicadoFiscalizacao.ComunicadoFiscalizacao.DiasPrazoDefesa.HasValue)
                defesaRecursoComunicadoFiscalizacao.ComunicadoFiscalizacao.ComputarPrazoDefesa(_acaoComunicadoFiscalizacaoRepository.ObterPorID(EAcaoComunicadoFiscalizacao.Lido_no_sistema_ou_lido_por_e___mail));

            defesaRecursoComunicadoFiscalizacao.ComunicadoFiscalizacao.DiasPrazoDefesa = defesaRecursoComunicadoFiscalizacao.ComunicadoFiscalizacao.PrazoParaApresentarDefesa;
            defesaRecurso.EhValido = _repository.Atualizar(defesaRecursoComunicadoFiscalizacao);

            if (defesaRecurso.EhValido)
            {
                if (string.IsNullOrEmpty(defesaRecurso.Email)) return;

                _enviarEmail.EnviarEmailNotificador(defesaRecurso.Email, ETipoMensagemPadrao.Defesa_Recepcionada_Fiscalização, new object[] { defesaRecursoComunicadoFiscalizacao.ComunicadoFiscalizacao.Protocolo.ProtocoloFormatado, MontarLinkVisualizarComunicadoPorLink(enderecoDaAplicacao, defesaRecursoComunicadoFiscalizacao.ComunicadoFiscalizacao.Numero.ToString()) });
                defesaRecurso.EhValido = _enviarEmail.EhValido;
                defesaRecurso.AdicionarMensagens(_enviarEmail.ObterMensagens());

                if (!defesaRecurso.EhValido) return;

                defesaRecurso.AdicionarMensagem("Defesa/Recurso apresentada com sucesso!", ETipoMensagem.SUCESSO);
            }
            else
                defesaRecurso.AdicionarMensagem("Não foi possível salvar a defesa/recurso!", ETipoMensagem.ERRO);
        }

        public DefesaComunicadoFiscalizacao ObterPorID(int defesaRecursoComunicadoFiscalizacaoID)
        {
            var defesaRecursoComunicadoFiscalizacao = _repository.ObterPorID(defesaRecursoComunicadoFiscalizacaoID);
            if (defesaRecursoComunicadoFiscalizacao == null)
            {
                defesaRecursoComunicadoFiscalizacao = new DefesaComunicadoFiscalizacao
                {
                    EhValido = false
                };
                defesaRecursoComunicadoFiscalizacao.AdicionarMensagem("Defesa/Recurso não encontrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }

            return defesaRecursoComunicadoFiscalizacao;
        }

        public bool PodeAnalisarDefesa(DefesaComunicadoFiscalizacao defesaComunicadoFiscalizacao)
        {
            return defesaComunicadoFiscalizacao.PodeAnalisarDefesa();
        }

        public void AnalisarDefesa(AnalisarDefesaComunicadoFiscalizacao analisarDefesa, string enderecoDaAplicacao, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            analisarDefesa.ValidarInserir();
            if (!analisarDefesa.EhValido) return;

            var defesaComunicadoFiscalizacao = ObterPorID(analisarDefesa.DefesaComunicadoFiscalizacaoID);
            if (!defesaComunicadoFiscalizacao.EhValido) return;

            defesaComunicadoFiscalizacao.PodeAnalisarDefesa();
            if (!defesaComunicadoFiscalizacao.EhValido) return;

            defesaComunicadoFiscalizacao.SituacaoDefesaValorID = analisarDefesa.SituacaoDefesaValorID;
            defesaComunicadoFiscalizacao.MotivoFiscalizacaoID = analisarDefesa.MotivoFiscalizacaoDefesaID;
            defesaComunicadoFiscalizacao.JustificativaIndeferimento = analisarDefesa.JustificativaIndeferimento;
            defesaComunicadoFiscalizacao.Prazo = analisarDefesa.Prazo;
            defesaComunicadoFiscalizacao.DataAnalise = Now;
            defesaComunicadoFiscalizacao.UsuarioAnaliseID = analisarDefesa.UsuarioLogado.UsuarioID;

            switch (defesaComunicadoFiscalizacao.SituacaoDefesaValorID)
            {
                case ESituacaoAnalisarDefesa.DEFERIR:
                    PreparaComunicadoDeferir(defesaComunicadoFiscalizacao);
                    break;
                case ESituacaoAnalisarDefesa.INDEFERIR:
                    PreparaComunicadoIndeferir(defesaComunicadoFiscalizacao);
                    break;
                case ESituacaoAnalisarDefesa.PRORROGAR:
                    PreparaComunicadoProrrogar(defesaComunicadoFiscalizacao);
                    break;
            }

            using (var transaction = new TransactionScope())
            {
                analisarDefesa.EhValido = _repository.Atualizar(defesaComunicadoFiscalizacao);

                if (analisarDefesa.EhValido)
                {
                    if (!string.IsNullOrEmpty(analisarDefesa.DefesaComunicadoFiscalizacao.ComunicadoFiscalizacao.Email))
                    {
                        _enviarEmail.EnviarEmailNotificador(analisarDefesa.DefesaComunicadoFiscalizacao.ComunicadoFiscalizacao.Email, ETipoMensagemPadrao.Email_Comunicado_Aviso_Defesa_Analisada, new object[]
                        {
                            analisarDefesa.DefesaComunicadoFiscalizacao.ComunicadoFiscalizacao.Protocolo.ProtocoloFormatado,
                            MontarLinkVisualizarComunicadoPorLink(enderecoDaAplicacao, analisarDefesa.DefesaComunicadoFiscalizacao.ComunicadoFiscalizacao.Numero .ToString())
                        });
                        analisarDefesa.EhValido = _enviarEmail.EhValido;
                        analisarDefesa.AdicionarMensagens(_enviarEmail.ObterMensagens());
                    }

                    if (analisarDefesa.EhValido && analisarDefesa.Anexos.Any()) SalvarAnexos(analisarDefesa, nomeDoBancoArquivoAtivo, usuarioLogado);
                }

                if (analisarDefesa.EhValido)
                    transaction.Complete();
            }

            if (analisarDefesa.EhValido)
                analisarDefesa.AdicionarMensagem("Defesa analisada com sucesso!", ETipoMensagem.SUCESSO);
            else
                analisarDefesa.AdicionarMensagem("Erro ao salvar a análise da defesa!", ETipoMensagem.ERRO);
        }

        private string MontarLinkVisualizarComunicadoPorLink(string enderecoDaAplicacao, string numero)
        {
            return $"{enderecoDaAplicacao}/ComunicadoFiscalizacao/VisualizarPorLink/{numero}";
        }
        private void PreparaComunicadoDeferir(DefesaComunicadoFiscalizacao defesaComunicadoFiscalizacao)
        {
            var comunicado = defesaComunicadoFiscalizacao.ComunicadoFiscalizacao;
            comunicado.SituacaoValorID = ESituacaoComunicado.ARQUIVADO;
            comunicado.DataAtualizacao = defesaComunicadoFiscalizacao.DataAnalise;
            comunicado.UsuarioAtualizacaoID = defesaComunicadoFiscalizacao.UsuarioAnaliseID;
            defesaComunicadoFiscalizacao.MotivoFiscalizacaoID = null;
            defesaComunicadoFiscalizacao.JustificativaIndeferimento = null;
            defesaComunicadoFiscalizacao.Prazo = null;
            comunicado.HistoricoComunicados.ToList().AddRange(HistoricoComunicadoFiscalizacao.MontarAnaliseDefesaDeferir(defesaComunicadoFiscalizacao.DataAnalise.Value, defesaComunicadoFiscalizacao.UsuarioAnaliseID.Value, comunicado.SituacaoValorID, defesaComunicadoFiscalizacao.DefesaComunicadoFiscalizacaoID));
        }
        private void PreparaComunicadoIndeferir(DefesaComunicadoFiscalizacao defesaComunicadoFiscalizacao)
        {
            var comunicado = defesaComunicadoFiscalizacao.ComunicadoFiscalizacao;
            comunicado.DataControleDefesa = defesaComunicadoFiscalizacao.DataAnalise;
            comunicado.DataAtualizacao = defesaComunicadoFiscalizacao.DataAnalise;
            comunicado.UsuarioAtualizacaoID = defesaComunicadoFiscalizacao.UsuarioAnaliseID;
            comunicado.SituacaoValorID = ESituacaoComunicado.GERADO;
            defesaComunicadoFiscalizacao.Prazo = null;
            comunicado.HistoricoComunicados.Add(HistoricoComunicadoFiscalizacao.MontarAnaliseDefesaIndeferir(defesaComunicadoFiscalizacao.DataAnalise.Value, defesaComunicadoFiscalizacao.UsuarioAnaliseID.Value, comunicado.SituacaoValorID, defesaComunicadoFiscalizacao.DefesaComunicadoFiscalizacaoID));
        }
        private void PreparaComunicadoProrrogar(DefesaComunicadoFiscalizacao defesaComunicadoFiscalizacao)
        {
            var comunicado = defesaComunicadoFiscalizacao.ComunicadoFiscalizacao;
            comunicado.DataAtualizacao = defesaComunicadoFiscalizacao.DataAnalise;
            comunicado.UsuarioAtualizacaoID = defesaComunicadoFiscalizacao.UsuarioAnaliseID;
            comunicado.SituacaoValorID = ESituacaoComunicado.GERADO;
            comunicado.DataControleDefesa = defesaComunicadoFiscalizacao.DataAnalise;

            defesaComunicadoFiscalizacao.MotivoFiscalizacaoID = null;
            defesaComunicadoFiscalizacao.JustificativaIndeferimento = null;

            if (comunicado.DiasPrazoDefesa.HasValue)
                comunicado.DiasPrazoDefesa += defesaComunicadoFiscalizacao.Prazo ?? 0;
            else
                comunicado.DiasPrazoDefesa = defesaComunicadoFiscalizacao.Prazo;

            // HISTORICO
            comunicado.HistoricoComunicados.Add(HistoricoComunicadoFiscalizacao.MontarAnaliseDefesaProrrogar(defesaComunicadoFiscalizacao.DataAnalise.Value, defesaComunicadoFiscalizacao.UsuarioAnaliseID.Value, comunicado.SituacaoValorID, comunicado.DiasPrazoDefesa, defesaComunicadoFiscalizacao.DefesaComunicadoFiscalizacaoID));
        }
        private void SalvarAnexos(AnalisarDefesaComunicadoFiscalizacao analisarDefesaComunicadoFiscalizacao, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            foreach (var anexo in analisarDefesaComunicadoFiscalizacao.Anexos)
            {
                anexo.UsuarioLogado = analisarDefesaComunicadoFiscalizacao.UsuarioLogado;
                anexo.NomeTabela = typeof(DefesaComunicadoFiscalizacao).FullName;
                anexo.ChavePrimariaTabela = analisarDefesaComunicadoFiscalizacao.DefesaComunicadoFiscalizacaoID;
                _anexoService.Inserir(anexo, nomeBanco, usuarioLogado);

                if (anexo.EhValido) continue;

                analisarDefesaComunicadoFiscalizacao.AdicionarMensagens(anexo.ObterMensagens());
                analisarDefesaComunicadoFiscalizacao.EhValido = false;
            }
        }
    }
}