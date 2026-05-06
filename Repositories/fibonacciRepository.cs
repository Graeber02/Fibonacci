public class FibonacciRepository : IFibonacciRepository
{
    // Método que gera os X primeiros números da sequência
    public List<int> Generate(int count)
    {
        var result = new List<int>();

        // se numero invalido retorna vazio
        if (count <= 0)
            return result;

        // Primeiro elemento
        result.Add(0);

        // Se pedir apenas 1 elemento
        if (count == 1)
            return result;

        // Segundo elemento
        result.Add(1);

        // gera os próximos elementos da sequência
        for (int i = 2; i < count; i++)
        {
            // soma os dois ultimos elementos para gerar o próximo
            int next = result[i - 1] + result[i - 2];
            result.Add(next);
        }

        return result;
    }
}