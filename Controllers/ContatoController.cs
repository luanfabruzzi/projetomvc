using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Projeto_mvc.Context;
using Projeto_mvc.Models;

namespace Projeto_mvc.Controllers
{
    //Conexão ao banco de dados + index
    public class ContatoController : Controller
    {
        private readonly AgendaContext _context;

        public ContatoController(AgendaContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var contatos = _context.Contatos.ToList();
            return View(contatos);
        }

        //Comandos de Criar
        public IActionResult Criar()
        {
            return View();
        }

       [HttpPost] 
        public IActionResult Criar(Contato contato)
        {
            if (ModelState.IsValid)
            {
                _context.Contatos.Add(contato);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(contato);
        }


        //Comandos de Editar
        public IActionResult Editar(int id)
        {
            var contato = _context.Contatos.Find(id);
            if (contato == null)
            {
                return RedirectToAction("Index");
            }
            return View(contato);
        }

        [HttpPost]
        public IActionResult Editar(Contato contato)
        {
            var contatoBanco = _context.Contatos.Find(contato.Id);

            contatoBanco.Nome = contato.Nome;
            contatoBanco.Telefone = contato.Telefone;
            contatoBanco.Ativo = contato.Ativo;
            _context.Contatos.Update(contatoBanco);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        //Comando de detalhes
        public IActionResult Detalhes(int id)
        {
            var contato = _context.Contatos.Find(id);
            if (contato == null)
            {
                return RedirectToAction("Index");
            }
            return View(contato);
        }

        //comandos de deletar
        public IActionResult Deletar(int id)
        {
            var contato = _context.Contatos.Find(id);
            if (contato == null)
            {
                return RedirectToAction("Index");
            }
            return View(contato);
        }

        [HttpPost]
        public IActionResult Deletar(Contato contato)
        {
            var contatoBanco = _context.Contatos.Find(contato.Id);
            _context.Contatos.Remove(contatoBanco);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

    }

}