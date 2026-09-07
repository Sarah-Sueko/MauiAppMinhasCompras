using MauiAppMinhasCompras.Models;
using SQLite;

namespace MauiAppMinhasCompras.Helpers
{
    public class SQLiteDatabaseHelper
    {
        readonly SQLiteAsyncConnection _conn;

        public SQLiteDatabaseHelper(string path)
        {
            _conn = new SQLiteAsyncConnection(path);
            _conn.CreateTableAsync<Produto>().Wait();
        }

        // inserir
        public Task<int> Insert(Produto p)
        {
            return _conn.InsertAsync(p);
        }

        // atualizar
        public Task<int> Update(Produto p)
        {
            return _conn.UpdateAsync(p);
        }

        // excluir
        public Task<int> Delete(int id)
        {
            return _conn.Table<Produto>()
                .DeleteAsync(i => i.Id == id);
        }

        // listar todos
        public Task<List<Produto>> GetAll()
        {
            return _conn.Table<Produto>()
                .ToListAsync();
        }

        // pesquisar
        public Task<List<Produto>> Search(string q)
        {
            string sql =
                "SELECT * FROM Produto WHERE Descricao LIKE ?";

            return _conn.QueryAsync<Produto>(
                sql,
                "%" + q + "%"
            );
        }
    }
}