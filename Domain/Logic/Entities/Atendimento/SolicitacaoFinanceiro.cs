namespace Domain.Logic.Entities.Atendimento
{
    using Cadastro.PF.Profissional;
    using Cadastro.PJ.Empresa;
    using ConstantTypes;
    using ConstantTypes.Atendimento;
    using System.Linq;

    public partial class Solicitacao
    {
        internal void ExecutarRotinaAposRecebimentoPorBaixaAutomaticaOuRetornoOnline(int usuarioID)
        {
            AtribuirSituacaoAposPagamento(usuarioID);
            if (!EhValido) return;

            //RealizarAtivacaoProfissionalOuEmpresa(usuarioID);
            //if (!EhValido) return;

            //RealizarInativacaoProfissionalOuEmpresa(usuarioID);
            //if (!EhValido) return;

            AtribuirNoBoletoExecutouRotinaAposBaixa(usuarioID);
        }

        internal bool FinanceiroSolicitacaoEstaQuite()
        {
            return TitulosComSituacao(ESituacaoTitulo.ATIVO).Where(x => !x.AnuidadesEmpresaAtivas.Any() && !x.AnuidadesProfissionalAtivas.Any()).All(t => t.TituloEstaQuitado);
        }

        private void AtribuirNoBoletoExecutouRotinaAposBaixa(int usuarioID)
        {
            foreach (var titulo in TitulosComSituacao(ESituacaoTitulo.ATIVO).Where(x => !x.AnuidadesEmpresaAtivas.Any() && !x.AnuidadesProfissionalAtivas.Any()))
            {
                for (var numeroParcela = 1; numeroParcela < titulo.TotalParcelas + 1; numeroParcela++)
                {
                    var boleto = titulo.ObterBoletoPorParcelaComBaixaPorRetornoENaoExecutouRotinaPosBaixa(numeroParcela);
                    if (boleto == null) continue;

                    boleto.AtribuirExecutouRotinaAposBaixa(EBoleano.SIM, usuarioID);
                    if (boleto.EhValido) continue;

                    AdicionarQuebrasDeRegra(boleto.ObterMensagens());
                    return;
                }
            }
        }
        private void AtribuirSituacaoAposPagamento(int usuarioID)
        {
            if (Processo != null) return;

            if (FinanceiroSolicitacaoEstaQuite())
                AtribuirSituacaoPago(usuarioID);
            else
                AtribuirSituacaoAguardandoPagamento(usuarioID);
        }
        private void AtribuirSituacaoPago(int usuarioID)
        {
            ConfigurarSituacaoDeAcordoComADocumentacao(usuarioID);

            AdicionarSituacao(new SolicitacaoSituacao(ESituacaoSolicitacao.PAGO, usuarioID));
        }
        private void ConfigurarSituacaoDeAcordoComADocumentacao(int usuarioID)
        {
            if (!ItensConferencia.Any() || Situacoes.Any(s => s.SituacaoValorID == ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO))
                SituacaoValorID = ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO;
            else
            {
                var situacao = ObterUltimaSituacaoDiferenteDasSituacoes(new[] { ESituacaoSolicitacao.PAGO, ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO, ESituacaoSolicitacao.PENDENTE })?.SituacaoValorID;
                if (!situacao.HasValue && ItensConferencia.Any())
                    situacao = ESituacaoSolicitacao.AGUARDANDO_DOCUMENTAÇÃO;

                situacao = situacao ?? ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO;
                SituacaoValorID = situacao.Value;

                if (Situacoes.All(s => s.SituacaoValorID != SituacaoValorID))
                    AdicionarSituacao(new SolicitacaoSituacao(SituacaoValorID, usuarioID));
            }
        }
        private void AtribuirSituacaoAguardandoPagamento(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO) return;

            SituacaoValorID = ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO;
            AdicionarSituacao(new SolicitacaoSituacao(ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO, usuarioID));
        }
        private SolicitacaoSituacao ObterUltimaSituacaoDiferenteDasSituacoes(ESituacaoSolicitacao[] situacoes)
        {
            return Situacoes.OrderBy(s => s.DataCadastro).LastOrDefault(s => !situacoes.Contains(s.SituacaoValorID));
        }
        //private void RealizarAtivacaoProfissionalOuEmpresa(int usuarioID)
        //{
        //    if (!TitulosComSituacao(ESituacaoTitulo.ATIVO).Any(t => t.GuiasAtivas.Any(g => g.Boleto.EstaBaixadoAutomaticoOuPorRetornoOnline()))) return;

        //    if (TitulosComSituacao(ESituacaoTitulo.ATIVO).Any(t => t.AnuidadesEmpresaAtivas.Any()))
        //    {
        //        if (!TitulosComSituacao(ESituacaoTitulo.ATIVO).Any(t => t.AnuidadesEmpresaAtivas.Any(a => a.TipoAnuidadeEhPrimeiraAnuidadeOuProporcionalReabilitacao()) || (t.EhRenegociacao && t.TitulosOrigem.Any(to => to.AnuidadesEmpresa.Any(a => a.TipoAnuidadeEhPrimeiraAnuidadeOuProporcionalReabilitacao()))))) return;

        //        var empresa = (EmpresaSistema)Pessoa;
        //        var tipoAnuidadeEmpresaValorID = TitulosComSituacao(ESituacaoTitulo.ATIVO).First(t => t.AnuidadesEmpresaAtivas.Any()).AnuidadesEmpresaAtivas.Last().TipoAnuidadeValorID;
        //        empresa.AtivarEmpresaPorPagamentoAnuidade(tipoAnuidadeEmpresaValorID, SolicitacaoID, usuarioID);
        //        if (empresa.EhValido) return;

        //        AdicionarQuebrasDeRegra(empresa.ObterMensagens());
        //        return;
        //    }

        //    if (TitulosComSituacao(ESituacaoTitulo.ATIVO).Any(t => t.AnuidadesProfissionalAtivas.Any()))
        //    {
        //        if (!TitulosComSituacao(ESituacaoTitulo.ATIVO).Any(t => t.AnuidadesProfissionalAtivas.Any(a => a.TipoAnuidadeEhPrimeiraAnuidadeOuProporcionalReabilitacao()) || (t.EhRenegociacao && t.TitulosOrigem.Any(to => to.AnuidadesProfissional.Any(a => a.TipoAnuidadeEhPrimeiraAnuidadeOuProporcionalReabilitacao()))))
        //            || !Processo.VerificaSePodeExecutarAtivacaoRegistroPFNaBaixaFinanceiro()) return;

        //        var profissional = (ProfissionalSistema)Pessoa;
        //        var tipoAnuidadeProfissionalValorID = TitulosComSituacao(ESituacaoTitulo.ATIVO).First(t => t.AnuidadesProfissionalAtivas.Any()).AnuidadesProfissionalAtivas.Last().TipoAnuidadeValorID;
        //        profissional.AtivarProfissionalPorPagamentoAnuidade(tipoAnuidadeProfissionalValorID, usuarioID);
        //        if (profissional.EhValido) return;

        //        AdicionarQuebrasDeRegra(profissional.ObterMensagens());
        //    }
        //}
        private void RealizarInativacaoProfissionalOuEmpresa(int usuarioID)
        {
            if (!FinanceiroSolicitacaoEstaQuite()) return;

            switch (ServicoID)
            {
                case (int)EServicoPF.Interrupção_de_Registro:
                    {
                        var profissional = (ProfissionalSistema)Pessoa;
                        if (profissional.SituacaoProfissionalValorID == ESituacaoProfissionalSistema.ATIVO)
                        {
                            profissional.InterromperRegistro(EMotivoSituacaoProfissionalSistema.INTERRUPÇÃO_DE_REGISTRO, SolicitacaoID, usuarioID);
                            if (profissional.EhValido) return;

                            AdicionarQuebrasDeRegra(profissional.ObterMensagens());
                        }
                        break;
                    }
                case (int)EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica:
                    {
                        var empresa = (EmpresaSistema)Pessoa;
                        empresa.Inativar(EMotivoSituacaoEmpresaSistema.CANCELAMENTO_DE_REGISTRO, usuarioID);
                        if (empresa.EhValido) return;

                        AdicionarQuebrasDeRegra(empresa.ObterMensagens());
                        break;
                    }
            }
        }
    }
}