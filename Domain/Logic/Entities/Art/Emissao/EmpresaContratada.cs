namespace Domain.Logic.Entities.Art
{
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes.Art;
    using ConstantTypes.Cadastro;
    using System.Linq;

    public partial class Art
    {
        public void VerificaSeProfissionalOuEmpresaContratadaPossuiEnderecoComercial()
        {
            if (EmpresaContratadaID.HasValue)
            {
                EmpresaContratada.VerificaSePossuiEnderecoDoTipo(ETipoEndereco.COMERCIAL);
                if (EmpresaContratada.EhValido) return;

                AdicionarQuebrasDeRegra(EmpresaContratada.ObterMensagens());
            }
            else
            {
                Profissional.VerificaSePossuiEnderecoDoTipo(ETipoEndereco.COMERCIAL);
                if (Profissional.EhValido) return;

                AdicionarQuebrasDeRegra(Profissional.ObterMensagens());
            }
        }

        public void VerificaSePodeInformarEmpresaContratada(int profissionalID)
        {
            VerificaSePodeContinuarEmissao(profissionalID);
            if (!EhValido) return;

            if (TipoArtValorID == ETipoArt.CARGO__FUNÇÃO)
                AdicionarQuebraDeRegra($"Não é permitido informar empresa contratada para art de {TipoArtValorID.Descricao()}!");
        }

        public void InformarEmpresaContratada(Art artEdicao, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeInformarEmpresaContratada(usuarioLogado.PessoaID);
            if (!EhValido) return;

            InformarEmpresaContratada(artEdicao);
            if (!EhValido) return;

            if (TipoArtValorID == ETipoArt.OBRA_SERVIÇO)
                ConfigurarPassoObraServico(EPassoArtObraServico.Passo_2________Empresa_Contratada);
            else
                ConfigurarPassoMultiplaMensal(EPassoArtMultiplaMensal.Passo_1________Vínculo_Contratual);

            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioLogado.UsuarioID);
        }

        internal void ValidarEmpresaContratada()
        {
            if (TipoArtValorID == ETipoArt.MULTIPLA_MENSAL && EmpresaContratadaID == null && string.IsNullOrEmpty(RazaoSocialEmpresaContratada))
                AdicionarQuebraDeRegra($"Para ART {TipoArtValorID.Descricao()} é obrigatório informar a empresa contratada!");

            if (!string.IsNullOrEmpty(CnpjEmpresaContratada) && !CnpjEmpresaContratada.ValidarCnpj())
                AdicionarQuebraDeRegra($"O CNPJ {CnpjEmpresaContratada} informado da empresa contratada não é válido!");
        }

        private void InformarEmpresaContratada(Art artEdicao)
        {
            if (artEdicao.EmpresaContratadaID.HasValue)
            {
                EmpresaContratadaID = artEdicao.EmpresaContratadaID;
                EmpresaContratada = Profissional.Empresas.LastOrDefault(x => x.EmpresaPessoaID == artEdicao.EmpresaContratadaID)?.EmpresaSistema;
                ConfigurarCamposEmpresaContratada();
            }
            else
            {
                EmpresaContratadaID = null;
                CnpjEmpresaContratada = artEdicao.CnpjEmpresaContratada.RemoveMascara();
                NomeEmpresaContratada = artEdicao.NomeEmpresaContratada;
                RazaoSocialEmpresaContratada = artEdicao.RazaoSocialEmpresaContratada;
                NumeroRegistroEmpresaContratada = artEdicao.NumeroRegistroEmpresaContratada;
                NumeroVistoEmpresaContratada = artEdicao.NumeroVistoEmpresaContratada;
            }

            EstadoValidoInformarEmpresaContratada();
        }
        private void EstadoValidoInformarEmpresaContratada()
        {
            ValidarEmpresaContratadaSubstituicaoLegado();
            ValidarSeEmpresaContratadaPertenceAoQuadroTecnico();
            ValidarEmpresaContratada();
        }
        private void ValidarSeEmpresaContratadaPertenceAoQuadroTecnico()
        {
            if (!EmpresaContratadaID.HasValue) return;

            Profissional.ProfissionalPertenceOuJaPertenceuAoQuadroTecnicoDaEmpresa(EmpresaContratadaID.Value);
            if (Profissional.EhValido) return;

            AdicionarQuebrasDeRegra(Profissional.ObterMensagens());
        }
        private void ValidarEmpresaContratadaSubstituicaoLegado()
        {
            if (!SubstituicaoDoSistemaLegado) return;

            if ((!string.IsNullOrEmpty(NumeroVistoEmpresaContratada) || !string.IsNullOrEmpty(NumeroRegistroEmpresaContratada) || !string.IsNullOrWhiteSpace(NomeEmpresaContratada) || !string.IsNullOrEmpty(CnpjEmpresaContratada))
                && string.IsNullOrEmpty(RazaoSocialEmpresaContratada))
                AdicionarQuebraDeRegra("Obrigatório informar  a razão social!");

            if (!string.IsNullOrEmpty(RazaoSocialEmpresaContratada) && string.IsNullOrEmpty(NumeroRegistroEmpresaContratada) && string.IsNullOrEmpty(NumeroVistoEmpresaContratada))
                AdicionarQuebraDeRegra("Obrigatório informar o número do registro ou visto!");
        }
    }
}