using Microsoft.AspNetCore.Mvc;
using ControleMercadinho.Models;
using ControleMercadinho.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ControleMercadinho.Controllers;

public class ProdutosController : Controller
{
    private readonly AppDbContext _context;
    public ProdutosController(AppDbContext context)
    {
        _context = context;
    }
    public IActionResult Index()
    {
        var produto = _context.Produtos
    .Include(p => p.Categoria)
    .Include(p => p.Fornecedor)
    .ToList();
        return View(produto);
    }

    public IActionResult Create()
    {
        ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nome");
        ViewData["FornecedorId"] = new SelectList(_context.Fornecedores, "Id", "Nome");
        return View();
    }

    [HttpPost]

    public IActionResult Create(Produto produto)
    {
        if (ModelState.IsValid)
        {
            _context.Produtos.Add(produto);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(produto);
    }

    public IActionResult Edit(int id)
    {
        ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nome");
        ViewData["FornecedorId"] = new SelectList(_context.Fornecedores, "Id", "Nome");
        var produto = _context.Produtos.Find(id);
        return View(produto);
    }

    [HttpPost]

    public IActionResult Edit(Produto produto)
    {
        if (ModelState.IsValid)
        {
            _context.Produtos.Update(produto);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(produto);
    }

    public IActionResult Delete(int id)
    {
        return View();
    }

    [HttpPost, ActionName("Delete")]

    public IActionResult Deletea(int id)
    {
        var produto = _context.Produtos.Find(id);
        if (produto == null)
        {
            return NotFound();
        }

        _context.Remove(produto);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }
}