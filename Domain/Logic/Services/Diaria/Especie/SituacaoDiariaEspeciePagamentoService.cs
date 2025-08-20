namespace Domain.Logic.Services.Diaria.Especie
{
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.Diaria.EspeciePagamento;
    using System.Linq;

    public partial class DiariaEspeciePagamentoService
    {
        public DiariaEspeciePagamento Ativar(int id, UsuarioLogado usuarioLogado)
        {
            var especie = ObterPorID(id);
            if (!especie.EhValido) return especie;

            VerificaSeJaExisteEspecieAtiva(especie);
            if (!especie.EhValido) return especie;

            especie.UsuarioLogado = usuarioLogado;
            especie.Ativar(usuarioLogado.UsuarioID);
            if (!especie.EhValido) return especie;

            if (_repository.Atualizar(especie))
                especie.AdicionarMensagemDeSucesso($"Espécie {especie.EspecieValorID.Descricao()} Ativada com sucesso!");
            else
                especie.AdicionarQuebraDeRegra($"Não foi possível ativar a Espécie {especie.EspecieValorID.Descricao()}!");

            return especie;
        }

        public DiariaEspeciePagamento Cancelar(int id, UsuarioLogado usuarioLogado)
        {
            var especie = ObterPorID(id);
            if (!especie.EhValido) return especie;

            especie.UsuarioLogado = usuarioLogado;
            especie.Cancelar(usuarioLogado.UsuarioID);
            if (!especie.EhValido) return especie;

            if (_repository.Atualizar(especie))
                especie.AdicionarMensagemDeSucesso($"Espécie {especie.EspecieValorID.Descricao()} Cancelada com sucesso!");
            else
                especie.AdicionarQuebraDeRegra($"Não foi possível cancelar a Espécie {especie.EspecieValorID.Descricao()}!");

            return especie;
        }

        private DiariaEspeciePagamento ObterPorID(int id)
        {
            var especie = _repository.ObterPorID(id);
            if (especie != null) return especie;

            especie = new DiariaEspeciePagamento();
            especie.AdicionarQuebraDeRegra("Espécie não encontrada!");

            return especie;
        }

        private void VerificaSeJaExisteEspecieAtiva(DiariaEspeciePagamento especiePagamento)
        {
            if (!_repository.ExisteAtiva(especiePagamento, especiePagamento.UFs.Select(x => x.UnidadeFederativaID).ToList())) return;

            especiePagamento.AdicionarQuebraDeRegra($"Já existe uma espécie {especiePagamento.EspecieValorID.Descricao()} cadastrada para o exercício {especiePagamento.Exercicio}!");
        }
    }
}