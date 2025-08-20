namespace Domain.Logic.Entities.Art
{
    using Autenticacao;
    using ConstantTypes;
    using ConstantTypes.Art;
    using System.Collections.Generic;
    using System.Linq;
    public partial class Art
    {
        public void VerificaSePodeSerComplementada(int profissionalID)
        {
            VerificaSeEstaComSituacao(ESituacaoART.ATIVA);
            VerificaSeProfissionalPodeEmitirArt();
            VerificaSePertenceAoProfissional(profissionalID);
            VerificaSeEhDoTipo(ETipoArt.OBRA_SERVIÇO);

            if (BlocosReceitaAgronomica.Any(br => br.SituacaoValorID == ESituacaoBlocoReceitaAgronomica.ATIVO))
                AdicionarQuebraDeRegra("ART não pode ser substituída pois está vinculada a um bloco de receita agronômica!");

            if (ExisteArtSubstitutaValida())
                AdicionarQuebraDeRegra($"A ART N° {NumeroArtFormatado} já foi substituída!");

            if (ArtComplementarID.HasValue)
                AdicionarQuebraDeRegra("Não é permitido emitir ART complementar de uma ART complementar!");
        }
        public void VerificaSeComplementarPodeSerSubstituida(int profissionalID)
        {
            if (!EhComplementar)
            {
                AdicionarQuebraDeRegra($"A ART {NumeroArtFormatado} não é uma complementação!");
                return;
            }

            VerificaSePodeSerSubstituidaOuVerificaSePodeSerSubstituidaNaConclusao(null);
            if (!EhValido) return;

            VerificaSeProfissionalPodeEmitirArt();
            VerificaSePertenceAoProfissional(profissionalID);
        }

        public void AtribuirInformacoesAoComplementarOuSubstituirComplementacao(Art artEdicao, int usuarioID)
        {
            AtividadesTecnicas = new List<AtividadeTecnicaArt>();
            Observacao = artEdicao.Observacao;

            if(!Contratantes.Any() || Contratantes.Any(x => x.ObraServicoArt == null)) return;

            Contratantes.First().ObraServicoArt.InformarDadosDaComplementacao(artEdicao.Contratantes.FirstOrDefault()?.ObraServicoArt);

            if (!artEdicao.AtividadesTecnicas.Any()) return;

            artEdicao.AtividadesTecnicas.ToList().ForEach(atividadeTecnica => AdicionarAtividadeTecnica(atividadeTecnica, usuarioID));

            //Necessário pois no método AdicionarAtividadeTecnica estes campos são preenchidos, e para a funcionalidade de complementação não se faz necessário
            PassoAtual = null;
            MaiorPasso = null;
            DataAtualizacao = null;
            UsuarioAtualizacaoID = null;
        }

        public void SubstituirArtComplementar(Art artComplementar, Art artComplementada, Art artTela, UsuarioLogado usuarioLogado)
        {
            artComplementar.VerificaSeComplementarPodeSerSubstituida(usuarioLogado.PessoaID);
            if (!artComplementar.EhValido)
            {
                AdicionarQuebrasDeRegra(artComplementar.ObterMensagens());
                return;
            }

            ArtComplementar = artComplementada;
            ArtComplementarID = artComplementada?.ArtID;
            ArtSubstituida = artComplementar;
            ArtSubstituidaID = artComplementar.ArtID;

            AtribuirInformacoesAoComplementarOuSubstituirComplementacao(artTela, usuarioLogado.UsuarioID);
            if (!EhValido) return;

            ValidarComplementacao();
        }

        internal void ValidarComplementacao()
        {
            if (!EhComplementar) AdicionarQuebraDeRegra("Art complementada não foi informada!");

            if (!Contratantes.Any() || Contratantes.Any(x => x.ObraServicoArt == null))
            {
                AdicionarQuebraDeRegra("Informe as datas do contrato!");
                return;
            }

            foreach (var contratante in Contratantes)
            {
                contratante.ObraServicoArt.ValidarDatasObraServico();
                if (contratante.ObraServicoArt.EhValido) continue;

                AdicionarQuebrasDeRegra(contratante.ObraServicoArt.ObterMensagens());
            }

            ValidarDatasContrato();
        }

        public Art ClonarParaComplementar()
        {
            var artComplementar = Clone();
            artComplementar.ArtComplementar = this;
            artComplementar.ArtComplementarID = ArtID;
            artComplementar.EmpresaContratada = EmpresaContratada;
            artComplementar.Profissional = Profissional;
            artComplementar.EntidadeClasse = EntidadeClasse;

            return artComplementar;
        }
    }
}