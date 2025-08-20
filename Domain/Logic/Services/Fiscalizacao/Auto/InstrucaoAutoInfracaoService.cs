namespace Domain.Logic.Services.Fiscalizacao.Auto
{
    using System.Linq;
    using System.Transactions;
    using System.Collections.Generic;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    public partial class AutoInfracaoService
    {
        public AutoInfracao Instruir(int autoInfracaoID, string descricao, List<Anexo> anexos, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            var auto = ObterPorID(autoInfracaoID);

            if (!auto.EhValido) return auto;

            auto.Instruir(descricao,usuarioLogado.UsuarioID);

            if (!auto.EhValido) return auto;

            using (var transacao = new TransactionScope())
            {
                if (!_repository.Atualizar(auto))
                {
                    auto.AdicionarQuebraDeRegra("Não foi possível instruir o Auto de Infração!");
                    return auto;
                }

                SalvarAnexosInstrucao(auto,anexos,nomeBanco,usuarioLogado);

                if (!auto.EhValido) return auto;

                auto.AdicionarMensagemDeSucesso("Instrução informada com sucesso!");
                transacao.Complete();
            }

            return auto;

        }

        public AutoInfracao CancelarInstrucao(int autoInfracaoID, int autoInfracaoInstrucaoID, UsuarioLogado usuarioLogado)
        {
            var auto = ObterPorID(autoInfracaoID);

            if (!auto.EhValido) return auto;

            auto.CancelarInstrucao(autoInfracaoInstrucaoID,usuarioLogado.UsuarioID);

            if(_repository.Atualizar(auto))
                auto.AdicionarMensagemDeSucesso("Instrução cancelada com sucesso!");
            else
                auto.AdicionarQuebraDeRegra("Não foi possível cancelar a instrução!");

            return auto;
        }

        public AutoInfracao ComplementarInstrucao(AutoInfracaoComplementacao complementacao, UsuarioLogado usuarioLogado)
        {
            var auto = ObterPorID(complementacao.AutoInfracaoID);

            if (!auto.EhValido) return auto;

            auto.ComplementarInstrucao(complementacao, usuarioLogado.UsuarioID);

            if (!auto.EhValido) return auto;

            if (_repository.Atualizar(auto))
                auto.AdicionarMensagemDeSucesso("Complementação informada com sucesso!");
            else
                auto.AdicionarQuebraDeRegra("Não foi possível informar a complementação!");

            return auto;
        }

        private void SalvarAnexosInstrucao(AutoInfracao auto, List<Anexo> anexos, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            if (anexos == null || !anexos.Any()) return;

            var anexo = _anexoService.Inserir(anexos, nomeBanco, typeof(AutoInfracaoInstrucao).Name, auto.Instrucoes.Last().AutoInfracaoInstrucaoID, usuarioLogado);
            if (!anexo.EhValido)
            {
                auto.AdicionarQuebrasDeRegra(anexo.ObterMensagens());
                return;
            }

            auto.InformarAnexoInstrucao(anexos.Select(x=>x.SumarioAnexo).ToList());
            if (_repository.Atualizar(auto)) return;

            auto.AdicionarQuebraDeRegra("Não foi possível instruir o Auto de Infração!");
        }
    }
}
