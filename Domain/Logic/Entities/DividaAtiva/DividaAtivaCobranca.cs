namespace Domain.Logic.Entities.DividaAtiva
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using Executiva;
    using Financeiro;
    using FluentDateTime;
    using MemoriaCalculo;
    using Processo.Administrativo.Documento;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using TermoConfissao;
    using static System.DateTime;

    public class DividaAtivaCobranca : BaseEntity
    {
        public const int NumeroOrdemInicial = 1;

        public DividaAtivaCobranca() { }

        public DividaAtivaCobranca(ETipoCobrancaDividaAtiva tipoCobrancaValorID, EFaseDividaAtiva faseValorID, int ordem, int usuarioID)
        {
            PreencherCamposCadastro(tipoCobrancaValorID, faseValorID, ordem, usuarioID);
        }

        public DividaAtivaCobranca(DividaAtivaCartaCobranca dividaAtivaCartaCobranca, int ordem, int usuarioID)
        {
            PreencherCamposCadastro(ETipoCobrancaDividaAtiva.Carta_de_Cobrança, EFaseDividaAtiva.Administrativa, ordem, usuarioID);
            CartaCobranca = dividaAtivaCartaCobranca;
        }

        public DividaAtivaCobranca(DividaAtivaCADIN cadin, int ordem, int usuarioID)
        {
            PreencherCamposCadastro(ETipoCobrancaDividaAtiva.CADIN, EFaseDividaAtiva.Administrativa, ordem, usuarioID);
            CADIN = cadin;
        }

        public DividaAtivaCobranca(DividaAtivaNotificacaoInscricao notificacao, int ordem, int usuarioID)
        {
            PreencherCamposCadastro(ETipoCobrancaDividaAtiva.Notificação_de_Inscrição, EFaseDividaAtiva.Administrativa, ordem, usuarioID);
            NotificacaoInscricao = notificacao;
        }

        public DividaAtivaCobranca(DividaAtivaTermoInscricao termo, int ordem, int usuarioID)
        {
            PreencherCamposCadastro(ETipoCobrancaDividaAtiva.Termo_de_Inscrição, EFaseDividaAtiva.Administrativa, ordem, usuarioID);
            TermoInscricao = termo;
        }

        public DividaAtivaCobranca(ETipoCobrancaDividaAtiva tipoCobrancaValorID, EFaseDividaAtiva faseValorID, DividaAtivaCertidao certidaoDividaAtiva, int ordem, int usuarioID)
        {
            PreencherCamposCadastro(tipoCobrancaValorID, faseValorID, ordem, usuarioID);
            CertidaoDividaAtiva = certidaoDividaAtiva;
            DividaAtivaCertidaoID = certidaoDividaAtiva.DividaAtivaCertidaoID;
        }

        public int DividaAtivaCobrancaID { get; set; }
        public int? DividaAtivaCertidaoID { get; set; }
        public int? DividaAtivaCartaCobrancaID { get; set; }
        public int? DividaAtivaCADINID { get; set; }
        public EFaseDividaAtiva FaseValorID { get; set; }
        public int? DividaAtivaCobrancaControlePagamentoValidoID { get; set; }
        public ETipoCobrancaDividaAtiva TipoCobrancaValorID { get; set; }
        public decimal Valor { get; set; }
        public ESituacaoPagamentoDividaAtivaCobranca? SituacaoPagamentoValorID { get; set; }
        public ESituacaoDividaAtivaCobranca SituacaoValorID { get; set; }
        public int Ordem { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual DividaAtivaCobrancaExecucaoFiscal ExecucaoFiscal { get; set; }
        public virtual DividaAtivaCertidao CertidaoDividaAtiva { get; set; }
        public virtual DividaAtivaCartaCobranca CartaCobranca { get; set; }
        public virtual DividaAtivaCADIN CADIN { get; set; }
        public virtual DividaAtivaCobrancaControlePagamento ControlePagamentoValido { get; set; }
        public virtual DividaAtivaNotificacaoInscricao NotificacaoInscricao { get; set; }
        public virtual DividaAtivaTermoInscricao TermoInscricao { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<DividaAtiva> Dividas { get; set; } = new List<DividaAtiva>();
        public virtual ICollection<DividaAtivaCobrancaMemoriaCalculo> MemoriasDeCalculos { get; set; } = new List<DividaAtivaCobrancaMemoriaCalculo>();
        public virtual ICollection<DividaAtivaCobrancaControlePagamento> ControlesDePagamentos { get; set; } = new List<DividaAtivaCobrancaControlePagamento>();

        public IEnumerable<DividaAtivaCobrancaControlePagamento> ControlesDePagamentosAtivos => ControlesDePagamentos.Where(a => a.SituacaoValorID == ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO);
        public IEnumerable<DividaAtivaCobrancaControlePagamento> ControlesDePagamentosCancelados => ControlesDePagamentos.Where(a => a.SituacaoValorID == ESituacaoDividaAtivaCobrancaControlePagamento.CANCELADO);



        internal bool EstaPago()
        {
            return new[] { ESituacaoPagamentoDividaAtivaCobranca.PAGO, ESituacaoPagamentoDividaAtivaCobranca.PAGO_EM_CARTÓRIO, ESituacaoPagamentoDividaAtivaCobranca.PAGO_EM_JUÍZO }.Contains(SituacaoPagamentoValorID ?? 0);
        }

        public void AtribuirSituacaoPagamentoParaConclusaoDividaAtiva(int usuarioID)
        {
            if (ControlePagamentoValido?.Pagamento == null) return;

            AtribuirSituacaoPagamento(ControlePagamentoValido.Pagamento.Titulo.TituloEstaQuitadoPorBaixaAutomatica() ? ESituacaoPagamentoDividaAtivaCobranca.PAGO : ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO, usuarioID);
        }

        internal void VerificaSeEstaComSituacaoDePagamento(ESituacaoPagamentoDividaAtivaCobranca situacaoValorID)
        {
            if (SituacaoPagamentoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"A cobrança não está com a situação de pagamento {situacaoValorID.Descricao()}!");
        }

        internal void VerificaSeEstaComSituacaoDePagamento(ESituacaoPagamentoDividaAtivaCobranca[] situacoes)
        {
            if(situacoes.Contains(SituacaoPagamentoValorID ?? 0)) return;

            AdicionarQuebraDeRegra($"A cobrança não está com a situação de pagamento {string.Join(" ou ", situacoes.Select(x=>x.Descricao()))}!");
        }

        internal void AtribuirSituacaoPagamento(ESituacaoPagamentoDividaAtivaCobranca? situacaoPagamentoValorID, int usuarioID)
        {
            SituacaoPagamentoValorID = situacaoPagamentoValorID;
            AtualizarUsuarioEDataDeAtualizacao(usuarioID);
        }

        internal bool PossuiCDAGerada()
        {
            return new[] { ETipoCobrancaDividaAtiva.CDA, ETipoCobrancaDividaAtiva.CDA_Residual, ETipoCobrancaDividaAtiva.Protesto }.Contains(TipoCobrancaValorID);
        }

        internal string ObterDescricaoParaMemoriaCalculo()
        {
            var str = TipoCobrancaValorID.Descricao();

            switch (TipoCobrancaValorID)
            {
                case ETipoCobrancaDividaAtiva.CDA:
                case ETipoCobrancaDividaAtiva.CDA_Residual:
                    str += $"<br> Número: <b>{CertidaoDividaAtiva.NumeroFormatado}</b> ";
                    str += $"<br> Data Emissão: <b>{CertidaoDividaAtiva.DataEmissao.DateToStr()}</b> ";
                    break;
                case ETipoCobrancaDividaAtiva.Protesto:
                    str += $"<br> CDA Número: <b>{CertidaoDividaAtiva.NumeroFormatado}</b> ";
                    str += $"<br> Data Emissão CDA: <b>{CertidaoDividaAtiva.DataEmissao.DateToStr()}</b> ";
                    break;
                case ETipoCobrancaDividaAtiva.CADIN:
                    str += $"<br> Data Envio: <b>{CADIN?.DataEnvio?.DateToStr()}</b> ";
                    break;
                case ETipoCobrancaDividaAtiva.Carta_de_Cobrança:
                    str += $"<br> Data Emissão: <b>{CartaCobranca.DataEmissao.DateToStr()}</b> ";
                    break;
                case ETipoCobrancaDividaAtiva.Notificação_de_Inscrição:
                    str += $"<br> Número: <b>{NotificacaoInscricao.ObterNumero()}</b> ";
                    str += $"<br> Data Emissão: <b>{NotificacaoInscricao.DataEmissao.DateToStr()}</b> ";
                    break;
                case ETipoCobrancaDividaAtiva.Termo_de_Inscrição:
                    str += $"<br> Número: <b>{TermoInscricao.ObterNumero()}</b> ";
                    str += $"<br> Data Emissão: <b>{TermoInscricao.DataEmissao.DateToStr()}</b> ";
                    break;
                case ETipoCobrancaDividaAtiva.Execução_Fiscal:
                    break;
            }

            return str;
        }

        public string ObterDescricaoParaGerarBoleto()
        {
            if (!new[] { ETipoCobrancaDividaAtiva.CDA, ETipoCobrancaDividaAtiva.CDA_Residual, ETipoCobrancaDividaAtiva.Protesto,ETipoCobrancaDividaAtiva.Notificação_de_Inscrição,ETipoCobrancaDividaAtiva.Termo_de_Inscrição }.Contains(TipoCobrancaValorID)) return string.Empty;

            var str = $"<br>{TipoCobrancaValorID.Descricao()}";
            switch (TipoCobrancaValorID)
            {
                case ETipoCobrancaDividaAtiva.CDA:
                case ETipoCobrancaDividaAtiva.CDA_Residual:
                    str += $"<br> Número : <b>{CertidaoDividaAtiva.NumeroFormatado}</b>";
                    break;
                case ETipoCobrancaDividaAtiva.Protesto:
                    str += $"<br> CDA Número : <b>{CertidaoDividaAtiva.NumeroFormatado}</b>";
                    break;
                case ETipoCobrancaDividaAtiva.Notificação_de_Inscrição:
                    str += $"<br> Número: <b>{NotificacaoInscricao.ObterNumero()}</b>";
                    break;
                case ETipoCobrancaDividaAtiva.Termo_de_Inscrição:
                    str += $"<br> Número: <b>{TermoInscricao.ObterNumero()}</b>";
                    break;
            }

            return str;
        }

        public DateTime ObterDataInicioParaCalculo()
        {
            switch (TipoCobrancaValorID)
            {
                case ETipoCobrancaDividaAtiva.CDA:
                case ETipoCobrancaDividaAtiva.CDA_Residual:
                case ETipoCobrancaDividaAtiva.Protesto:
                    return CertidaoDividaAtiva.DataEmissao;
                case ETipoCobrancaDividaAtiva.CADIN:
                    return CADIN.DataEnvio ?? DataCadastro;
                case ETipoCobrancaDividaAtiva.Carta_de_Cobrança:
                    return CartaCobranca.DataEmissao;
                case ETipoCobrancaDividaAtiva.Notificação_de_Inscrição:
                    return NotificacaoInscricao.DataEmissao;
                case ETipoCobrancaDividaAtiva.Termo_de_Inscrição:
                    return TermoInscricao.DataEmissao;
                case ETipoCobrancaDividaAtiva.Execução_Fiscal:
                    return MinValue;
            }

            return MinValue;
        }

        internal void VerificaSePossuiPagamentoAtivo()
        {
            if (PossuiPagamentoAtivo()) return;

            AdicionarQuebraDeRegra("Cobrança não possui pagamento ativo!");
        }

        internal void VerificaSePossuiPagamentoValido()
        {
            if (ControlePagamentoValido != null) return;

            AdicionarQuebraDeRegra("Cobrança não possui pagamento válido!");
        }

        internal void VerificaSeCobrancaEhDoTipo(ETipoCobrancaDividaAtiva tipoCobrancaValorID)
        {
            if (TipoCobrancaValorID == tipoCobrancaValorID) return;

            AdicionarQuebraDeRegra($"A Cobrança não é do tipo {tipoCobrancaValorID.Descricao()}!");
        }

        private void VerificaSePodeInformarValorProcessoFisico()
        {
            if (!MemoriasDeCalculos.Any()) return;

            AdicionarQuebraDeRegra("Não é permitido informar valor para cobranças que possuam memória de cálculo!");
        }

        internal void VerificaSePossuiMemoriaDeCalculo()
        {
            if (MemoriasDeCalculos.Any()) return;

            AdicionarQuebraDeRegra("Cobrança não possui memória de cálculo!");
        }

        internal void InformarValorProcessoFisico(decimal valor)
        {
            VerificaSePodeInformarValorProcessoFisico();
            if (!EhValido) return;

            Valor = valor;
        }

        internal void InformarOuAtualizarCADIN(DividaAtivaCADIN cadin, DateTime dataRecebimentoProcesso)
        {
            if (DividaAtivaCADINID.HasValue)
                CADIN.Atualizar(cadin);
            else
                CADIN = cadin;
        }

        internal void InformarOuAtualizarPagamento(Titulo titulo, int usuarioID)
        {
            if (DividaAtivaCobrancaControlePagamentoValidoID.HasValue)
                ControlePagamentoValido.AtualizarPagamento(titulo.TituloID, usuarioID);
            else
                AtribuirControlePagamentoValido(new DividaAtivaCobrancaControlePagamento(this, titulo, usuarioID));

            if (ControlePagamentoValido.EstadoValido()) return;

            AdicionarQuebrasDeRegra(ControlePagamentoValido.ObterMensagens());
        }

        public void InformarExecucaoFiscalProcessoFisico(DividaAtivaCobrancaExecucaoFiscal execucaoFiscal, decimal valor, List<DividaAtiva> dividas, int usuarioID)
        {
            InformarExecucaoFiscalProcessoDigitalOuFisico(false, execucaoFiscal, valor, dividas, usuarioID);
        }

        public void InformarExecucaoFiscalProcessoDigital(DividaAtivaCobrancaExecucaoFiscal execucaoFiscal, List<DividaAtiva> dividas, int usuarioID)
        {
            InformarExecucaoFiscalProcessoDigitalOuFisico(true, execucaoFiscal, null, dividas, usuarioID);
        }

        internal bool EstadoValidoCDA()
        {
            VerificaSeCobrancaEhDoTipo(ETipoCobrancaDividaAtiva.CDA);
            EstadoValido();

            if (EhValido && !CertidaoDividaAtiva.EstadoValido()) AdicionarQuebrasDeRegra(CertidaoDividaAtiva.ObterMensagens());

            return EhValido;
        }

        public override bool EstadoValido()
        {
            if (FaseValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a fase!");

            if (TipoCobrancaValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo da cobrança!");
            else
            {
                switch (TipoCobrancaValorID)
                {
                    case ETipoCobrancaDividaAtiva.CDA:
                    case ETipoCobrancaDividaAtiva.CDA_Residual:
                    case ETipoCobrancaDividaAtiva.Protesto:
                        if (CertidaoDividaAtiva == null)
                            AdicionarQuebraDeRegra("Obrigatório informar a CDA!");
                        break;
                    case ETipoCobrancaDividaAtiva.CADIN:
                        if (CADIN == null)
                            AdicionarQuebraDeRegra("Obrigatório informar o CADIN!");
                        else if (!CADIN.EstadoValido()) AdicionarQuebrasDeRegra(CADIN.ObterMensagens());
                        break;
                    case ETipoCobrancaDividaAtiva.Carta_de_Cobrança:
                        if (CartaCobranca == null)
                            AdicionarQuebraDeRegra("Obrigatório informar a Carta de Cobrança!");
                        break;
                    case ETipoCobrancaDividaAtiva.Notificação_de_Inscrição:
                        if (NotificacaoInscricao == null)
                            AdicionarQuebraDeRegra("Obrigatório informar a Notificação de Inscrição!");
                        break;
                    case ETipoCobrancaDividaAtiva.Termo_de_Inscrição:
                        if (TermoInscricao == null)
                            AdicionarQuebraDeRegra("Obrigatório informar o Termo de Inscrição!");
                        break;
                    case ETipoCobrancaDividaAtiva.Execução_Fiscal:
                        if (ExecucaoFiscal == null)
                            AdicionarQuebraDeRegra("Obrigatório informar os dados da Execução Fiscal! ");
                        break;
                }
            }

            if (MemoriasDeCalculos.Any())
            {
                foreach (var memoriaCalculo in MemoriasDeCalculos)
                {
                    if (memoriaCalculo.EstadoValido()) continue;

                    AdicionarQuebrasDeRegra(memoriaCalculo.ObterMensagens());
                }
            }

            if (Valor <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o valor!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            return EhValido;
        }

        internal bool EstadoValidoCobranca(DateTime dataRecebimento)
        {
            return EstadoValidoCobrancaOuCobrancaFisica(dataRecebimento, false);
        }

        internal bool EstadoValidoCobrancaFisica(DateTime dataRecebimento)
        {
            return EstadoValidoCobrancaOuCobrancaFisica(dataRecebimento, true);
        }

        internal void AtualizarInformacaoCartaCobranca(DividaAtivaCartaCobranca dividaAtivaCartaCobranca, int usuarioID)
        {
            if (CartaCobranca == null) return;

            CartaCobranca.AtualizarInformacoes(dividaAtivaCartaCobranca);
            AtualizarUsuarioEDataDeAtualizacao(usuarioID);
        }

        internal void AtualizarInformacaoCDA(DividaAtivaCertidao certidaoDividaAtiva, int usuarioID)
        {
            if (CertidaoDividaAtiva == null) return;

            CertidaoDividaAtiva.AtualizarInformacoesCDA(certidaoDividaAtiva, usuarioID);
            AtualizarUsuarioEDataDeAtualizacao(usuarioID);
        }

        internal void AtualizarInformacaoProtesto(DividaAtivaCertidao dividaAtivaCertidao, int usuarioID)
        {
            if (CertidaoDividaAtiva == null) return;

            CertidaoDividaAtiva.AtualizarInformacaoProtesto(dividaAtivaCertidao.DataEnvioProtesto, dividaAtivaCertidao.DataProtesto, dividaAtivaCertidao.CartorioID, usuarioID);
            AtualizarUsuarioEDataDeAtualizacao(usuarioID);
        }

        internal void InformarDataEnvioProtesto(DateTime dataEnvioProtesto, int usuarioID)
        {
            CertidaoDividaAtiva.InformarDataEnvioProtesto(dataEnvioProtesto, usuarioID);
            if (CertidaoDividaAtiva.EhValido)
            {
                AtualizarUsuarioEDataDeAtualizacao(usuarioID);
                return;
            }

            AdicionarQuebrasDeRegra(CertidaoDividaAtiva.ObterMensagens());
        }

        internal void Ativar(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoDividaAtivaCobranca.ATIVA) return;

            AtualizarSituacao(ESituacaoDividaAtivaCobranca.ATIVA, usuarioID);

            if (new[] { ETipoCobrancaDividaAtiva.CDA, ETipoCobrancaDividaAtiva.CDA_Residual }.Contains(TipoCobrancaValorID))
                CertidaoDividaAtiva.Ativar(usuarioID);
        }

        internal void Excluir(int usuarioID)
        {
            VerificaSePodeExcluir();
            if (!EhValido) return;

            CancelarOuExcluir(ESituacaoDividaAtivaCobranca.EXCLUÍDA, usuarioID);
        }

        internal void Cancelar(int usuarioID)
        {
            VerificaSePodeCancelar();
            if (!EhValido) return;

            CancelarOuExcluir(ESituacaoDividaAtivaCobranca.CANCELADA, usuarioID);
        }

        internal void AdicionarMemoriaDeCalculoAutoInfracao(DividaAtivaAI dividaAtiva, DividaAtivaMemoriaCalculo memoriaCalculo, int usuarioID)
        {
            AdicionarMemoriaDeCalculo(new DividaAtivaCobrancaMemoriaCalculo(dividaAtiva, memoriaCalculo, usuarioID));
        }

        internal void AdicionarMemoriaDeCalculoAnuidade(DividaAtivaAnuidade dividaAtivaAnuidade, DividaAtivaMemoriaCalculo memoriaCalculo, int usuarioID)
        {
            AdicionarMemoriaDeCalculo(new DividaAtivaCobrancaMemoriaCalculo(dividaAtivaAnuidade, memoriaCalculo, usuarioID));
        }

        internal void AdicionarMemoriaDeCalculoTermoRescindido(DividaAtivaTCRescindido termoRescindido, DividaAtivaMemoriaCalculo memoriaCalculo, int usuarioID)
        {
            AdicionarMemoriaDeCalculo(new DividaAtivaCobrancaMemoriaCalculo(termoRescindido, memoriaCalculo, usuarioID));
        }

        internal bool PossuiPagamentoAtivo()
        {
            return ControlePagamentoValido?.SituacaoValorID == ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO && ControlePagamentoValido?.Pagamento?.SituacaoValorID == ESituacaoDividaAtivaCobrancaPagamento.ATIVO;
        }

        internal void InformarAnexoCDA(ProcessoAdmDocumento processoAdmDocumento, int usuarioID)
        {
            CertidaoDividaAtiva.InformarAnexo(processoAdmDocumento, usuarioID);
            AtualizarUsuarioEDataDeAtualizacao(usuarioID);
        }

        internal void InformarDataPagamentoCartorio(DateTime dataPagamentoCartorio, int usuarioID)
        {
            CertidaoDividaAtiva.InformarDataPagamentoCartorio(dataPagamentoCartorio, usuarioID);
            if (CertidaoDividaAtiva.EhValido)
            {
                AtualizarUsuarioEDataDeAtualizacao(usuarioID);
                return;
            }

            AdicionarQuebrasDeRegra(CertidaoDividaAtiva.ObterMensagens());
        }

        internal void AdicionarControlePagamento(Titulo titulo, DividaAtivaPagamentoMemoriaCalculo memoriaCalculo, int usuarioID)
        {
            AtribuirControlePagamentoValido(new DividaAtivaCobrancaControlePagamento(this, titulo, memoriaCalculo, usuarioID));
            ControlePagamentoValido.EstadoValido();
            if (ControlePagamentoValido.EhValido) return;

            AdicionarQuebrasDeRegra(ControlePagamentoValido.ObterMensagens());
        }

        internal void AdicionarControlePagamento(DividaAtivaCobrancaExecFiscMemoriaPag memoriaPagamentoExecucaoFiscal, Titulo titulo, Titulo tituloHonorariosSucumbencia, int usuarioID)
        {
            AtribuirControlePagamentoValido(new DividaAtivaCobrancaControlePagamento(this, memoriaPagamentoExecucaoFiscal, titulo, tituloHonorariosSucumbencia, usuarioID));
            ControlePagamentoValido.EstadoValido();
            if (ControlePagamentoValido.EhValido) return;

            AdicionarQuebrasDeRegra(ControlePagamentoValido.ObterMensagens());
        }

        public bool PodeCancelarPagamento()
        {
            return ControlePagamentoValido != null
                && ControlePagamentoValido.SituacaoValorID == ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO
                && ControlePagamentoValido.Pagamento != null
                && ControlePagamentoValido.Pagamento.SituacaoValorID == ESituacaoDividaAtivaCobrancaPagamento.ATIVO
                && !ControlePagamentoValido.Pagamento.Titulo.ObterValorPago(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO).HasValue
                && (ControlePagamentoValido.Pagamento.DividaAtivaTermoConfissao == null || ControlePagamentoValido.Pagamento.DividaAtivaTermoConfissao.PodeCancelar());
        }

        public void CancelarPagamento(int usuarioID)
        {
            VerificaSePodeCancelarControlePagamento();
            if (!EhValido) return;

            ControlePagamentoValido.Cancelar(usuarioID);
            if (!ControlePagamentoValido.EhValido)
            {
                AdicionarQuebrasDeRegra(ControlePagamentoValido.ObterMensagens());
                return;
            }

            AtribuirControlePagamentoValido(null);
            AtribuirSituacaoPagamento(null, usuarioID);
            AtualizarUsuarioEDataDeAtualizacao(usuarioID);
        }

        internal bool PodeGerarBoletoDeEmolumentoCartorio()
        {
            return TipoCobrancaValorID == ETipoCobrancaDividaAtiva.Protesto && CertidaoDividaAtiva.DataEnvioProtesto <= new DateTime(2019, (int)EMes.NOVEMBRO, 1).LastDayOfMonth();
        }

        internal void AtribuirCobrancaValidaAposEnviarParaExecucaoFiscal()
        {
            foreach (var dividaAtiva in Dividas)
            {
                dividaAtiva.AtribuirUltimaCobrancaValida(this);
            }
        }

        public void AtribuirControlePagamentoValido(DividaAtivaCobrancaControlePagamento controlePagamentoValido)
        {
            ControlePagamentoValido = controlePagamentoValido;
        }

        public void VerificaSePodeCancelarControlePagamento()
        {
            if (ControlePagamentoValido == null)
            {
                AdicionarQuebraDeRegra("Não possui controle de pagamento válido!");
                return;
            }

            ControlePagamentoValido.VerificaSePodeSerCancelado();
            if (ControlePagamentoValido.EhValido) return;

            AdicionarQuebrasDeRegra(ControlePagamentoValido.ObterMensagens());
        }

        internal void InformarDataCADIN(DividaAtivaCADINHistorico informarDataCADINTela, int usuarioID)
        {
            CADIN.InformarDataCADIN(informarDataCADINTela, usuarioID);
            if (CADIN.EhValido)
            {
                if (informarDataCADINTela.TipoDataValorID != ETipoDataCADIN.Exclusão) return;

                Cancelar(usuarioID);
                return;
            }

            AdicionarQuebrasDeRegra(CADIN.ObterMensagens());
        }

        private bool EstadoValidoCobrancaOuCobrancaFisica(DateTime dataRecebimento, bool ehCobrancaFisica)
        {
            if (!EstadoValido()) return EhValido;

            if (!ehCobrancaFisica && Ordem <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a ordem!");

            if (PossuiPagamentoAtivo() && !ControlePagamentoValido.EstadoValido())
                AdicionarQuebrasDeRegra(ControlePagamentoValido.ObterMensagens());

            switch (TipoCobrancaValorID)
            {
                case ETipoCobrancaDividaAtiva.CDA:
                case ETipoCobrancaDividaAtiva.CDA_Residual:
                    CertidaoDividaAtiva.EstadoValidoCDAFisica(dataRecebimento);
                    if (!CertidaoDividaAtiva.EhValido) AdicionarQuebrasDeRegra(CertidaoDividaAtiva.ObterMensagens());
                    break;
                case ETipoCobrancaDividaAtiva.CADIN:
                    CADIN.EstadoValidoFisico(dataRecebimento);
                    if (!CADIN.EhValido) AdicionarQuebrasDeRegra(CADIN.ObterMensagens());
                    break;
                case ETipoCobrancaDividaAtiva.Carta_de_Cobrança:
                    if (ehCobrancaFisica)
                        CartaCobranca.EstadoValidoCartaCobrancaFisica(dataRecebimento);
                    else
                        CartaCobranca.EstadoValidoCartaCobrancaDigital(dataRecebimento);

                    if (!CartaCobranca.EhValido) AdicionarQuebrasDeRegra(CartaCobranca.ObterMensagens());
                    break;
                case ETipoCobrancaDividaAtiva.Notificação_de_Inscrição:
                    if (!NotificacaoInscricao.EstadoValido()) AdicionarQuebrasDeRegra(NotificacaoInscricao.ObterMensagens());
                    break;
                case ETipoCobrancaDividaAtiva.Termo_de_Inscrição:
                    if (!TermoInscricao.EstadoValido()) AdicionarQuebrasDeRegra(TermoInscricao.ObterMensagens());
                    break;
                case ETipoCobrancaDividaAtiva.Protesto:
                    CertidaoDividaAtiva.EstadoValidoCDAFisica(dataRecebimento);
                    CertidaoDividaAtiva.EstadoValidoProtesto();
                    if (!CertidaoDividaAtiva.EhValido) AdicionarQuebrasDeRegra(CertidaoDividaAtiva.ObterMensagens());
                    break;
                case ETipoCobrancaDividaAtiva.Execução_Fiscal:
                    break;
            }

            return EhValido;
        }
        private void CancelarOuExcluir(ESituacaoDividaAtivaCobranca situacaoValorID, int usuarioID)
        {
            AtualizarSituacao(situacaoValorID, usuarioID);

            if (new[] { ETipoCobrancaDividaAtiva.CDA, ETipoCobrancaDividaAtiva.CDA_Residual }.Contains(TipoCobrancaValorID))
                CertidaoDividaAtiva.Cancelar(usuarioID);
            else if (ETipoCobrancaDividaAtiva.Protesto == TipoCobrancaValorID)
                CertidaoDividaAtiva.AtualizarInformacaoProtesto(null, null, null, usuarioID);

            if (!DividaAtivaCobrancaControlePagamentoValidoID.HasValue) return;

            ControlePagamentoValido.Cancelar(usuarioID);
            if (ControlePagamentoValido.EhValido)
            {
                AtribuirControlePagamentoValido(null);
                return;
            }

            AdicionarQuebrasDeRegra(ControlePagamentoValido.ObterMensagens());
        }
        private void AtualizarValorSomandoMemoriaDeCalculo()
        {
            if (!MemoriasDeCalculos.Any()) return;

            Valor = MemoriasDeCalculos.Sum(x => x.MemoriaCalculo?.ValorAtualizado ?? 0);
        }
        private void AdicionarMemoriaDeCalculo(DividaAtivaCobrancaMemoriaCalculo cobrancaMemoriaCalculo)
        {
            if (cobrancaMemoriaCalculo.EstadoValido())
            {
                MemoriasDeCalculos.Add(cobrancaMemoriaCalculo);
                AtualizarValorSomandoMemoriaDeCalculo();
                return;
            }

            AdicionarMensagens(cobrancaMemoriaCalculo.ObterMensagens());
            EhValido = false;
        }
        private void AtualizarSituacao(ESituacaoDividaAtivaCobranca situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            AtualizarUsuarioEDataDeAtualizacao(usuarioID);
        }
        internal void AtualizarUsuarioEDataDeAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
        private void PreencherCamposCadastro(ETipoCobrancaDividaAtiva tipoCobrancaValorID, EFaseDividaAtiva faseValorID, int ordem, int usuarioID)
        {
            TipoCobrancaValorID = tipoCobrancaValorID;
            FaseValorID = faseValorID;
            Ordem = ordem;
            SituacaoValorID = ESituacaoDividaAtivaCobranca.ATIVA;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }
        private void VerificaSePodeCancelar()
        {
            if (SituacaoValorID == ESituacaoDividaAtivaCobranca.CANCELADA)
                AdicionarQuebraDeRegra("Cobrança já foi cancelada!");

            if (SituacaoPagamentoValorID.HasValue && new[] { ESituacaoPagamentoDividaAtivaCobranca.PAGO, ESituacaoPagamentoDividaAtivaCobranca.PAGO_EM_CARTÓRIO }.Contains(SituacaoPagamentoValorID.Value))
                AdicionarQuebraDeRegra("Não é permitido cancelar cobrança que possua pagamento realizado!");
        }
        private void VerificaSePodeExcluir()
        {
            if (SituacaoValorID == ESituacaoDividaAtivaCobranca.EXCLUÍDA)
                AdicionarQuebraDeRegra("Cobrança já foi excluída!");
        }
        private void InformarExecucaoFiscalProcessoDigitalOuFisico(bool digital, DividaAtivaCobrancaExecucaoFiscal execucaoFiscal, decimal? valor, List<DividaAtiva> dividas, int usuarioID)
        {
            foreach (var divida in dividas)
            {
                divida.EnviarParaExecucaoFiscal(usuarioID);
                if (divida.EhValido)
                {
                    execucaoFiscal.CertidoesDividaAtiva.Add(divida.ObtemUltimaCDAAtiva().CertidaoDividaAtiva);
                    Dividas.Add(divida);
                    continue;
                }

                AdicionarQuebrasDeRegra(divida.ObterMensagens());
            }
            if (!EhValido) return;

            if (!digital)
            {
                InformarValorProcessoFisico(valor ?? 0);
                execucaoFiscal.InformarDataSituacaoEUsuarioDeCadastro(usuarioID, ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL);
                execucaoFiscal.InformarMemoriaDeCalculoProcessoFisico(valor ?? 0, usuarioID);
            }
            else
            {
                execucaoFiscal.InformarDataSituacaoEUsuarioDeCadastro(usuarioID, ESituacaoDividaAtivaExecutiva.AGUARDANDO_INFORMAÇÕES_DA_EXECUÇÃO_FISCAL);
                Valor = execucaoFiscal.MemoriaCalculo.ValorAtualizado;
            }

            execucaoFiscal.AdicionarMovimento(EAcaoDividaAtivaCobrancaExecucaoFiscal.Gerada, usuarioID);
            execucaoFiscal.TipoProcessoValorID = dividas.First().TipoProcessoValorID;

            if (!execucaoFiscal.EhValido)
            {
                AdicionarQuebrasDeRegra(execucaoFiscal.ObterMensagens());
                return;
            }

            ExecucaoFiscal = execucaoFiscal;

            if (!digital)
                execucaoFiscal.VerificaSePodeEnviarProcessoFisicoParaExecucaoFiscal();
            else
                execucaoFiscal.VerificaSePodeEnviarProcessoDigitalParaExecucaoFiscal();

            if (execucaoFiscal.EhValido) return;

            AdicionarQuebrasDeRegra(execucaoFiscal.ObterMensagens());
        }
    }
}