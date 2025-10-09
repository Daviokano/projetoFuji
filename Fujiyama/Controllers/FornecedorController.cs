using Fujiyama.Models;
using Microsoft.AspNetCore.Mvc;
using MySql.Data;
using MySql.Data.MySqlClient;

namespace Fujiyama.Controllers
{
    public class FornecedorController : Controller
    {
        private readonly IConfiguration _configuration;
        public FornecedorController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        [HttpGet]
        public IActionResult Cadastrar()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Cadastrar(Fornecedor fornecedor)
        {
            string? connectionString = _configuration.GetConnectionString("DefaultConnection");
            using var connection = new MySqlConnection(connectionString);
            connection.Open();

            string sql = "INSERT INTO tbFornecedor (CNPJ, Nome, Endereco, telefone, email) VALUES (@CNPJ, @Nome, @Endereco, @Telefone, @Email)";
            MySqlCommand command = new MySqlCommand(sql, connection);

            command.Parameters.AddWithValue("@CNPJ", fornecedor.CNPJ);
            command.Parameters.AddWithValue("@Nome", fornecedor.Nome);
            command.Parameters.AddWithValue("@Endereco", fornecedor.Endereco);
            command.Parameters.AddWithValue("@Telefone", fornecedor.Telefone);
            command.Parameters.AddWithValue("@Email", fornecedor.Email);

            command.ExecuteNonQuery();

            return RedirectToAction("Index", "Home");



        }
    }
}
