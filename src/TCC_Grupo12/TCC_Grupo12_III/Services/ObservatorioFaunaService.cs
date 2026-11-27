using System.Text.Json;
using TCC_Grupo12_III.Data;
using TCC_Grupo12_III.Models;
namespace TCC_Grupo12_III.Services;

public static class ObservatorioFaunaService
{
    public static JornadaJogo Criar(AppDbContext db)
    {
        var estacoes=new List<EstacaoFauna>();
        // Horário e posição são contextos simplificados da simulação, baseados no acervo.
        foreach(var item in new[]{(Id:"papagaio",Cientifico:"Amazona vinacea",Periodo:0,Altura:2,Grupo:true),
            (Id:"jaguatirica",Cientifico:"Leopardus pardalis",Periodo:1,Altura:0,Grupo:false),
            (Id:"bugio",Cientifico:"Alouatta guariba",Periodo:0,Altura:2,Grupo:true),
            (Id:"cateto",Cientifico:"Pecari tajacu",Periodo:0,Altura:0,Grupo:true)}){
            var e=db.Especies.FirstOrDefault(e=>e.NomeCientifico==item.Cientifico);
            if(e is null||string.IsNullOrWhiteSpace(e.Habitat)||string.IsNullOrWhiteSpace(e.Caracteristicas))continue;
            estacoes.Add(new(item.Id,e.Id,e.Nome,e.NomeCientifico,item.Id,item.Periodo,item.Altura,
                e.Habitat,e.Caracteristicas,e.Comportamento,e.FonteCientifica,item.Grupo));
        }
        var principais=estacoes.Where(e=>e.Id is "papagaio" or "jaguatirica").ToList();
        principais.AddRange(estacoes.Where(e=>e.Id is "bugio" or "cateto").OrderBy(_=>Random.Shared.Next()).Take(1));
        return new(){Tipo="observatorio",Versao=1,Estacoes=principais.OrderBy(_=>Random.Shared.Next()).ToList()};
    }
    public static string? Agir(JornadaJogo jogo,EstadoJornadaJogo e,string acao,string alvo)
    {
        if(e.EstacaoAtual<0||e.EstacaoAtual>=jogo.Estacoes.Count)return null;
        var estacao=jogo.Estacoes[e.EstacaoAtual];
        if(acao=="proxima-observacao"){
            if(!e.ObservacaoConfirmada)return "Registre esta espécie antes de seguir para outro ponto da expedição.";
            if(e.EstacaoAtual+1>=jogo.Estacoes.Count)return "Todas as observações foram registradas.";
            e.EstacaoAtual++;e.ObservacaoConfirmada=false;e.PeriodoObservacao=0;e.AlturaObservacao=1;e.DistanciaObservacao=1;
            return "Nova estação. Leia as pistas e ajuste seu ponto de observação.";
        }
        if(acao!="observar")return null;
        AjusteObservacao? ajuste;
        try{ajuste=JsonSerializer.Deserialize<AjusteObservacao>(alvo);}catch(JsonException){return null;}
        if(ajuste is null||ajuste.Periodo is <0 or >1||ajuste.Altura is <0 or >2||ajuste.Distancia is <0 or >2)return null;
        if(e.ObservacaoConfirmada)return "Este registro já está salvo. Continue sua expedição.";
        e.PeriodoObservacao=ajuste.Periodo;e.AlturaObservacao=ajuste.Altura;e.DistanciaObservacao=ajuste.Distancia;
        if(ajuste.Distancia==2){e.Revisoes++;return "Você se aproximou demais. O animal se afasta. Recue e observe sem interferir em seus hábitos.";}
        if(ajuste.Periodo!=estacao.Periodo){e.Revisoes++;return $"Ainda não foi desta vez. Nesta estação, observe durante {(estacao.Periodo==1?"a noite":"o dia")}. As pistas da ficha ajudam a planejar a observação.";}
        if(ajuste.Altura!=estacao.Altura){e.Revisoes++;return $"A lente está fora do ponto. Procure {(estacao.Altura==2?"a copa das árvores":"o chão da floresta")}. {estacao.Habitat}";}
        e.ObservacaoConfirmada=true;e.Objetivos.Add("observacao-"+estacao.Id);
        return $"Observação registrada: {estacao.Nome}! {estacao.Caracteristicas} Você respeitou o espaço do animal.";
    }
}
