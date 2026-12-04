using System.Net;
using System.Security.Claims;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TCC_Grupo12_III.Data;
using TCC_Grupo12_III.Models;
using TCC_Grupo12_III.Services;

namespace TCC_Grupo12_III.Controllers;

public class EducacaoController(AppDbContext db, IWebHostEnvironment env) : Controller
{
    private int Uid => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    private static string HtmlParaTexto(string? html)
    {
        if (string.IsNullOrWhiteSpace(html)) return string.Empty;
        var norm = Regex.Replace(html, @"<\s*br\s*/?\s*>", "\n", RegexOptions.IgnoreCase);
        norm = Regex.Replace(norm, @"</\s*(p|h1|h2|h3|h4|li|div)\s*>", "\n\n", RegexOptions.IgnoreCase);
        var semTags = Regex.Replace(norm, "<[^>]+>", string.Empty);
        var decodificado = WebUtility.HtmlDecode(semTags).Replace("\r\n", "\n");
        var linhas = decodificado.Split('\n').Select(l => l.Trim());
        var texto = string.Join("\n", linhas);
        return Regex.Replace(texto, @"\n{3,}", "\n\n").Trim();
    }

    private static string TextoParaHtml(string? texto)
    {
        var limpo = (texto ?? string.Empty).Trim().Replace("\r\n", "\n");
        return WebUtility.HtmlEncode(limpo).Replace("\n", "<br>");
    }

    public IActionResult Index(string? busca = null)
    {
        ViewBag.Busca = busca;
        return View(EducacaoService.ObterTodos(db, null, busca));
    }

    public IActionResult Artigo(string? slug)
    {
        var a = EducacaoService.ObterTodos(db).FirstOrDefault(x => x.Slug == slug);
        if (a == null) return NotFound();
        ViewBag.Conteudo = HtmlParaTexto(a.ConteudoHtml);
        return View(a);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Publicar()
    {
        return View(new VozForm
        {
            Autor = User.Identity?.Name ?? "",
            Categoria = "Educação ambiental",
            PublicarAgora = true
        });
    }

    [Authorize(Roles = "Admin"), HttpPost, ValidateAntiForgeryToken]
    public IActionResult Publicar(VozForm f)
    {
        if (!ModelState.IsValid) return View(f);

        var u = db.Usuarios.Find(Uid);
        if (u == null) return Forbid();

        var autor = string.IsNullOrWhiteSpace(f.Autor) ? u.Nome : f.Autor.Trim();
        var categoria = string.IsNullOrWhiteSpace(f.Categoria) ? "Educação ambiental" : f.Categoria.Trim();
        var publicar = f.PublicarAgora;

        db.EstudosCientificos.Add(new EstudoCientifico
        {
            UsuarioId = u.Id,
            Titulo = f.Titulo.Trim(),
            Subtitulo = "Conteúdo Educativo",
            Resumo = f.Resumo.Trim(),
            ConteudoHtml = TextoParaHtml(f.Conteudo),
            ReferenciasTexto = f.Referencias.Trim(),
            Autor = autor,
            Categoria = categoria,
            Slug = "conteudo-" + Guid.NewGuid().ToString("N"),
            StatusAprovacao = publicar ? "Aprovado" : "Oculto",
            DataSubmissao = DateTime.Now,
            DataResposta = publicar ? DateTime.Now : null
        });

        db.SaveChanges();
        TempData["Sucesso"] = publicar
            ? "Conteúdo educativo publicado."
            : "Conteúdo salvo como oculto.";
        return RedirectToAction(nameof(Revisar));
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Revisar()
    {
        var lista = db.EstudosCientificos
            .Include(x => x.Usuario)
            .OrderByDescending(x => x.DataSubmissao)
            .ToList();
        return View(lista);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Editar(int id)
    {
        var e = db.EstudosCientificos.Find(id);
        if (e == null) return NotFound();

        return View(new VozForm
        {
            Id = e.Id,
            Titulo = e.Titulo,
            Categoria = string.IsNullOrWhiteSpace(e.Categoria) ? "Educação ambiental" : e.Categoria,
            Autor = e.Autor,
            Resumo = e.Resumo,
            Conteudo = HtmlParaTexto(e.ConteudoHtml),
            Referencias = e.ReferenciasTexto ?? "",
            PublicarAgora = e.StatusAprovacao == "Aprovado"
        });
    }

    [Authorize(Roles = "Admin"), HttpPost, ValidateAntiForgeryToken]
    public IActionResult Editar(int id, VozForm f)
    {
        var e = db.EstudosCientificos.Find(id);
        if (e == null) return NotFound();

        f.Id = id;
        if (!ModelState.IsValid) return View(f);

        e.Titulo = f.Titulo.Trim();
        e.Subtitulo = "Conteúdo Educativo";
        e.Categoria = string.IsNullOrWhiteSpace(f.Categoria) ? "Educação ambiental" : f.Categoria.Trim();
        e.Autor = string.IsNullOrWhiteSpace(f.Autor) ? (User.Identity?.Name ?? e.Autor) : f.Autor.Trim();
        e.Resumo = f.Resumo.Trim();
        e.ConteudoHtml = TextoParaHtml(f.Conteudo);
        e.ReferenciasTexto = f.Referencias.Trim();
        e.StatusAprovacao = f.PublicarAgora ? "Aprovado" : "Oculto";
        if (f.PublicarAgora) e.DataResposta = DateTime.Now;

        db.SaveChanges();
        TempData["Sucesso"] = "Conteúdo educativo atualizado.";
        return RedirectToAction(nameof(Revisar));
    }

    [Authorize(Roles = "Admin"), HttpPost, ValidateAntiForgeryToken]
    public IActionResult Moderar(int id, bool aprovar)
    {
        var e = db.EstudosCientificos.Find(id);
        if (e == null) return NotFound();

        e.StatusAprovacao = aprovar ? "Aprovado" : "Oculto";
        e.DataResposta = DateTime.Now;
        db.SaveChanges();

        TempData["Sucesso"] = aprovar
            ? "Conteúdo publicado na seção Conteúdos Educativos."
            : "Conteúdo ocultado da exibição pública.";
        return RedirectToAction(nameof(Revisar));
    }

    [Authorize(Roles = "Admin"), HttpPost, ValidateAntiForgeryToken]
    public IActionResult Excluir(int id)
    {
        var e = db.EstudosCientificos.Find(id);
        if (e == null) return NotFound();

        if (!string.IsNullOrEmpty(e.ImagemUrl) && e.ImagemUrl.StartsWith("/uploads/estudos/", StringComparison.OrdinalIgnoreCase))
        {
            var webRoot = Path.GetFullPath(env.WebRootPath);
            var caminho = Path.GetFullPath(Path.Combine(webRoot, e.ImagemUrl.TrimStart('/', '\\').Replace('/', Path.DirectorySeparatorChar)));
            if (caminho.StartsWith(webRoot, StringComparison.OrdinalIgnoreCase) && System.IO.File.Exists(caminho))
            {
                System.IO.File.Delete(caminho);
            }
        }

        db.EstudosCientificos.Remove(e);
        db.SaveChanges();
        TempData["Sucesso"] = "Conteúdo educativo excluído.";
        return RedirectToAction(nameof(Revisar));
    }
}
