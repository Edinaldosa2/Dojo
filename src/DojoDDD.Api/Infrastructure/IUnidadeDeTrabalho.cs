using System;

namespace DojoDDD.Api.Infrastructure
{
    public interface IUnidadeDeTrabalho
    {
        T Executar<T>(Func<T> acao);
        void Executar(Action acao);
    }
}
