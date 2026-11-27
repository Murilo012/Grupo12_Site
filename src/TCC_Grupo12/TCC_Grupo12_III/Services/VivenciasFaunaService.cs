using TCC_Grupo12_III.Data;
using TCC_Grupo12_III.Models;

namespace TCC_Grupo12_III.Services;

public static class VivenciasFaunaService
{
    public const string CacaJaguatirica="A jaguatirica é carnívora e costuma estar ativa à noite e ao anoitecer. Pequenos roedores estão entre suas presas. Preservar a mata protege essa relação entre os animais.";
    // Atualiza a apresentação das partidas existentes sem regravar seus snapshots,
    // posições ou identificadores dos objetivos já conquistados.
    public static VidaAnimal Apresentar(VidaAnimal vida)=>vida.Id!="jagua"?vida:vida with {
        Missao="Cace ao anoitecer, use a camuflagem e encontre um refúgio.",
        Pontos=vida.Pontos.Select(p=>p.Id=="presas"&&p.Objetivo=="alimento"?p with {
            Nome="Caça ao anoitecer",Elemento="caca",Acao="Caçar ao anoitecer",Aprendizado=CacaJaguatirica
        }:p).ToList()
    };
    public const string GuiaRastros="https://www.gov.br/icmbio/pt-br/centrais-de-conteudo/guiapredadores-pdf";
    public static string Nome(string? tipo)=>tipo switch {"habitos"=>"Tabuleiro dos Hábitos","pele"=>"Na Pele do Animal","rastros"=>"Rastros da Floresta","fotografia"=>"Safári fotográfico","caminhos"=>"Caminhos da Fauna","observatorio"=>"Observatório da fauna",_=>"Versão anterior"};
    public static JornadaJogo Criar(AppDbContext db,string modo)
    {
        var bugio=db.Especies.FirstOrDefault(e=>e.NomeCientifico=="Alouatta guariba"||e.NomeCientifico=="Alouatta guariba clamitans");
        var cateto=db.Especies.FirstOrDefault(e=>e.NomeCientifico=="Pecari tajacu");
        var jagua=db.Especies.FirstOrDefault(e=>e.NomeCientifico=="Leopardus pardalis");
        if(bugio is null||cateto is null||jagua is null)return new(){Tipo=modo};
        if(modo=="pele")return new(){Versao=2,Tipo=modo,Vidas=[
            new("bugio",bugio.Id,bugio.Nome,"bugio","copas","Coma folhas, reencontre seu grupo e descanse na copa.","Você vive pelas árvores. Procure passagens entre os galhos; o chão não faz parte deste percurso.",ExpedicaoFaunaService.BugioCantareira,[
                new("inicio",12,59,["galho"],"Ponto de partida"),
                new("galho",29,47,["inicio","folhas","baixo"],"Bifurcação entre galhos"),
                new("folhas",43,30,["galho","ponte"],"Folhas nativas","folha","Comer folhas","alimento","Bugios se alimentam de folhas e frutos. A vegetação é alimento e abrigo."),
                new("ponte",60,39,["folhas","grupo"],"Passagem pelas copas"),
                new("grupo",76,44,["ponte","abrigo"],"Seu grupo","grupo","Reencontrar o grupo","grupo","Bugios vivem em grupos. A conexão entre as árvores ajuda a manter seus deslocamentos."),
                new("abrigo",87,24,["grupo"],"Copa protegida","copa","Descansar na copa","abrigo","A vida do bugio acontece nas árvores. Proteger as copas conserva espaço para alimentação e descanso."),
                new("baixo",31,80,["galho"],"Chão da floresta","solo","","","Este percurso é pelas copas. Procure uma passagem entre os galhos.",false)]),
            new("cateto",cateto.Id,cateto.Nome,"cateto","solo","Procure frutos, acompanhe o grupo e encontre abrigo na mata.","Você se desloca pelo chão. Investigue o alimento e use a vegetação como proteção.",cateto.FonteCientifica,[
                new("inicio",12,70,["passagem"],"Ponto de partida"),new("passagem",29,67,["inicio","frutos","arvore"],"Passagem na mata"),
                new("frutos",45,73,["passagem","grupo"],"Frutos no chão","fruto","Procurar alimento","alimento","O cateto é onívoro. Frutos e raízes fazem parte de sua alimentação, junto de outros recursos descritos na ficha."),
                new("grupo",64,66,["frutos","abrigo"],"Seu grupo","grupo","Acompanhar o grupo","grupo","Catetos costumam viver em grupos. Conservar a mata favorece seus deslocamentos e a busca por alimento."),
                new("abrigo",85,72,["grupo"],"Vegetação de abrigo","copa","Entrar no abrigo","abrigo","O cateto utiliza o chão da floresta. A vegetação oferece alimento e proteção."),
                new("arvore",31,31,["passagem"],"Galhos altos","copa","","","O cateto se desloca pelo chão. Continue pela passagem de vegetação.",false)]),
            new("jagua",jagua.Id,jagua.Nome,"jaguatirica","ciliar","Cace ao anoitecer, use a camuflagem e encontre um refúgio.","A mata está ao anoitecer. Seu percurso é solitário e passa por áreas de cobertura vegetal.",ExpedicaoFaunaService.Felinos,[
                new("inicio",12,65,["margem"],"Ponto de partida"),new("margem",28,70,["inicio","presas","aberto"],"Margem com vegetação"),
                new("presas",43,59,["margem","folhagem"],"Caça ao anoitecer","caca","Caçar ao anoitecer","alimento",CacaJaguatirica),
                new("folhagem",63,65,["presas","abrigo"],"Folhagem e sombras","manchas","Usar a camuflagem","camuflagem","A pelagem manchada da jaguatirica ajuda na camuflagem entre folhas e sombras."),
                new("abrigo",84,55,["folhagem"],"Refúgio na mata","copa","Descansar no refúgio","abrigo","A jaguatirica tem hábitos predominantemente noturnos e solitários. Preservar a mata mantém seus refúgios."),
                new("aberto",28,34,["margem"],"Área sem cobertura","solo","","","Procure uma passagem com vegetação. A cobertura da mata ajuda a manter abrigo e camuflagem.",false)])]};

        return new(){Tipo="rastros",Investigacoes=[
            new("cateto",cateto.Id,cateto.Nome,"cateto","solo","Marcas no chão","As marcas de cascos, a procura de alimento no solo e os deslocamentos em grupo apontam para o cateto desta cena. Um conjunto de evidências informa mais que uma pegada isolada.",GuiaRastros,[
                new("cascos","Marcas de cascos","casco","Há duas marcas principais de casco no solo. Compare o desenho com as marcas que continuam pela cena.",23,70),
                new("alimento","Frutos e solo remexido","fruto","Frutos caídos e procura de alimento no chão combinam com os hábitos alimentares descritos na ficha do cateto.",56,59),
                new("grupo","Várias passagens juntas","grupo","Há rastros próximos uns dos outros. Nesta investigação, isso é uma pista de deslocamento em grupo.",78,75)],Rota("casco",false)),
            new("bugio",bugio.Id,bugio.Nome,"bugio","copas","Sinais nas copas","Folhas e frutos, passagem pelos galhos e vocalização levam ao grupo de bugios. A observação final confirma o animal desta cena.",ExpedicaoFaunaService.BugioCantareira,[
                new("folhas","Folhas e frutos nos galhos","folha","A alimentação baseada em folhas e frutos é uma das pistas. Observe outras evidências antes de concluir.",25,36),
                new("galhos","Passagem pelas árvores","copa","Os sinais continuam no alto. O animal desta cena se desloca pelas copas, e não pelo caminho no chão.",52,49),
                new("voz","Vocalização na mata","som","Os bugios são conhecidos por vocalizações fortes. As ondas desenhadas representam esse indício, sem reproduzir chamados para atrair animais.",76,31)],Rota("folha",true)),
            new("jagua",jagua.Id,jagua.Nome,"jaguatirica","ciliar","Um visitante ao anoitecer","As marcas de felino, a camuflagem manchada e o percurso solitário ao anoitecer se juntam à observação final da jaguatirica. O tamanho de uma pegada, sozinho, não identifica a espécie.",ExpedicaoFaunaService.Felinos,[
                new("pegadas","Marcas arredondadas","pegada","Estas marcas são uma representação simplificada de pegadas de felino. É preciso combinar outros sinais para identificar a espécie.",22,67),
                new("pelagem","Pelagem entre as folhas","manchas","Um trecho de pelagem manchada aparece atrás da folhagem. Essa característica ajuda na camuflagem.",55,57),
                new("horario","Um percurso solitário","noite","Nesta cena ao anoitecer, há um percurso isolado. A atividade predominantemente noturna e solitária é uma característica da jaguatirica.",79,72)],Rota("pegada",false))]};
    }
    private static List<MarcaRastro> Rota(string arte,bool copa)=>[
        new("partida",16,copa?64:79,arte,"passo-1"),new("passo-1",32,copa?50:67,arte,"passo-2"),
        new("passo-2",50,copa?39:72,arte,"passo-3"),new("passo-3",68,copa?35:52,arte,"encontro"),
        new("encontro",83,copa?24:31,arte,""),new("desvio-1",48,copa?78:38,copa?"pegada":"bota","",false),new("desvio-2",70,copa?79:19,copa?"pegada":"bota","",false)];
    public static string? Agir(JornadaJogo j,EstadoJornadaJogo e,string acao,string alvo)
    {
        if(j.Tipo=="pele"){
            if(e.VidaAtual<0||e.VidaAtual>=j.Vidas.Count)return null;var fase=Apresentar(j.Vidas[e.VidaAtual]);
            var atual=fase.Pontos.FirstOrDefault(p=>p.Id==e.PosicaoAnimal);if(atual is null)return null;
            if(acao=="andar-animal"){
                var destino=fase.Pontos.FirstOrDefault(p=>p.Id==alvo);if(destino is null)return null;
                if(!atual.Vizinhos.Contains(alvo))return "Esse trecho não é vizinho. Procure a próxima passagem com os controles de movimento.";
                if(!destino.Permitido){e.Revisoes++;return destino.Aprendizado;}
                e.PosicaoAnimal=alvo;return destino.Acao==""?"Explore o habitat e procure os elementos da sua missão.":$"Você chegou: {destino.Nome}. Use {destino.Acao.ToLowerInvariant()} para interagir.";
            }
            if(acao=="interagir-animal"){
                if(atual.Objetivo=="")return "Aqui é uma passagem. Continue explorando para encontrar alimento, companhia ou abrigo.";
                if(!e.Objetivos.Add("vida-"+fase.Id+"-"+atual.Objetivo))return "Você já realizou esta ação. Continue sua missão neste habitat.";
                return atual.Aprendizado;
            }
            if(acao=="proxima-vida"){
                if(!fase.Pontos.Where(p=>p.Objetivo!="").All(p=>e.Objetivos.Contains("vida-"+fase.Id+"-"+p.Objetivo)))return "Conclua os objetivos deste animal antes de seguir.";
                if(e.VidaAtual+1>=j.Vidas.Count)return "Todas as vivências estão concluídas.";
                e.VidaAtual++;e.PosicaoAnimal="inicio";return "Um novo animal, outra forma de viver. Observe a missão e explore seu habitat.";
            }
            return null;
        }
        if(j.Tipo!="rastros"||e.InvestigacaoAtual<0||e.InvestigacaoAtual>=j.Investigacoes.Count)return null;
        var caso=j.Investigacoes[e.InvestigacaoAtual];
        if(acao=="anotar-vestigio"){
            var pista=caso.Vestigios.FirstOrDefault(p=>p.Id==alvo);if(pista is null)return null;
            if(!e.Objetivos.Add("pista-"+caso.Id+"-"+pista.Id))return "Essa evidência já está no seu caderno. Investigue os outros sinais.";
            return "Anotado: "+pista.Explicacao;
        }
        if(acao=="seguir-vestigio"){
            if(!caso.Vestigios.All(p=>e.Objetivos.Contains("pista-"+caso.Id+"-"+p.Id)))return "Registre as três evidências antes de reconstruir o percurso.";
            var marca=caso.Marcas.FirstOrDefault(m=>m.Id==alvo);if(marca is null)return null;
            var rota=caso.Marcas.Where(m=>m.Correta).ToList();
            if(e.PassoRastro>=rota.Count-1)return "Você já concluiu o percurso desta investigação.";
            if(rota[e.PassoRastro].Proxima!=alvo){e.Revisoes++;return marca.Correta?"Observe a continuidade dos sinais. Há uma marca anterior a investigar antes desta.":"Esse desvio tem marcas diferentes. Compare com as evidências do caderno e retome o percurso.";}
            e.PassoRastro++;
            if(e.PassoRastro==rota.Count-1){e.Objetivos.Add("rastro-"+caso.Id);return "Investigação concluída: "+caso.Nome+"! "+caso.Descoberta;}
            return "O percurso continua. Procure a próxima marca do mesmo tipo.";
        }
        if(acao=="proxima-investigacao"){
            if(!e.Objetivos.Contains("rastro-"+caso.Id))return "Termine de reconstruir o percurso antes de abrir outra investigação.";
            if(e.InvestigacaoAtual+1>=j.Investigacoes.Count)return "Você concluiu todas as investigações.";
            e.InvestigacaoAtual++;e.PassoRastro=0;return "Novos sinais na mata. Use a lupa e registre o que cada evidência revela.";
        }
        return null;
    }
}
