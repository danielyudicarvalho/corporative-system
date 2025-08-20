namespace Domain.Logic.Services.Receiturario
{
    using Domain.Logic.Entities.Autenticacao;
    using Entities.Receituario;
    public partial class ReceitaAgronomicaService 
    {
        public ReceitaAgronomica Passo1Produtor(int receitaAgronomicaID, ReceitaAgronomicaProdutor produtor, int culturaIDIAGRO, string culturaDescricao, UsuarioLogado usuarioLogado)
        {
            if (receitaAgronomicaID > 0)
                return EditarPasso1(receitaAgronomicaID, produtor, culturaIDIAGRO, culturaDescricao, usuarioLogado);

            var receita = new ReceitaAgronomica(produtor, culturaIDIAGRO, culturaDescricao, profissionalSistemaRepository.ObterPorID(usuarioLogado.PessoaID));
            
            receita.ValidarPasso1();

            if (!receita.EhValido) return receita;

            if (repository.Inserir(receita))
                receita.AdicionarMensagemDeSucesso("Produtor cadastrado com sucesso!");
            else
                receita.AdicionarQuebraDeRegra("Não foi possível cadastrar o produtor!");

            return receita;
        }

        private ReceitaAgronomica EditarPasso1(int receitaAgronomicaID, ReceitaAgronomicaProdutor produtor, int culturaIDIAGRO, string culturaDescricao, UsuarioLogado usuarioLogado)
        {
            var receita =  ObterParaEmissao(receitaAgronomicaID, usuarioLogado);

           if (!receita.EhValido) return receita;

           receita.EditarPasso1(produtor,culturaIDIAGRO,culturaDescricao,usuarioLogado.PessoaID);

           if (!receita.EhValido) return receita;

            if (repository.Atualizar(receita))
                receita.AdicionarMensagemDeSucesso("Receita Atualizada com sucesso!");
            else
                receita.AdicionarQuebraDeRegra("Não foi possível atualizar a receita!");

            return receita;
        }
    }
}