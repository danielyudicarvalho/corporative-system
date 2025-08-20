namespace Domain.Logic.Services.RecuperacaoCredito
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Processo.Administrativo;
    using Entities.Autenticacao;
    using Entities.Processo.Administrativo;
    using Entities.RecuperacaoCredito;
    using System.Collections.Generic;
    using System.Transactions;

    public partial class RecuperacaoCreditoService
    {
        public RecuperacaoCredito SalvarPasso4(RecuperacaoCredito recuperacaoCreditoTela, UsuarioLogado usuarioLogado)
        {
            var recuperacaoCredito = ObterPorIDValidandoPasso(recuperacaoCreditoTela.RecuperacaoCreditoID, EPassoRecuperacaoCredito.Passo_4________Assinatura);
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            recuperacaoCredito.InformarAssinadores(recuperacaoCreditoTela);
            if (!recuperacaoCredito.ValidarAssinadores()) return recuperacaoCredito;

            using (var ts = new TransactionScope())
            {
                CadastrarProcessoAdministrativo(ref recuperacaoCredito, usuarioLogado);
                if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

                recuperacaoCredito.SalvarDadosPasso4(recuperacaoCredito.ProcessoAdministrativo.ProcessoAdministrativoID, usuarioLogado.UsuarioID);
                if (!recuperacaoCredito.ValidarPasso4()) return recuperacaoCredito;

                if (_repository.Atualizar(recuperacaoCredito))
                {
                    recuperacaoCredito.AdicionarMensagem("Passo 4 salvo com sucesso!", ETipoMensagem.SUCESSO);
                    ts.Complete();
                }
                else
                    recuperacaoCredito.AdicionarQuebraDeRegra("Não foi possível salvar o passo 4!");
            }

            return recuperacaoCredito;
        }

        private void CadastrarProcessoAdministrativo(ref RecuperacaoCredito recuperacaoCredito, UsuarioLogado usuarioLogado)
        {
            var processoAdministrativo = ConfigurarProcessoAdministrativo(recuperacaoCredito, usuarioLogado);
            recuperacaoCredito.ProcessoAdministrativo = _novoProcessoAdmService.Novo(processoAdministrativo, usuarioLogado);
            if (recuperacaoCredito.ProcessoAdministrativo.EhValido) return;

            recuperacaoCredito.AdicionarMensagens(recuperacaoCredito.ProcessoAdministrativo.ObterMensagens());
            recuperacaoCredito.EhValido = false;
        }
        private ProcessoAdministrativo ConfigurarProcessoAdministrativo(RecuperacaoCredito recuperacaoCredito, UsuarioLogado usuarioLogado)
        {
            EArea areaID = 0;
            EServico servicoID = 0;

            switch (recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID)
            {
                case ETipoDividaRecuperacaoCredito.Anuidade:
                    areaID = EArea.ÁREA_DE_REGISTRO_E_CADASTRO;
                    servicoID = EServico.Recuperação_de_Crédito________Anuidade;
                    break;
                case ETipoDividaRecuperacaoCredito.Dívida_Ativa:
                    areaID = EArea.ÁREA_DE_DÍVIDA_ATIVA;
                    servicoID = EServico.Recuperação_de_Crédito________Dívida_Ativa;
                    break;
                case ETipoDividaRecuperacaoCredito.Processo_de_Auto_de_Infração:
                    areaID = EArea.ÁREA_DE_CONTROLE_E_INSTRUÇÃO_DE_PROCESSOS;
                    servicoID = EServico.Recuperação_de_Crédito________Processo_de_Auto_de_Infração;
                    break;
            }

            var interessados = new List<ProcessoAdmInteressado> { new ProcessoAdmInteressado(recuperacaoCredito.Pessoa) };
            return new ProcessoAdministrativo(ENivelAcessoProcessoAdministrativo.Público________Interno,
                $"{servicoID.Descricao()} - Calendário {recuperacaoCredito.Calendario.Exercicio}",
                areaID,
                areaID,
                areaID,
                ENaturezaProcessoAdministrativo.Digital,
                servicoID,
                usuarioLogado.UsuarioID,
                interessados);
        }
    }
}