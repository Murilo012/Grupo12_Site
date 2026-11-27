using TCC_Grupo12_III.Data;
using TCC_Grupo12_III.Models;

namespace TCC_Grupo12_III.Services;

public static class TabuleiroHabitosService
{
    public const string Bugio="https://sib.gob.ar/especies/Alouatta-guariba";
    public const string Cateto="https://animaldiversity.org/accounts/Pecari_tajacu/";
    public const string PlantasCateto="https://azm.ojs.inecol.mx/index.php/azm/article/view/1940";
    public const string Jagua="https://www.gov.br/icmbio/pt-br/assuntos/monitoramento/conteudo/artigos-Monitora/Release11_UsodohabitatpelajaguatiricaLeoparduspardalisnaAmazniabrasileira.pdf";
    public const string Presas="https://cloud.cnpgc.embrapa.br/faunaeflora/mamiferos/jaguatirica-leopardus-pardalis/";
    public const string ListaSP="https://www.al.sp.gov.br/repositorio/legislacao/decreto/2018/decreto-63853-27.11.2018.html";
    public const string Macuco="https://repositorio.cetesb.sp.gov.br/bitstreams/2626ad84-980b-4e69-addd-f3c71a9eb4c8/download";
    public const string Puma="https://www.gov.br/icmbio/pt-br/assuntos/biodiversidade/pan/pan-grandes-felinos/1-ciclo/produtos/2021-pan-grandes-felinos-guia-convivencia-oncas-iguacu.pdf";
    public const string Ocorrencia="https://www.scielo.br/j/zool/a/ZcSNDgqmbYpzDRBcf5jbgVR/?lang=en";
    public const string Sagui="https://agenciabrasilia.df.gov.br/web/zoo/saguis-de-serra-escura";
    public const string SaguiICMBio="https://www.gov.br/icmbio/pt-br/assuntos/biodiversidade/pan/pan-mamiferos-da-mata-atlantica-central/1-ciclo/pan-mamac-livro-1.pdf";
    public const string Gaviao="https://www.ra-bugio.org.br/ver_especie.php?id=2322";
    public const string HabitosGaviao="https://www.santoandre.sp.gov.br/pesquisa/arquivo.asp?file=342654.PDF";
    public const string MamiferosCantareira="https://www.infraestruturameioambiente.sp.gov.br/institutoflorestal/wp-content/uploads/sites/234/2013/10/AP-149.pdf";
    public static readonly string[] EspeciesExclusivas=["Tinamus solitarius","Callithrix aurita","Spizaetus tyrannus"];
    public static readonly string[] Categorias=["alimentacao","locomocao","convivencia"];

