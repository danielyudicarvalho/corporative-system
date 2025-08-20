namespace Domain.Logic.Entities.DividaAtiva.TermoConfissao
{
    using System.Collections.Generic;
    using Commons.Util;
    using Cadastro.PF;
    using Cadastro.PJ;
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using Poco.DividaAtiva.TermoConfissao;
    using System.Linq;
    public partial class DividaAtivaTermoConfissao
    {
        public bool PodeSolicitarAssinatura()
        {
            return new[] { ESituacaoDividaAtivaTermoConfissao.AGUARDANDO_SOLICITAR_ASSINATURA, ESituacaoDividaAtivaTermoConfissao.AGUARDANDO_ASSINATURA }.Contains(SituacaoValorID)
                && PodeCancelarOuSolicitarAssinatura();
        }

        internal void VerificaSePodeSolicitarAssinatura()
        {
            VerificaSeEstaComSituacao(new[] { ESituacaoDividaAtivaTermoConfissao.AGUARDANDO_SOLICITAR_ASSINATURA, ESituacaoDividaAtivaTermoConfissao.AGUARDANDO_ASSINATURA });
            if (!EhValido) return;

            VerificaSeProcessoAdministrativoEstaAtivo();
            VerificaSeInteressadoEhPessoaFisicaSemUsuario();
        }

        internal void VerificaSePodeFinalizarSolicitacaoAssinatura()
        {
            VerificaSePodeSolicitarAssinatura();
            EstadoValidoAssinadores();
        }

        internal void InformarAssinadores(SolicitarAssinaturaDividaAtivaTermoConfissaoPoco solicitarAssinaturaTermoConfissaoPoco, int usuarioID)
        {
            VerificaSePodeSolicitarAssinatura();
            if (!EhValido) return;

            Colaborador = solicitarAssinaturaTermoConfissaoPoco.Colaborador;
            ColaboradorID = solicitarAssinaturaTermoConfissaoPoco.ColaboradorID;
            PrimeiraTestemunha = solicitarAssinaturaTermoConfissaoPoco.PrimeiraTestemunha;
            UsuarioPrimeiraTestemunhaID = solicitarAssinaturaTermoConfissaoPoco.UsuarioPrimeiraTestemunhaID;
            SegundaTestemunha = solicitarAssinaturaTermoConfissaoPoco.SegundaTestemunha;
            UsuarioSegundaTestemunhaID = solicitarAssinaturaTermoConfissaoPoco.UsuarioSegundaTestemunhaID;
            RepresentanteLegal = solicitarAssinaturaTermoConfissaoPoco.RepresentanteLegal;
            UsuarioRepresentanteLegalID = solicitarAssinaturaTermoConfissaoPoco.UsuarioRepresentanteLegalID;
            IdentificacaoRepresentanteLegal = solicitarAssinaturaTermoConfissaoPoco.IdentificacaoRepresentanteLegal;
            if (PessoaInteressado is PessoaFisica fisica && solicitarAssinaturaTermoConfissaoPoco.ProprioDevedorVaiAssinar)
            {
                UsuarioDevedorID = fisica.Usuarios.FirstOrDefault()?.UsuarioID;
                UsuarioDevedor = fisica.Usuarios.FirstOrDefault();
            }
            else
            {
                UsuarioDevedorID = null;
                UsuarioDevedor = null;
            }

            EstadoValidoAssinadores();

            if (!EhValido) return;

            if (SituacaoValorID == ESituacaoDividaAtivaTermoConfissao.AGUARDANDO_ASSINATURA)
                AtribuirSituacaoAdicionandoHistorico(ESituacaoDividaAtivaTermoConfissao.AGUARDANDO_SOLICITAR_ASSINATURA, EAcaoDividaAtivaTermoConfissao.Situação_Atualizada, usuarioID);

            AdicionarHistorico(EAcaoDividaAtivaTermoConfissao.Informar_Assinadores, usuarioID);
            
        }

        internal void FinalizarSolicitacaoAssinatura(int usuarioID)
        {
            VerificaSePodeFinalizarSolicitacaoAssinatura();

            if (!EhValido) return;

            AtribuirSituacaoAdicionandoHistorico(ESituacaoDividaAtivaTermoConfissao.AGUARDANDO_ASSINATURA, EAcaoDividaAtivaTermoConfissao.Situação_Atualizada, usuarioID);
        }
        private bool PodeCancelarOuSolicitarAssinatura()
        {
            return ProcessoAdministrativo?.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO;
        }
        private void VerificaSeInteressadoEhPessoaFisicaSemUsuario()
        {
            var pessoaFisica = PessoaInteressado as PessoaFisica;
            if (pessoaFisica == null || pessoaFisica.PossuiUsuario()) return;

            AdicionarMensagem($"O interessado {NomeInteressado} não possui usuário cadastrado!", ETipoMensagem.INFORMATIVO);
        }

        internal List<int> ObterUsuarioAssinadoresIDs()
        {
            var ids = new List<int>();
            if (ColaboradorID.HasValue)
                ids.Add(Colaborador?.PessoaFisica?.Usuarios?.FirstOrDefault()?.UsuarioID ?? 0);

            if (UsuarioPrimeiraTestemunhaID.HasValue)
                ids.Add(UsuarioPrimeiraTestemunhaID.Value);

            if (UsuarioSegundaTestemunhaID.HasValue)
                ids.Add(UsuarioSegundaTestemunhaID.Value);

            if (UsuarioDevedorID.HasValue)
                ids.Add(UsuarioDevedorID.Value);

            if (UsuarioRepresentanteLegalID.HasValue)
                ids.Add(UsuarioRepresentanteLegalID.Value);

            return ids;
        }

        private void EstadoValidoAssinadores()
        {
            if (ColaboradorID <= 0 || Colaborador == null)
                AdicionarQuebraDeRegra("Obrigatório informar o Colaborador!");
            else if (!Colaborador.PessoaFisica.PossuiUsuario())
                AdicionarQuebraDeRegra("O Colaborador não possui usuário cadastrado!");

            if (UsuarioPrimeiraTestemunhaID <= 0 || PrimeiraTestemunha == null)
                AdicionarQuebraDeRegra("Obrigatório informar a Primeira Testemunha!");

            if (UsuarioSegundaTestemunhaID <= 0 || SegundaTestemunha == null)
                AdicionarQuebraDeRegra("Obrigatório informar a Segunda Testemunha!");

            if (PessoaInteressado is PessoaJuridica pessoaJuridica)
            {
                if (UsuarioRepresentanteLegalID <= 0 || RepresentanteLegal == null)
                    AdicionarQuebraDeRegra("Obrigatório informar o Representante Legal da Empresa!");
                else if (!pessoaJuridica.UsuariosAtivos.Any() || pessoaJuridica.UsuariosAtivos.All(u => u.UsuarioID != UsuarioRepresentanteLegalID))
                    AdicionarQuebraDeRegra($"O Representante legal {RepresentanteLegal.Nome} não faz parte do quadro de usuários da empresa {NomeInteressado}!");
            }
            else
            {
                if ((!UsuarioDevedorID.HasValue || UsuarioDevedorID <= 0) && (!UsuarioRepresentanteLegalID.HasValue || UsuarioRepresentanteLegalID <= 0))
                    AdicionarQuebraDeRegra($"Obrigatório informar o Usuário ou o Representante Legal do {PessoaInteressado?.Nome}!");

                if (UsuarioDevedorID.HasValue && UsuarioRepresentanteLegalID.HasValue)
                    AdicionarQuebraDeRegra($"Somente um Usuário deve assinar. {PessoaInteressado?.Nome} ou o  Representante Legal {RepresentanteLegal?.Nome}!");
            }

            if (ObterUsuarioAssinadoresIDs().Count == 4 && ObterUsuarioAssinadoresIDs().Distinct().Count() < 4)
                AdicionarQuebraDeRegra("Os assinadores devem ser díspares!");
        }


    }
}