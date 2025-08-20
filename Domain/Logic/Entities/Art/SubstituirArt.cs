namespace Domain.Logic.Entities.Art
{
    using ConstantTypes;
    using ConstantTypes.Art;
    using System.Linq;
    public partial class Art
    {
        private Art ObterArtSubstitutaValida()
        {
            return ArtsSubstitutas.LastOrDefault(a => !a.Excluido && a.SituacaoValorID != ESituacaoART.INDEFERIDO);
        }

        internal Art ObterUltimaSubstitutaValida()
        {
            var art = ObterArtSubstitutaValida();

            if (art == null) return this;

            while (art.ArtsSubstitutas.Any())
            {
                var nova = art.ObterArtSubstitutaValida();

                if (nova == null) return art;

                art = nova;
            }

            return art;
        }
        public bool ExisteArtSubstitutaValida()
        {
            return ArtsSubstitutas.Any(a => !a.Excluido && a.SituacaoValorID != ESituacaoART.INDEFERIDO);
        }

        public bool ExisteArtSubstitutaValidaAoConcluir(int artID)
        {
            return ArtsSubstitutas.Any(a => !a.Excluido && a.SituacaoValorID != ESituacaoART.INDEFERIDO && a.ArtID != artID);
        }

        public void VerificaSePodeSerSubstituida(int profissionalID)
        {
            VerificaSeProfissionalPodeEmitirArt();
            VerificaSePertenceAoProfissional(profissionalID);
            VerificaSePodeSerSubstituidaOuVerificaSePodeSerSubstituidaNaConclusao(null);
        }

        public void VerificaSePodeSerSubstituidaNaConclusao(int artID)
        {
            VerificaSePodeSerSubstituidaOuVerificaSePodeSerSubstituidaNaConclusao(artID);
        }

        internal void VerificaSePodeDeferirOuIndeferirSubstituicaoLegado()
        {
            VerificaSeEstaComSituacao(ESituacaoART.AGUARDANDO_APROVAÇÃO);

            if (string.IsNullOrEmpty(NumeroArtSubstituida) || ArtSubstituidaID.HasValue) AdicionarQuebraDeRegra($"A art {NumeroArtFormatado} não é de substituição do sistema legado!");
        }

        internal void DeferirSubstituicaoLegado(int usuarioID)
        {
            VerificaSePodeDeferirOuIndeferirSubstituicaoLegado();
            if (!EhValido) return;

            AtualizarSituacao(ESituacaoART.ATIVA, usuarioID);
            NumeroSubstituicoes = 1;
            UsuarioAprovouDeferiuSubID = usuarioID;

            ValidarDeferimentoSubstituicaoLegado();
        }

        internal void IndeferirSubstituicaoLegado(string motivo, int usuarioID)
        {
            VerificaSePodeDeferirOuIndeferirSubstituicaoLegado();
            if (!EhValido) return;

            AtualizarSituacao(ESituacaoART.INDEFERIDO, usuarioID);
            MotivoIndeferimentoSubstituicao = motivo;
            UsuarioAprovouDeferiuSubID = usuarioID;

            ValidarIndeferirSubstituicaoLegado();
        }

        internal Art Substituir()
        {
            var art = Clone();
            art.ArtSubstituidaID = ArtID;
            art.Profissional = Profissional;
            art.ConfigurarCamposProfissional();

            return art;
        }

        internal void ClonarQuantidadeArtMultiplaMensal(Art artOriginal)
        {
            if (TipoArtValorID != ETipoArt.MULTIPLA_MENSAL) return;

            foreach (var contratante in Contratantes)
            {
                var contratanteAnterior = artOriginal.Contratantes.First(x => x.CpfCnpjContratante == contratante.CpfCnpjContratante && x.NomeContratante == contratante.NomeContratante);
                var quantidade = contratanteAnterior.QuantidadeAtividades.First();
                var atividadeTecnica = quantidade.AtividadeTecnicaArt;
                var atividade = AtividadesTecnicas.FirstOrDefault(x => x.AtividadeArtID == atividadeTecnica.AtividadeArtID && x.TipoObraServicoArtID == atividadeTecnica.TipoObraServicoArtID && x.TipoObraServicoComplementoArtID == atividadeTecnica.TipoObraServicoComplementoArtID);

                if (atividade == null) continue;

                contratante.QuantidadeAtividades.Add(new ArtQuantidadeAtividadeContratante(atividade.AtividadeTecnicaArtID, quantidade.Quantidade));
            }
        }

        internal void ConfigurarValorPrimeiraSubstituicaoLegado(decimal valor)
        {
            ValidarDeferimentoSubstituicaoLegado();
            if (!EhValido || valor <= 0) return;

            ValorPrimeiraSubstituicaoLegado = valor;
        }

        private void ValidarDeferimentoSubstituicaoLegado()
        {
            VerificaSeEstaComSituacao(ESituacaoART.ATIVA);
            VerificaSeUsuarioDeferimentoIndeferimentoSubstituicaoFoiInformado();

            if (NumeroSubstituicoes != 1) AdicionarQuebraDeRegra("O número de substituições não foi informado!");
        }
        private void ValidarIndeferirSubstituicaoLegado()
        {
            VerificaSeEstaComSituacao(ESituacaoART.INDEFERIDO);
            if (string.IsNullOrEmpty(MotivoIndeferimentoSubstituicao)) AdicionarQuebraDeRegra("Informe o motivo do indeferimento!");

            VerificaSeUsuarioDeferimentoIndeferimentoSubstituicaoFoiInformado();
        }
        private void VerificaSeUsuarioDeferimentoIndeferimentoSubstituicaoFoiInformado()
        {
            if (UsuarioAprovouDeferiuSubID == null || UsuarioAprovouDeferiuSubID <= 0)
                AdicionarQuebraDeRegra("Usuário de indeferimento não foi informado!");
        }
        private void VerificaSePodeSerSubstituidaOuVerificaSePodeSerSubstituidaNaConclusao(int? artID)
        {
            VerificaSeEstaComSituacao(ESituacaoART.ATIVA);
            if (!EhValido) return;

            if (BlocosReceitaAgronomica.Any(br => br.SituacaoValorID == ESituacaoBlocoReceitaAgronomica.ATIVO))
                AdicionarQuebraDeRegra($"ART N° {NumeroArtFormatado} não pode ser substituída pois está vinculada a um bloco de receita agronômica!");

            if (!artID.HasValue && ExisteArtSubstitutaValida() || artID.HasValue && ExisteArtSubstitutaValidaAoConcluir(artID.Value))
                AdicionarQuebraDeRegra($"A ART N° {NumeroArtFormatado} já foi substituída!");

            if (SaldoRA == QtdMaximaRA) return;

            AdicionarQuebraDeRegra("A ART somente poderá ser substituída caso as receitas agronômicas vinculadas a ela sejam canceladas!");
        }
    }
}