namespace Business.Logic.Atendimento.PessoaJuridica
{
    using Application.Interfaces.Modules.Anuidade.Empresa;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using System;
    using System.Linq;

    public partial class SolicitacaoServicoPessoaJuridicaBusiness
    {
        protected override bool EstadoValido()
        {
            EstadoValidoInserirSolicitacao(UsuarioLogado?.UsuarioID ?? 0);
            if (!EhValido) return EhValido;

            if (ExisteSolicitacaoPendente(Entidade.PessoaID, Entidade.ServicoID))
            {
                AdicionarQuebraDeRegra("Existe uma solicitação pendente/não finalizada para este serviço!");
                return EhValido;
            }

            ValidarPessoaJuridicaParaInserirSolicitacao(Entidade.PessoaID);
            if (!EhValido) return EhValido;

            VerificaSeServicoPodeSerSolicitadoPeloSolicitante(pessoaJuridicaBusiness.Entidade, (EServicoPessoaJuridica)Entidade.ServicoID);
            if (!EhValido) return EhValido;

            if (!Entidade.ConversaoVistoParaRegistro) Entidade.VincularResponsaveisSolicitacao = null;

            EstadoValidoInserirSolicitacaoPorServico(pessoaJuridicaBusiness.Entidade, (EServicoPessoaJuridica)Entidade.ServicoID);
            return EhValido;
        }