    public static JornadaJogo Criar(AppDbContext db)
    {
        var especies=db.Especies.Where(e=>EspeciesExclusivas.Contains(e.NomeCientifico)).ToDictionary(e=>e.NomeCientifico);
        if(EspeciesExclusivas.Any(nome=>!especies.ContainsKey(nome)))return new(){Tipo="habitos",Versao=3};
        var macuco=especies["Tinamus solitarius"];var sagui=especies["Callithrix aurita"];var gaviao=especies["Spizaetus tyrannus"];
        var pecas=new List<PecaHabitos>{
            new("frutos","Frutos","alimentacao",["frutos"],"Frutos ilustram parte da dieta, sem recomendar alimentação de animais silvestres."),
            new("insetos","Insetos","alimentacao",["insetos"],"Gafanhoto como referência visual da categoria de insetos, sem afirmar ocorrência local dessa espécie de inseto."),
            new("roedores","Pequenos animais","alimentacao",["roedor"],"Um roedor ilustra uma das categorias de presa do gavião."),
            new("copas","Pelos galhos","locomocao",["copas"],"Deslocamento pelos galhos das árvores."),
            new("solo","Pelo solo","locomocao",["solo"],"Deslocamento pelo chão da floresta."),
            new("voo","Voando","locomocao",["voo"],"Voo de uma ave da espécie estudada."),
            new("grupo","Em grupo","convivencia",["sagui","sagui-grupo"],"Fotografias de indivíduos da mesma espécie ilustram o conceito de vida em grupo; não constituem o registro de um grupo em uma única cena."),
            new("solitario","Vida solitária","convivencia",["macuco"],"Um macuco representa a categoria de vida predominantemente solitária." )
        };
        var animais=new List<AnimalHabitos>{
            new("macuco",macuco.Id,macuco.Nome,macuco.NomeCientifico,"macuco",Macuco,"Preservar a mata e evitar a caça protege o macuco e os recursos do chão da floresta.",[
                new("alimentacao","Alimentação",["frutos","insetos"],"O macuco procura frutos, sementes e insetos no chão da mata. As fotos representam partes dessa dieta."),
                new("locomocao","Locomoção",["solo","voo"],"O macuco anda principalmente pelo chão da floresta, mas também pode voar. Não é uma ave incapaz de voar."),
                new("convivencia","Convivência",["solitario"],"O macuco costuma ser solitário. Na época reprodutiva, pode formar pares.")]){Conservacao="Vulnerável · SP (2018)"},
            new("sagui",sagui.Id,sagui.Nome,sagui.NomeCientifico,"sagui-grupo",Sagui,"Árvores conectadas mantêm alimento, abrigo e passagens para os grupos de saguis.",[
                new("alimentacao","Alimentação",["frutos","insetos"],"O sagui-da-serra-escuro come frutos e insetos, além de outros recursos. Compartilhar uma peça com o macuco mostra um hábito em comum."),
                new("locomocao","Locomoção",["copas"],"Este sagui utiliza os galhos para se deslocar na mata. Conservar árvores conectadas protege suas passagens."),
                new("convivencia","Convivência",["grupo"],"Saguis-da-serra-escuros vivem em grupos sociais. Preservar a vegetação protege o espaço usado pelo grupo.")]){Conservacao="Em perigo · SP (2018)"},
            new("gaviao",gaviao.Id,gaviao.Nome,gaviao.NomeCientifico,"gaviao",Gaviao,"Conservar a floresta e suas presas naturais ajuda a manter o gavião e as relações alimentares da mata.",[
                new("alimentacao","Alimentação",["roedores"],"O gavião-pega-macaco é predador: captura mamíferos, aves e outros vertebrados. O roedor representa um exemplo de presa."),
                new("locomocao","Locomoção",["voo"],"O gavião usa o voo para percorrer a floresta e procurar presas. As asas e a cauda ajudam nas manobras entre a vegetação."),
                new("convivencia","Convivência",["solitario"],"O gavião-pega-macaco pode viver solitário ou em pares. Vida solitária é uma possibilidade e não significa que ele nunca forme um casal.")]){Conservacao="Quase ameaçado · SP (2018)"}
        };
        var usadas=animais.Select(a=>a.Foto).Concat(pecas.SelectMany(p=>p.Fotos)).ToHashSet();
        return new(){Tipo="habitos",Versao=3,AnimaisHabitos=animais,PecasHabitos=pecas.OrderBy(_=>Random.Shared.Next()).ToList(),FotosHabitos=FotografiasHabitos.Todas.Where(f=>usadas.Contains(f.Id)).ToList()};
    }

    public static string EtapaAtual(JornadaJogo jogo,EstadoJornadaJogo estado) =>
        Categorias.FirstOrDefault(c=>jogo.AnimaisHabitos.Any(a=>a.Necessidades.Any(n=>n.Id==c&&!estado.ConexoesHabitos.ContainsKey(a.Id+"-"+c))))??"";

    public static string? Agir(JornadaJogo jogo,EstadoJornadaJogo estado,string acao,string pecaId,string destino)
    {
        if(acao!="conectar-habito")return null;
        var peca=jogo.PecasHabitos.SingleOrDefault(p=>p.Id==pecaId);
        var alvo=jogo.AnimaisHabitos.SelectMany(a=>a.Necessidades.Select(n=>new{Animal=a,Necessidade=n,Id=a.Id+"-"+n.Id})).SingleOrDefault(a=>a.Id==destino);
        if(peca is null||alvo is null)return null;
        if(estado.ConexoesHabitos.ContainsKey(destino))return "Essa conexão já está salva. "+alvo.Necessidade.Aprendizado;
        if(jogo.Versao>=3&&alvo.Necessidade.Id!=EtapaAtual(jogo,estado)){estado.Revisoes++;return "Complete primeiro a etapa de "+Categoria(EtapaAtual(jogo,estado)).ToLowerInvariant()+" para todos os animais.";}
        if(peca.Categoria!=alvo.Necessidade.Id){estado.Revisoes++;return $"A peça {peca.Nome.ToLowerInvariant()} representa {Categoria(peca.Categoria).ToLowerInvariant()}. Use um espaço dessa categoria no tabuleiro.";}
        if(!alvo.Necessidade.Aceita.Contains(peca.Id)){estado.Revisoes++;return "Vale rever essa conexão. "+alvo.Necessidade.Aprendizado;}
        estado.ConexoesHabitos[destino]=peca.Id;
        estado.Objetivos.Add("habito-"+destino);
        return "Conexão descoberta! "+alvo.Necessidade.Aprendizado;
    }
    public static string Categoria(string id)=>id switch{"alimentacao"=>"Alimentação","locomocao"=>"Locomoção","convivencia"=>"Convivência",_=>"Peças"};
}
