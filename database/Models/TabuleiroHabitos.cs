namespace TCC_Grupo12_III.Models;

public record FotoHabitos(string Id,string Nome,string Imagem,string Autor,string Licenca,string LicencaUrl,string Fonte,string Descricao);
public record PecaHabitos(string Id,string Nome,string Categoria,List<string> Fotos,string Descricao);
public record NecessidadeHabitos(string Id,string Nome,List<string> Aceita,string Aprendizado);
public record AnimalHabitos(string Id,int EspecieId,string Nome,string Cientifico,string Foto,string Fonte,string Preservacao,List<NecessidadeHabitos> Necessidades)
{
    // Campos opcionais mantêm os snapshots das partidas anteriores legíveis.
    public string Grupo { get; init; } = "";
    public string Conservacao { get; init; } = "";
}
