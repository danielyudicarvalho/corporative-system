using Commons.Util;
using Domain.Logic.ConstantTypes.Atendimento;
using System.Linq;
using System.Transactions;

namespace Business.Logic.Atendimento.PessoaJuridica
{
    public partial class SolicitacaoServicoPessoaJuridicaBusiness
    {
        public void AdicionarART(string solicitacaoIDStr, string numeroArts, EServicoPessoaJuridica servico)
        {
            if (string.IsNullOrWhiteSpace(solicitacaoIDStr) || !int.TryParse(solicitacaoIDStr, out var solicitacaoID) || solicitacaoID == 0)
            {
                AdicionarQuebraDeRegra("Informe a Solicitação!");
                return;
            }

            PermiteAlteracaoSolicitacao(solicitacaoID);

            if (!EhValido) return;

            if (string.IsNullOrWhiteSpace(numeroArts))
            {
                AdicionarQuebraDeRegra("Informe ao menos uma ART!");
                return;
            }

            foreach (var numero in numeroArts.Split(',').ToList())
            {
                var art = artBusiness.ObterArtBaixadaParaSolicitacao(numero, Entidade.Pessoa);

                if (art != null)
                    Entidade.AdicionarArt(art);
                else
                    AdicionarQuebrasDeRegra(artBusiness.ObterMensagens());
            }

            if (!Entidade.EhValido)
            {
                AdicionarQuebrasDeRegra(Entidade.ObterMensagens());
                return;
            }

            if (_repository.Atualizar(Entidade))
                AdicionarMensagem("Art(s) adicionada(s) com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarQuebraDeRegra("Não foi possível adicionar a(s) Art(s)");

        }

        public void ExcluirART(int id, string numero)
        {

            PermiteAlteracaoSolicitacao(id);

            if (!EhValido) return;

            if (string.IsNullOrWhiteSpace(numero) || !Entidade.Arts.Any(x => x.NumeroArt == numero))
            {
                AdicionarQuebraDeRegra("Informe a ART!");
                return;
            }

            using (var transacao = new TransactionScope())
            {
                var art = Entidade.Arts.First(x => x.NumeroArt == numero);
                Entidade.Arts.Remove(art);
                EhValido = _solicitacaoItemArtRepository.Remover(art);
                if (EhValido)
                    EhValido = _repository.Atualizar(Entidade);

                if (EhValido)
                {
                    AdicionarMensagem($"Art {numero} removida com sucesso!", ETipoMensagem.SUCESSO);
                    transacao.Complete();
                }
                else
                {
                    AdicionarQuebraDeRegra($"Não foi possível remover a Art {numero}");
                    transacao.Dispose();
                }
            }

        }

        public void AcervoOperacional(int id)
        {
            PermiteAlteracaoSolicitacao(id);

            if (!EhValido) return;

            Entidade.EmissaoCAO();

            if (!Entidade.EhValido) 
            {
                AdicionarQuebrasDeRegra(Entidade.ObterMensagens());
                return; 
            }


            if (_repository.Atualizar(Entidade))
                AdicionarMensagem("Art(s) informadas com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarQuebraDeRegra("Não foi possível informar a(s) Art(s)");


        }

    }
}
