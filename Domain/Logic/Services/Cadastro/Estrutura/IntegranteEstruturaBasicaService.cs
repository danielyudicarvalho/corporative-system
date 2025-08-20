namespace Domain.Logic.Services.Cadastro.Estrutura
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Estrutura;
    public partial class EstruturaBasicaService 
    {
        public EstruturaBasica InserirIntegrante(int estruturaBasicaID, int pessoaFisicaID, int cargoID, string numeroDecisao, UsuarioLogado usuarioLogado)
        {
            var estrutura = ObterValidandoPorID(estruturaBasicaID);

            if (!estrutura.EhValido) return estrutura;

            estrutura.AdicionarIntegrante(pessoaFisicaRepository.ObterPorID(pessoaFisicaID),cargoID,numeroDecisao, usuarioLogado.UsuarioID);

            if (!estrutura.EhValido) return estrutura;

            if(repository.Atualizar(estrutura))
                estrutura.AdicionarMensagemDeSucesso("Integrante adicionado com sucesso!");
            else
                estrutura.AdicionarQuebraDeRegra("Não foi possível adicionar o integrante!");

            return estrutura;
        }

        public EstruturaBasica InserirIntegranteSuplente(int estruturaBasicaID, int pessoaFisicaID, int estruturaBasicaPessoaID, string numeroDecisao, UsuarioLogado usuarioLogado)
        {
            var estrutura = ObterValidandoPorID(estruturaBasicaID);

            if (!estrutura.EhValido) return estrutura;

            estrutura.AdicionarIntegranteSuplente(pessoaFisicaRepository.ObterPorID(pessoaFisicaID), estruturaBasicaPessoaID, numeroDecisao, usuarioLogado.UsuarioID);

            if (!estrutura.EhValido) return estrutura;

            if (repository.Atualizar(estrutura))
                estrutura.AdicionarMensagemDeSucesso("Suplente adicionado com sucesso!");
            else
                estrutura.AdicionarQuebraDeRegra("Não foi possível adicionar o suplente!");

            return estrutura;
        }

        public EstruturaBasica FinalizarIntegrante(int estruturaBasicaID, int pessoaAreaID, UsuarioLogado usuarioLogado)
        {
            var estrutura = ObterValidandoPorID(estruturaBasicaID);

            if (!estrutura.EhValido) return estrutura;

            estrutura.FinalizarIntegrante(pessoaAreaID,usuarioLogado.UsuarioID);

            if (!estrutura.EhValido) return estrutura;

            if (repository.Atualizar(estrutura))
                estrutura.AdicionarMensagemDeSucesso("Integrante finalizado com sucesso!");
            else
                estrutura.AdicionarQuebraDeRegra("Não foi possível finalizar o integrante!");

            return estrutura;
        }

        private EstruturaBasica ObterValidandoPorID(int estruturaBasicaID)
        {
            var estrutura = repository.ObterPorID(estruturaBasicaID);

            if (estrutura != null) return estrutura;

            estrutura = new EstruturaBasica();
            estrutura.AdicionarQuebraDeRegra("Não foi possível obter a estrutura básica!");

            return estrutura;
        }
    }
}
