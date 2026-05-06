using System.Collections.Generic;

public class FibonacciService
{
    private readonly IFibonacciRepository _repo;

    // Injeção de dependência
    public FibonacciService(IFibonacciRepository repo)
    {
        _repo = repo;
    }

    // Método chamado pelo controller
    public List<int> GetSequence(int count)
    {
        // Aqui poderiam existir validações adicionais
        return _repo.Generate(count);
    }
}