using System.ComponentModel.DataAnnotations.Schema;

namespace TCC_Grupo12_III.Models;

// Snapshots versionados nos campos JSON existentes; nenhum dado histórico é substituído.
public class JornadaJogo
{
    public int Versao { get; set; } = 1;
    public string Tipo { get; set; } = "";
    public List<CartaFauna> Cartas { get; set; } = [];
    public List<int> OrdemNomes { get; set; } = [];
    public List<MissaoAmbiental> Missoes { get; set; } = [];
    public List<CasoResgate> Resgates { get; set; } = [];
    public List<string> OrdemResiduos { get; set; } = [];
    public List<OpcaoResgate> EscolhasIncendio { get; set; } = [];
    public List<EstacaoFauna> Estacoes { get; set; } = [];
    public List<CenaFotografica> Cenas { get; set; } = [];
    public List<TabuleiroFauna> Tabuleiros { get; set; } = [];
    public List<VidaAnimal> Vidas { get; set; } = [];
    public List<CasoRastros> Investigacoes { get; set; } = [];
    public List<AnimalHabitos> AnimaisHabitos { get; set; } = [];
    public List<PecaHabitos> PecasHabitos { get; set; } = [];
    public List<FotoHabitos> FotosHabitos { get; set; } = [];
}
public record EstacaoFauna(string Id,int EspecieId,string Nome,string Cientifico,string Ilustracao,int Periodo,int Altura,
    string Habitat,string Caracteristicas,string Comportamento,string Fonte,bool EmGrupo);
public record AjusteObservacao(int Periodo,int Altura,int Distancia);
public record OpcaoResgate(string Id, string Texto, string Ilustracao = "");
public record CasoResgate(string Id, int EspecieId, string Nome, string Cientifico, string Pergunta,
    List<OpcaoResgate> Opcoes, string Correta, string Explicacao, string Fonte, string Grupo = "ave", string Dica = "");
public record MaterialReciclavel(string Id, string Nome, string Material, string Cor);

public record CartaFauna(int Id, string Nome, string NomeCientifico, string Categoria,
    string Imagem, string Habitat, string Alimentacao, string Caracteristicas, string Importancia, string Fonte);
public record MissaoAmbiental(string Id, string Titulo, string Objetivo, string Aprendizado, string Fonte);
public record EventoJogo(DateTime Quando, string Acao, string Alvo, bool Avancou, string Mensagem);

public class EstadoJornadaJogo
{
    public int VidaAtual { get; set; }
    public string PosicaoAnimal { get; set; } = "inicio";
    public int InvestigacaoAtual { get; set; }
    public int PassoRastro { get; set; }
    public bool Pausada { get; set; }
    public int CenaAtual { get; set; }
    public int TabuleiroAtual { get; set; }
    public List<int> Rotacoes { get; set; } = [];
    public HashSet<int> TrilhaConectada { get; set; } = [];
    public bool EncerradaNaAtualizacao { get; set; }
    public int EstacaoAtual { get; set; }
    public bool ObservacaoConfirmada { get; set; }
    public int PeriodoObservacao { get; set; }
    public int AlturaObservacao { get; set; } = 1;
    public int DistanciaObservacao { get; set; } = 1;
    public int ResgateAtual { get; set; }
    public string SituacaoResgate { get; set; } = "observando";
    public bool ResgatesConcluidos { get; set; }
    public bool AmeacaEncontrada { get; set; }
    public string SituacaoIncendio { get; set; } = "escolha";
    public string EscolhaIncendio { get; set; } = "";
    public int ErrosIncendio { get; set; }
    public int Revisao { get; set; }
    public string Etapa { get; set; } = "estudo";
    public HashSet<int> Estudadas { get; set; } = [];
    public HashSet<int> Associadas { get; set; } = [];
    public int? Selecionada { get; set; }
    public int? CartaAberta { get; set; }
    public string Ferramenta { get; set; } = "observar";
    public string? Carregando { get; set; }
    public HashSet<string> Objetivos { get; set; } = [];
    public Dictionary<string,string> ConexoesHabitos { get; set; } = [];
    public int Interacoes { get; set; }
    public int Revisoes { get; set; }
    public List<EventoJogo> Diario { get; set; } = [];
}

public record JornadaJogoViewModel(JornadaTentativa Tentativa, JornadaJogo Jogo, EstadoJornadaJogo Estado);
public record PassoMissao(int Etapa, string Titulo, string Instrucao, string Item, string NomeItem, string Destino, string Ferramenta);