        public void Inserir(IValidaAnuidadeEmpresaApplication validaAnuidadeEmpresaApp)
        {
            if (!EstadoValido()) return;

            ValidaAnuidadePorServico(Entidade.ServicoID, Entidade.PessoaID, validaAnuidadeEmpresaApp);
            if (!EhValido) return;

            if (Entidade.ConversaoVistoParaRegistro && !Entidade.VincularResponsaveisSolicitacao.HasValue) return;

            Entidade.SolicitacaoPessoaJuridica = new SolicitacaoPessoaJuridica();

            if (Entidade.VincularResponsaveisSolicitacao ?? false)
                VincularResponsaveisSolicitacaoConversaoVistoParaRegistro(Entidade);

            EhValido = repository.Inserir(Entidade);
            AdicionarMensagem(EhValido ? "Operação realizada com sucesso!" : "Não foi possivel gerar a solicitação!", EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
        }

        private void EstadoValidoInserirSolicitacao(int usuarioID)
        {
            Entidade.ConfigurarCamposInsercao(usuarioID);
            Entidade.EstadoValido();
            if (Entidade.EhValido) return;

            EhValido = false;
            AdicionarMensagens(Entidade.ObterMensagens());
        }
        private void ValidarPessoaJuridicaParaInserirSolicitacao(int pessoaID)
        {
            pessoaJuridicaBusiness.UsuarioLogado = UsuarioLogado;
            pessoaJuridicaBusiness.Entidade = pessoaJuridicaBusiness.Obter(pessoaID);
            pessoaJuridicaBusiness.validarPasso1 = true;
            pessoaJuridicaBusiness.validarPasso2 = true;
            pessoaJuridicaBusiness.ValidarPessoaJuridica();
            if (pessoaJuridicaBusiness.EhValido) return;

            EhValido = false;
            AdicionarMensagens(pessoaJuridicaBusiness.ObterMensagens());
        }
        private void VerificaSeServicoPodeSerSolicitadoPeloSolicitante(Pessoa pessoa, EServicoPessoaJuridica servicoPessoaJuridica)
        {
            var servico = new Servico();
            servico.VerificaSePodeSerSolicitadoPeloSolicitante(servicoBusiness.ObterServicosPessoaJuridica(pessoa.PessoaID), servicoPessoaJuridica, pessoa);
            if (servico.EhValido) return;

            EhValido = false;
            AdicionarMensagens(servico.ObterMensagens());
        }
        private void VerificaSeEmpresaPossuiEnderecosAtivosParaSolicitarVisto(PessoaJuridica pessoaJuridica)
        {
            pessoaJuridica.VerificaSeEmpresaPossuiEnderecosAtivosParaSolicitarVisto();
            if (pessoaJuridica.EhValido) return;

            EhValido = false;
            AdicionarMensagens(pessoaJuridica.ObterMensagens());
        }
        private void EstadoValidoInserirSolicitacaoPorServico(PessoaJuridica pessoaJuridica, EServicoPessoaJuridica servicoPessoaJuridica)
        {
            switch (servicoPessoaJuridica)
            {
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial:
                    EstadoValidoRegistroPessoaJuridicaRegimeEmpresaEspecial(pessoaJuridica);
                    if (!EhValido) return;

                    VerificaSePossuiDividaAtivaDeAnuidadeComPagamentoAtrasado(pessoaJuridica as EmpresaSistema);
                    if (!EhValido) return;

                    ConfigurarConversaoVistoParaRegistro(pessoaJuridica as EmpresaSistema);
                    break;
                case EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial:
                    EstadoValidoRenovacaoRegistroEmpresaEspecial(pessoaJuridica);
                    break;
                case EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica:
                    VerificaSeTipoEmpresaPermitiSolicitarServico(pessoaJuridica, (EServicoPessoaJuridica)Entidade.ServicoID);
                    if (!EhValido) return;

                    VerificaSePossuiDividaAtivaDeAnuidadeComPagamentoAtrasado(pessoaJuridica as EmpresaSistema);
                    if (!EhValido) return;

                    ConfigurarConversaoVistoParaRegistro(pessoaJuridica as EmpresaSistema);
                    break;
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica:
                    VerificaSeTipoEmpresaPermitiSolicitarServico(pessoaJuridica, (EServicoPessoaJuridica)Entidade.ServicoID);
                    if (!EhValido) return;

                    ConfigurarConversaoVistoParaRegistro(pessoaJuridica as EmpresaSistema);
                    break;
                case EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica:
                    ValidarCancelamentoEmpresaSistema(pessoaJuridica as EmpresaSistema);
                    break;
                case EServicoPessoaJuridica.Visto_para_Licitação:
                    VerificaSeEmpresaPossuiEnderecosAtivosParaSolicitarVisto(pessoaJuridica);
                    break;
                case EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços:
                    VerificaSeEmpresaPossuiEnderecosAtivosParaSolicitarVisto(pessoaJuridica);
                    if (!EhValido) return;

                    if (pessoaJuridica is EmpresaSistema empresaSistema)
                    {
                        //Tarefa 52989, 52939,52899
                        //if (empresaSistema.TipoEmpresaSistemaValorID == ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO)
                        //{
                        //    AdicionarQuebraDeRegra($"A empresa {empresaSistema.CpfCnpj.FormatarCNPJ()} - {empresaSistema.Nome} já possui visto de obra/serviço emitido!");
                        //    return;
                        //}

                        //var ultimoMovimentoVistoObraServico = empresaSistema.EmpresaSistemaMovimentos.LastOrDefault(m => m.TipoEmpresaSistemaValorID == ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO);
                        //if (ultimoMovimentoVistoObraServico != null)
                        //    AdicionarQuebraDeRegra($"A empresa {empresaSistema.CpfCnpj.FormatarCNPJ()} - {empresaSistema.Nome} já teve visto de obra/serviço emitido em {ultimoMovimentoVistoObraServico.DataEmissaoVisto.DateToStr()} com validade até {ultimoMovimentoVistoObraServico.DataValidadeVisto.DateToStr()}. Não é permitido emitir um novo visto!");

                        //TFS 3115
                        //var dt = empresaSistema.EmpresaSistemaMovimentos.OrderBy(x => x.EmpresaSistemaMovimentoID).LastOrDefault(x => x.TipoEmpresaSistemaValorID == ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO && x.SituacaoEmpresaSistemaValorID == ESituacaoEmpresaSistema.ATIVA)?.DataValidadeVisto ?? Now;
                        //dt = dt.AddDays(180);

                        ////se a solicitação de visto voi indeferida ou nunca solicitada ou se o prazo já foi cumprido
                        //if (empresaSistema.EmpresaSistemaMovimentos.All(em => em.TipoEmpresaSistemaValorID != ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO)
                        //    || empresaSistema.EmpresaSistemaMovimentos.LastOrDefault(x => x.TipoEmpresaSistemaValorID == ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO && x.SituacaoEmpresaSistemaValorID == ESituacaoEmpresaSistema.INATIVA) != null
                        //    || dt.Date < Today)
                        //    return;

                        //AdicionarQuebraDeRegra($"A empresa {empresaSistema.CpfCnpj.FormatarCNPJ()} - {empresaSistema.Nome} possui visto emitido. Só podera emitir um novo visto após a data de {dt.ToShortDateString()}!");

                        var dataEmissao = empresaSistema.EmpresaSistemaMovimentos.OrderBy(x => x.EmpresaSistemaMovimentoID).LastOrDefault(x => x.TipoEmpresaSistemaValorID == ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO && x.SituacaoEmpresaSistemaValorID == ESituacaoEmpresaSistema.ATIVA)?.DataEmissaoVisto;
                        if (dataEmissao.HasValue && dataEmissao.Value.Date.AddMonths(12) > DateTime.Today)                         
                            AdicionarQuebraDeRegra($"A empresa {empresaSistema.CpfCnpj.FormatarCNPJ()} - {empresaSistema.Nome} possui visto emitido. Só podera emitir um novo visto após 12 meses da data {dataEmissao.DateToStr()}!");
                        
                    }
                    break;
            }
        }
        private void VerificaSeTipoEmpresaPermitiSolicitarServico(PessoaJuridica pessoaJuridica, EServicoPessoaJuridica servicoPessoaJuridica)
        {
            pessoaJuridica.VerificaSeTipoEmpresaPermitiSolicitarServico(servicoPessoaJuridica);
            if (pessoaJuridica.EhValido) return;

            EhValido = false;
            AdicionarMensagens(pessoaJuridica.ObterMensagens());
        }
        private void ConfigurarConversaoVistoParaRegistro(EmpresaSistema empresaSistema)
        {
            var solicitacoesDeVistoInclusaoResponsavelTecnicoConfirmadas = repository.ObterSomente(x => x.SituacaoValorID == ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO
            && x.PessoaID == Entidade.PessoaID
            && new[]
            {
                EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços,
                EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico
            }.Contains((EServicoPessoaJuridica)x.ServicoID));

            if (empresaSistema != null
                && empresaSistema.SituacaoEmpresaSistemaValorID == ESituacaoEmpresaSistema.ATIVA
                && new[] { ETipoEmpresaSistema.VISTO_LICITAÇÃO, ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO }.Contains(empresaSistema.TipoEmpresaSistemaValorID)
                && solicitacoesDeVistoInclusaoResponsavelTecnicoConfirmadas.Any(s => s.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.Any())
                && empresaSistema.ProfissionaisQuadroTecnico.Any(pqt => pqt.SituacaoValorID == ESituacao.ATIVO))
                Entidade.ConversaoVistoParaRegistro = true;
        }
        private void VerificaSePossuiDividaAtivaDeAnuidadeComPagamentoAtrasado(EmpresaSistema empresaSistema)
        {
            if (empresaSistema == null) return;

            empresaSistema.VerificaSePossuiDividaAtivaDeAnuidadeComPagamentoAtrasado();
            if (empresaSistema.EhValido) return;

            EhValido = false;
            AdicionarMensagens(empresaSistema.ObterMensagens());
        }
    }
}