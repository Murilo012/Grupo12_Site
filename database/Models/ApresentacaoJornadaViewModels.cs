namespace TCC_Grupo12_III.Models;

public record ProgressoJornadaViewModel(bool Autenticado, bool Administrador, IReadOnlySet<int> Concluidos, IReadOnlySet<int> EmAndamento);

public record AcessoMapaViewModel(bool Autenticado, bool Administrador, int Concluidos)
{
    public bool Liberado => Autenticado && (Administrador || Concluidos == 3);
    public string Estado => !Autenticado ? "Conheça o mapa" : Administrador ? "Acesso administrativo" : Liberado ? "Mapa desbloqueado" : $"{Concluidos} de 3 desafios concluídos";
    public string Acao => Liberado ? "Abrir mapa" : "Ver como desbloquear";
}

public record GuardiaoAvatarViewModel(int Etapa, bool Compacto = false)
{
    public string Titulo=>Etapa switch {>=3=>"Guardião da Cantareira",2=>"Explorador da Cantareira",1=>"Observador da fauna",_=>"Visitante"};
    public static int EtapaAtual(IReadOnlySet<int> concluidos)=>!concluidos.Contains(1)?0:!concluidos.Contains(2)?1:!concluidos.Contains(3)?2:3;
}
