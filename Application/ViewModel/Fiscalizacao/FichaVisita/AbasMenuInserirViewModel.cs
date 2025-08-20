using System;

namespace Application.ViewModel.Fiscalizacao.FichaVisita
{
    public enum EAbasFichaVisita
    {
        DadosProprietario = 1,
        DadosContratante = 2,
        DadosObraServico = 3,
        Anexos = 4,
        Responsavel = 5,
        Fiscal = 6
    }

    // utilizado nas abas que tem o botao salvar. o botao concluir irá utilizar o mesmo metodo salvar. 
    // a diferença é que redireciona para o concluir
    public enum ESalvarConcluir
    {
        Salvar = 1,
        Concluir_FV = 2
    }

    [Serializable]
    public class AbasMenuInserirViewModel
    {
        public EAbasFichaVisita EAbasFichaVisitaAtual { get; set; }
        public EAbasFichaVisita? EAbasFichaVisitaDestino { get; set; }        
        public int FichaVisitaID { get; set; }
    }
}