using System.Text.Json;
using TCC_Grupo12_III.Data;
using TCC_Grupo12_III.Models;

namespace TCC_Grupo12_III.Services;

public static class ExpedicaoFaunaService
{
    public const string ListaSP="https://isigam.ambiente.sp.gov.br/sigam3/repositorio/573/documentos/Decreto_Estadual_63853_2018.pdf";
    public const string Bugio="https://prefeitura.sp.gov.br/w/servico/projeto-bugio";
    public const string Felinos="https://www.gov.br/icmbio/pt-br/centrais-de-conteudo/publicacoes/publicacoes-diversas/fauna-e-flora/Fogo_e_Fauna_da_Canastra_Guia_de_Mamiferos_compressed.pdf";
    public const string BugioCantareira="https://prefeitura.sp.gov.br/web/meio_ambiente/w/apos-cuidados-da-prefeitura-de-sao-paulo-bugios-ruivos-serao-devolvidos-a-natureza";
    public const string Onca="https://prefeitura.sp.gov.br/web/meio_ambiente/w/noticias/23420";
    public const string Cantareira="https://www.infraestruturameioambiente.sp.gov.br/institutoflorestal/wp-content/uploads/sites/234/2013/10/AP-149.pdf";

    public static JornadaJogo Criar(AppDbContext db,string modo)
    {
        var bugio=db.Especies.FirstOrDefault(e=>e.NomeCientifico=="Alouatta guariba"||e.NomeCientifico=="Alouatta guariba clamitans");
        var jagua=db.Especies.FirstOrDefault(e=>e.NomeCientifico=="Leopardus pardalis");
        var onca=db.Especies.FirstOrDefault(e=>e.NomeCientifico=="Puma concolor");
        if(bugio is null||jagua is null||onca is null)return new(){Tipo=modo};
        AnimalFotografico Animal(string id,Especie e,string arte,string habito,string descoberta,string pista,double x,double y,double tamanho)=>
            new(id,e.Id,e.Nome,arte,habito,descoberta,pista,arte=="bugio"?"Em perigo em São Paulo · EN (lista estadual de 2018)":"Vulnerável em São Paulo · VU (lista estadual de 2018)",arte=="bugio"?habito=="voz"?BugioCantareira:Bugio:arte=="onca"?Onca:Felinos,x,y,tamanho);
        if(modo=="fotografia")return new(){Tipo=modo,Versao=1,Cenas=[
            new("copas","Vida nas copas","Observe os galhos. Há três registros para descobrir.",[
                Animal("bugio-folhas",bugio,"bugio","folhas","O bugio se alimenta de folhas e frutos. A vegetação nativa é alimento e abrigo.","Procure folhas perto de um rosto, no alto à esquerda.",22,33,17),
                Animal("bugio-grupo",bugio,"bugio","grupo","Bugios vivem em grupos. Proteger a floresta ajuda a manter essas relações e seus deslocamentos.","Um pequeno grupo está entre os galhos da direita.",76,43,18),
                Animal("bugio-voz",bugio,"bugio","voz","As vocalizações fortes são uma característica dos bugios. Observe sem imitar sons para atraí-los.","Observe o galho baixo, perto do centro.",49,68,16)]),
            new("ciliar","Mata junto ao córrego","A noite revela outros hábitos. Encontre dois felinos.",[
                Animal("jagua-noite",jagua,"jaguatirica","andar","A jaguatirica tem hábitos predominantemente noturnos e solitários. Fotografar à distância evita perturbá-la.","Procure uma cauda longa entre as plantas da margem esquerda.",24,62,19),
                Animal("onca-solo",onca,"onca","andar","A onça-parda se desloca pelo chão da floresta e precisa de áreas preservadas para viver.","Uma silhueta de cor uniforme atravessa a mata à direita.",74,45,22)]),
            new("solo","Entre folhas e sombras","As cores da pelagem ajudam a se esconder. Encontre os dois registros.",[
                Animal("jagua-manchas",jagua,"jaguatirica","camuflagem","As manchas da jaguatirica ajudam na camuflagem. Conhecer essa característica facilita observar sem se aproximar.","Há manchas entre as folhas, no canto inferior direito.",75,70,19),
                Animal("onca-solitaria",onca,"onca","solitaria","A onça-parda costuma ter hábitos solitários. Um animal sozinho em seu habitat não precisa ser tocado ou retirado de lá.","Uma cauda curva aparece atrás da vegetação à esquerda.",25,43,21)])]};
        return new(){Tipo="caminhos",Versao=1,Tabuleiros=[
            CriarTabuleiro("copas",bugio.Id,bugio.Nome,"bugio","Conecte as copas","Gire os trechos verdes e ligue o bugio às árvores com alimento.","Bugios vivem nas árvores e dependem da vegetação para encontrar alimento e abrigo. Copas conectadas favorecem seus deslocamentos.",Bugio,[4,5,1,2,6,10,11]),
            CriarTabuleiro("margens",jagua.Id,jagua.Nome,"jaguatirica","Reconecte a mata","Encontre uma ligação de vegetação entre os dois fragmentos.","A jaguatirica utiliza ambientes florestados. Fragmentos isolados dificultam os deslocamentos; conservar a conexão entre eles protege a fauna.",Cantareira,[4,5,9,10,6,7,11]),
            CriarTabuleiro("fragmentos",onca.Id,onca.Nome,"onca","Uma floresta com passagem","Ligue as áreas de mata sem atravessar os blocos cinza.","A onça-parda precisa se deslocar por áreas de vegetação. Planejar conexões e passagens de fauna ajuda a reduzir o isolamento e os conflitos com vias.",Cantareira,[4,0,1,5,6,10,11])]};
    }

