namespace Domain.Logic.Services.Cadastro
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.Cadastro;
    using Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Service.Modules.Cadastro;
    using System;
    using System.Linq;

    public class FeriadoService : BaseService<Feriado>, IFeriadoService
    {
        private new readonly IFeriadoRepository _repository;

        public FeriadoService(IFeriadoRepository repository) : base(repository)
        {
            _repository = repository;
        }

        public Feriado CancelarFeriadoAno(int feriadoID, int feriadoAnoID, UsuarioLogado usuarioLogado)
        {
            var feriado = ObterFeriadoParaCancelarOuInserirFeriadoAno(feriadoID);
            if (!feriado.EhValido) return feriado;

            feriado.CancelarFeriadoAno(feriadoAnoID, usuarioLogado.UsuarioID);
            if (!feriado.EhValido) return feriado;

            var data = feriado.FeriadosAno.First(f => f.FeriadoAnoID == feriadoAnoID).ObterData();

            if (_repository.Atualizar(feriado))
                feriado.AdicionarMensagemDeSucesso($"{(feriado.EhPontoFacultativoOuSemExpediente ? "Ponto facultativo" : "Feriado")} do dia {data.Day} de {((EMes)data.Month).Descricao()} de {data.Year} cancelado com sucesso!");
            else
                feriado.AdicionarQuebraDeRegra($"Não foi possível cancelar o {(feriado.EhPontoFacultativoOuSemExpediente ? "ponto facultativo" : "feriado")} do dia {data.Day} de {((EMes)data.Month).Descricao()} de {data.Year}!");

            return feriado;
        }

        public Feriado InserirFeriadoAno(int feriadoID, DateTime data, string justificativa, UsuarioLogado usuarioLogado)
        {
            var feriado = ObterFeriadoParaCancelarOuInserirFeriadoAno(feriadoID);
            if (!feriado.EhValido) return feriado;

            if (!_repository.EhDiaUtil(data))
            {
                feriado.AdicionarQuebraDeRegra($"O dia {data.Day} de {((EMes)data.Month).Descricao()} de {data.Year} não é dia útil!");
                return feriado;
            }

            if (_repository.EhFeriado(data))
            {
                feriado.AdicionarQuebraDeRegra($"O dia {data.Day} de {((EMes)data.Month).Descricao()} de {data.Year} é feriado!");
                return feriado;
            }

            feriado.AdicionarFeriadoAno(data, justificativa, usuarioLogado.UsuarioID);
            if (!feriado.EhValido) return feriado;

            if (_repository.Atualizar(feriado))
                feriado.AdicionarMensagemDeSucesso($"{(feriado.EhPontoFacultativoOuSemExpediente ? "Ponto facultativo" : "Feriado")} do dia {data.Day} de {((EMes)data.Month).Descricao()} de {data.Year} inserido com sucesso!");
            else
                feriado.AdicionarQuebraDeRegra($"Não foi possível inserir o {(feriado.EhPontoFacultativoOuSemExpediente ? "ponto facultativo" : "feriado")} do dia {data.Day} de {((EMes)data.Month).Descricao()} de {data.Year}!");

            return feriado;
        }

        private Feriado ObterFeriadoParaCancelarOuInserirFeriadoAno(int feriadoID)
        {
            var feriado = _repository.ObterPorID(feriadoID);
            if (feriado == null)
            {
                feriado = new Feriado();
                feriado.AdicionarQuebraDeRegra("Feriado não encontrado!");
                return feriado;
            }

            feriado.VerificaSePodeSerUtilizadoParaAdicionarFeriadoOuPontoFacultativo();
            return feriado;
        }
    }
}