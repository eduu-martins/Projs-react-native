using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MyApp.Namespace
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutosController : ControllerBase
    {
        public List<Produto> get()
        {
            List<Produto> todosProdutos = new List<Produto>();

            Produto p1 = new Produto();
            p1.CodigoBarras = "78945612345";
            p1.Descricao = "Coca Cola 2L";
            p1.Valor = 10.9M;
            //return p1;
            Produto p2 = new Produto();
            p2.CodigoBarras = "78945612345";
            p2.Descricao = "Pao de queijo";
            p2.Valor = 5.6M;
            //return p1;
            todosProdutos.Add(p1);
            todosProdutos.Add(p2);
            return todosProdutos;
        }
    }
}