    // Portas: norte=1, leste=2, sul=4, oeste=8. A solução não é enviada ao navegador.
    public static int Portas(PecaFloresta p,int rotacao)
    {
        if(p.Fixa)return p.Portas;
        var portas=p.Tipo=="curva"?3:p.Tipo=="reta"?10:0;
        for(var i=0;i<rotacao;i++)portas=((portas<<1)&15)|(portas>>3);
        return portas;
    }
    private static int Direcao(int de,int para)=>(para-de) switch {-4=>0,1=>1,4=>2,-1=>3,_=>throw new ArgumentException("Trechos não vizinhos.")};
    public static TabuleiroFauna CriarTabuleiro(string id,int especie,string nome,string arte,string titulo,string objetivo,string aprendizado,string fonte,int[] caminho)
    {
        var pecas=Enumerable.Range(0,16).Select(i=>new PecaFloresta(i is 3 or 12?"bloqueio":i%2==0?"reta":"curva",Random.Shared.Next(4),i is 3 or 12)).ToList();
        for(var i=0;i<caminho.Length;i++){
            var p=caminho[i];var portas=0;
            if(i>0)portas|=1<<Direcao(p,caminho[i-1]);if(i+1<caminho.Length)portas|=1<<Direcao(p,caminho[i+1]);
            if(i==0||i==caminho.Length-1){pecas[p]=new(i==0?"inicio":"fim",0,true,portas);continue;}
            pecas[p]=new(portas is 5 or 10?"reta":"curva",Random.Shared.Next(4));
        }
        // Sempre há trabalho a fazer ao começar, mesmo que o embaralhamento acerte a rota.
        var tabuleiro=new TabuleiroFauna(id,especie,nome,arte,titulo,objetivo,aprendizado,fonte,caminho[0],caminho[^1],pecas);
        if(Conectar(tabuleiro,pecas.Select(p=>p.Rotacao).ToList()).Contains(tabuleiro.Fim)){
            var index=caminho[1];pecas[index]=pecas[index] with{Rotacao=(pecas[index].Rotacao+1)%4};
        }
        return tabuleiro;
    }
    public static HashSet<int> Conectar(TabuleiroFauna t,IReadOnlyList<int> rotacoes)
    {
        var visitados=new HashSet<int>{t.Inicio};var fila=new Queue<int>();fila.Enqueue(t.Inicio);
        while(fila.TryDequeue(out var atual)){
            var portas=Portas(t.Pecas[atual],rotacoes[atual]);
            foreach(var d in new[]{0,1,2,3}){
                var row=atual/4;var col=atual%4;var r=row+(d==0?-1:d==2?1:0);var c=col+(d==3?-1:d==1?1:0);
                if(r is <0 or >3||c is <0 or >3||(portas&(1<<d))==0)continue;
                var next=r*4+c;
                if((Portas(t.Pecas[next],rotacoes[next])&(1<<((d+2)%4)))!=0&&visitados.Add(next))fila.Enqueue(next);
            }
        }
        return visitados;
    }
    public static string? Agir(JornadaJogo jogo,EstadoJornadaJogo e,string acao,string alvo)
    {
        if(jogo.Tipo=="fotografia"){
            if(e.CenaAtual<0||e.CenaAtual>=jogo.Cenas.Count)return null;
            var cena=jogo.Cenas[e.CenaAtual];
            if(acao=="proximo-habitat"){
                if(!cena.Animais.All(a=>e.Objetivos.Contains("foto-"+a.Id)))return "Ainda há registros neste habitat. Observe as pistas e tente novamente.";
                if(e.CenaAtual+1>=jogo.Cenas.Count)return "Seu álbum está completo.";
                e.CenaAtual++;return "Novo habitat. Procure os animais entre a vegetação e enquadre seu próximo registro.";
            }
            if(acao!="fotografar")return null;
            var animal=cena.Animais.FirstOrDefault(a=>a.Id==alvo);
            if(animal is null)return null;
            if(!e.Objetivos.Add("foto-"+animal.Id))return "Este comportamento já está no seu álbum. Procure outro registro.";
            return $"Fotografia registrada: {animal.Nome}! {animal.Descoberta}";
        }
        if(jogo.Tipo!="caminhos"||e.TabuleiroAtual<0||e.TabuleiroAtual>=jogo.Tabuleiros.Count)return null;
        var tabuleiro=jogo.Tabuleiros[e.TabuleiroAtual];
        if(acao=="proximo-corredor"){
            if(!e.Objetivos.Contains("corredor-"+tabuleiro.Id))return "Conecte os fragmentos antes de continuar.";
            if(e.TabuleiroAtual+1>=jogo.Tabuleiros.Count)return "Todas as conexões estão completas.";
            e.TabuleiroAtual++;e.Rotacoes=[];e.TrilhaConectada=[];return "Nova paisagem. Pense em como este animal se desloca pela floresta.";
        }
        if(acao!="testar-corredor")return null;
        if(string.IsNullOrWhiteSpace(alvo)||alvo.Length>1024)return null;
        List<int>? rotacoes;try{rotacoes=JsonSerializer.Deserialize<List<int>>(alvo);}catch(JsonException){return null;}
        if(rotacoes is null||rotacoes.Count!=16||rotacoes.Any(r=>r is <0 or >3)||tabuleiro.Pecas.Where((p,i)=>p.Fixa&&rotacoes[i]!=p.Rotacao).Any())return null;
        if(e.Objetivos.Contains("corredor-"+tabuleiro.Id))return "Esta conexão já foi registrada. Siga para a próxima paisagem.";
        e.Rotacoes=rotacoes;e.TrilhaConectada=Conectar(tabuleiro,rotacoes);
        if(!e.TrilhaConectada.Contains(tabuleiro.Fim)){e.Revisoes++;return "A conexão para antes do destino. Os trechos destacados mostram até onde ela chegou. Gire as peças e tente de novo.";}
        e.Objetivos.Add("corredor-"+tabuleiro.Id);return "Conexão concluída! "+tabuleiro.Aprendizado;
    }
}
