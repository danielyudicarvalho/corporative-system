namespace Domain.Logic.Services.RecuperacaoCredito
{
    using Commons.Util;
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.RecuperacaoCredito;

    public partial class RecuperacaoCreditoService 
    {
        public RecuperacaoCredito ObterEValidarDevedor(int pessoaID)
        {
            var recuperacaoCredito = new RecuperacaoCredito();
            var pessoa = _pessoaRepository.ObterPorID(pessoaID);

            if (pessoa == null)
            {
                recuperacaoCredito.AdicionarQuebraDeRegra("Não foi possível obter o Devedor!");
                return recuperacaoCredito;
            }

            recuperacaoCredito.InformarDevedor(pessoa);
            recuperacaoCredito.VerificaSeDevedorPossuiEnderecoDeCorrespondenciaEUsuarioAtivo();

            return recuperacaoCredito;
        }

        public RecuperacaoCredito SalvarPasso1(int pessoaID, ETipoDividaRecuperacaoCredito tipoRecuperacaoCredito, int? anuidadeID, UsuarioLogado usuarioLogado)
        {
            var novaRecuperacaoCredito = ObterEValidarDevedor(pessoaID);
            if (!novaRecuperacaoCredito.EhValido) return novaRecuperacaoCredito;

            novaRecuperacaoCredito.InformarPasso1(tipoRecuperacaoCredito, anuidadeID, _calendarioRepository.ObterCalendarioVigente(), usuarioLogado.UsuarioID);
            if (!novaRecuperacaoCredito.EhValido) return novaRecuperacaoCredito;

            if (!novaRecuperacaoCredito.ValidarPasso1()) return novaRecuperacaoCredito;

            if (_repository.Inserir(novaRecuperacaoCredito))
                novaRecuperacaoCredito.AdicionarMensagem("Passo 1 salvo com sucesso!", ETipoMensagem.SUCESSO);
            else
                novaRecuperacaoCredito.AdicionarQuebraDeRegra("Não foi possível salvar o Passo1!");

            return novaRecuperacaoCredito;
        }
    }
}