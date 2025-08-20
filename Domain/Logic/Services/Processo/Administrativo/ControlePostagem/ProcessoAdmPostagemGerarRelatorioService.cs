namespace Domain.Logic.Services.Processo.Administrativo.ControlePostagem
{
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.Cadastro.Postagem;
    using Entities.Processo.Administrativo.Postagem;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public partial class ProcessoAdmPostagemService
    {
        public ProcessoAdmPostagem GerarRelatorioPostagem(List<int> vinculosIds, int areaID, DateTime dataPostagem, UsuarioLogado usuarioLogado)
        {
            var postagem = new ProcessoAdmPostagem();
            if (!usuarioLogado.PessoaAreas.Any(x => x.AreaID == areaID))
            {
                postagem.AdicionarQuebraDeRegra($"Usuário {usuarioLogado.Nome} não pertence a área informada!");
                return postagem;
            }

            if (vinculosIds == null || !vinculosIds.Any())
            {
                postagem.AdicionarQuebraDeRegra("Controle de postagem não informado!");
                return postagem;
            }

            var controles = _repository.ObterParaGerarRelatorioPostagemPorAreaEUsuarioCadastroDocumentoADM(areaID).Where(t => vinculosIds.Contains(t.ProcessoAdmPostagemID)).ToList();
            if (!controles.Any())
            {
                postagem.AdicionarQuebraDeRegra("Não foi encontrado nenhum controle de postagem para área informada!");
                return postagem;
            }

            var relatorioPostagem = CriarRelatorioDePostagem(dataPostagem, usuarioLogado);
            relatorioPostagem.EstadoValido(controles.Max(c => c.DataLimite));
            if (!relatorioPostagem.EhValido)
            {
                postagem.AdicionarMensagens(relatorioPostagem.ObterMensagens());
                postagem.EhValido = false;
                return postagem;
            }

            foreach (var controle in controles)
            {
                controle.InformarPostagem(relatorioPostagem, dataPostagem, usuarioLogado.UsuarioID);
                if (controle.EhValido) continue;

                postagem.AdicionarMensagens(controle.ObterMensagens());
                postagem.EhValido = false;
            }

            if (!postagem.EhValido) return postagem;

            postagem.EhValido = _repository.AtualizarTodos(controles);
            postagem.AdicionarMensagem(postagem.EhValido ? "Relatório de Postagem gerado com sucesso!" : "Não foi possível gerar o relatório de postagem!", postagem.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return postagem;
        }

        public ProcessoAdmPostagem InformarPostagemSemRelatorio(int processoAdmPostagemID, DateTime dataPostagem, UsuarioLogado usuarioLogado)
        {
            var postagem = ObterPostagem(processoAdmPostagemID);
            if (!postagem.EhValido) return postagem;

            postagem.InformarPostagem(dataPostagem, usuarioLogado.UsuarioID);
            if (!postagem.EhValido) return postagem;

            postagem.EhValido = _repository.Atualizar(postagem);
            postagem.AdicionarMensagem(postagem.EhValido ? "Data da postagem informada com sucesso!" : "Não foi possível informar a data da postagem!", postagem.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return postagem;
        }

        private RelatorioPostagem CriarRelatorioDePostagem(DateTime dataPostagem, UsuarioLogado usuarioLogado)
        {
            var convenioCorreios = _convenioCorreiosRepository.ObterConvenioAtivo();

            var relatorioPostagem = new RelatorioPostagem(dataPostagem, convenioCorreios?.ConvenioCorreiosID ?? 0,usuarioLogado.UsuarioID);

            return relatorioPostagem;
        }
    }
}