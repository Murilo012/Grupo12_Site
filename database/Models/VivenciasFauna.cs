namespace TCC_Grupo12_III.Models;

public record PontoAnimal(string Id,double X,double Y,List<string> Vizinhos,string Nome,
    string Elemento="",string Acao="",string Objetivo="",string Aprendizado="",bool Permitido=true);
public record VidaAnimal(string Id,int EspecieId,string Nome,string Ilustracao,string Habitat,string Missao,
    string Contexto,string Fonte,List<PontoAnimal> Pontos);
public record VestigioFauna(string Id,string Titulo,string Ilustracao,string Explicacao,double X,double Y);
public record MarcaRastro(string Id,double X,double Y,string Ilustracao,string Proxima,bool Correta=true);
public record CasoRastros(string Id,int EspecieId,string Nome,string Animal,string Habitat,string Titulo,
    string Descoberta,string Fonte,List<VestigioFauna> Vestigios,List<MarcaRastro> Marcas);
