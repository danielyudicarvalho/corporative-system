using System;

namespace Domain.Logic.Entities.Poco.ESaniagro
{
    [Serializable]
    public abstract class BaseRetorno
    {
        public Status Status { get; set; }

        public string LinkCreate { get; set; }

        public Paginacao Paginacao { get; set; }
    }
}
