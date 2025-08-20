namespace Domain.Logic.Entities.Cadastro
{
    using Financeiro;
    using System.Linq;

    public partial class Pessoa
    {
        internal void AdicionarChavePix(ChavePix chavePixTela, int usuarioID)
        {
            if (ObterTipoPessoa() != 0)
                chavePixTela.Chave = CpfCnpj;

            var chavePix = new ChavePix(chavePixTela.Chave, chavePixTela.TipoValorID, usuarioID);
            if (chavePix.EstadoValido(ObterTipoPessoa()))
            {
                VerificaSePossuiChaveAtivaJaInformada(chavePixTela.Chave);
                if (!EhValido) return;

                ChavesPix.Add(chavePix);
                return;
            }

            AdicionarQuebrasDeRegra(chavePix.ObterMensagens());
        }

        internal void CancelarChavePix(string chave, int usuarioID)
        {
            var chavePix = ChavesPixAtivas.FirstOrDefault(c => c.Chave == chave);
            if (chavePix == null)
            {
                AdicionarQuebraDeRegra($"Não existe chave pix ativa com a chave {chave}!");
                return;
            }

            chavePix.Cancelar(usuarioID);
            if (chavePix.EhValido) return;

            AdicionarQuebrasDeRegra(chavePix.ObterMensagens());
        }

        private void VerificaSePossuiChaveAtivaJaInformada(string chave)
        {
            if (ChavesPixAtivas.All(c => c.Chave != chave)) return;

            AdicionarQuebraDeRegra($"A chave {chave} já foi informada!");
        }
    }
}