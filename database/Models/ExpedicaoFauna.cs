namespace TCC_Grupo12_III.Models;

public record AnimalFotografico(string Id,int EspecieId,string Nome,string Ilustracao,string Habito,
    string Descoberta,string Pista,string Conservacao,string Fonte,double X,double Y,double Tamanho);
public record CenaFotografica(string Id,string Titulo,string Descricao,List<AnimalFotografico> Animais);
public record PecaFloresta(string Tipo,int Rotacao,bool Fixa=false,int Portas=0);
public record TabuleiroFauna(string Id,int EspecieId,string Nome,string Ilustracao,string Titulo,
    string Objetivo,string Aprendizado,string Fonte,int Inicio,int Fim,List<PecaFloresta> Pecas);
