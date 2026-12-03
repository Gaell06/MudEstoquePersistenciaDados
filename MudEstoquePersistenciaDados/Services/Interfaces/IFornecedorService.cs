using MudEstoquePersistenciaDados.Models;

namespace MudEstoquePersistenciaDados.Services.Interfaces
{
    // Contrato do cadastro de Fornecedors: o que a tela pode pedir
    public interface IFornecedorService
    {
        // Lista todas as Fornecedors em ordem alfabética
        Task<IEnumerable<Fornecedor>> ListarTodosAsync();

        // Busca uma Fornecedor pelo Id; devolve null quando não existe
        Task<Fornecedor?> ObterPorIdAsync(int id);

        // Inclui a Fornecedor e devolve o Id gerado pelo banco
        Task<int> AdicionarAsync(Fornecedor fornecedor);

        // Altera a Fornecedor; devolve false quando o Id não existe
        Task<bool> AlterarAsync(Fornecedor fornecedor);

        // Exclui a Fornecedor; devolve false quando o Id não existe
        Task<bool> ExcluirAsync(int id);
    }
    
    }

