namespace Application.ViewModel.GestaoPessoal.Colaborador
{
    using Base;
    using Commons.Util;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using static System.Guid;
    public class InserirColaboradorAreaLotacaoViewModel : BaseViewModel
    {
        public InserirColaboradorAreaLotacaoViewModel()
        {
            ID = NewGuid();
        }

        public Guid ID { get; set; }
        public int ColaboradorAreaLotacaoID { get; set; }
        public int PessoaAreaID { get; set; }
        public bool EhEdicao { get; set; }

        [Display(Name = "Lotação:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? AreaID { get; set; }
        public string DescricaoArea { get; set; }

        [Display(Name = "Cargo:"), Required(ErrorMessage = "Informe o cargo.")]
        public int? CargoLotacaoID { get; set; }
        public string CargoLotacao { get; set; }

        [Display(Name = "Data de Início:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataInicioLotacao { get; set; }

        [Display(Name = "Data de final:")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "Data de Previsão de Término:")]
        public DateTime? DataPrevisaoTermino { get; set; }

        [Display(Name = "Ramal:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? Ramal { get; set; }

        public List<int> Ramais { get; set; } = new List<int>();

        public List<InserirColaboradorAreaLotacaoViewModel> AdicionarRamal(List<InserirColaboradorAreaLotacaoViewModel> lotacoes)
        {
            if (ID == Empty)
            {
                AdicionarQuebraDeRegra("Não foi possível adicionar o ramal!");
                return lotacoes;
            }

            lotacoes.First(l => l.ID == ID).Ramais.Add(Ramal ?? 0);
            AdicionarMensagem($"Ramal <strong>{Ramal}</strong> da lotação <strong>{lotacoes.First(l => l.ID == ID).DescricaoArea}</strong> adicionado com sucesso!", ETipoMensagem.SUCESSO);
            return lotacoes;
        }

        public List<InserirColaboradorAreaLotacaoViewModel> RemoverRamal(List<InserirColaboradorAreaLotacaoViewModel> lotacoes)
        {
            if (!Ramal.HasValue || Ramal <= 0 || ID == Empty)
            {
                AdicionarQuebraDeRegra("Não foi possível remover o ramal!");
                return lotacoes;
            }

            if (lotacoes.First(l => l.ID == ID).Ramais.All(r => r != Ramal.Value))
            {
                AdicionarQuebraDeRegra($"Não foi possível encontrar o ramal <strong>{Ramal.Value}</strong> da lotação <strong>{lotacoes.First(l => l.ID == ID).DescricaoArea}</strong>!");
                return lotacoes;
            }

            lotacoes.First(l => l.ID == ID).Ramais.Remove(Ramal.Value);
            AdicionarMensagem($"Ramal <strong>{Ramal.Value}</strong> da lotação <strong>{lotacoes.First(l => l.ID == ID).DescricaoArea}</strong> removido com sucesso!", ETipoMensagem.SUCESSO);
            return lotacoes;
        }

        public List<InserirColaboradorAreaLotacaoViewModel> AdicionarLotacao(List<InserirColaboradorAreaLotacaoViewModel> lotacoes, string descricaoLotacao, string descricaoCargo)
        {
            if (string.IsNullOrWhiteSpace(descricaoLotacao) || string.IsNullOrEmpty(descricaoCargo))
            {
                AdicionarQuebraDeRegra("Não foi possível adicionar a lotação!");
                return lotacoes;
            }

            if (lotacoes.Any(x => x.AreaID == AreaID && !x.DataFinal.HasValue))
            {
                AdicionarQuebraDeRegra($"Lotação {descricaoLotacao} já foi adicionda!");
                return lotacoes;
            }

            DescricaoArea = descricaoLotacao;
            CargoLotacao = descricaoCargo;
            lotacoes.Add(this);
            AdicionarMensagem($"Lotação <strong>{DescricaoArea}</strong> adicionada com sucesso!", ETipoMensagem.SUCESSO);
            return lotacoes;
        }

        public List<InserirColaboradorAreaLotacaoViewModel> RemoverLotacao(List<InserirColaboradorAreaLotacaoViewModel> lotacoes)
        {
            if (lotacoes.All(l => l.ID != ID))
            {
                AdicionarQuebraDeRegra("Não foi possível remover a lotação!");
                return lotacoes;
            }

            var lotacao = lotacoes.First(l => l.ID == ID);
            lotacoes.Remove(lotacao);
            AdicionarMensagem($"Lotação <strong>{lotacao.DescricaoArea}</strong> removida com sucesso!", ETipoMensagem.SUCESSO);
            return lotacoes;
        }
    }
}