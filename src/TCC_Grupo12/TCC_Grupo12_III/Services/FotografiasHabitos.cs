using System.Text.Json;
using TCC_Grupo12_III.Models;
namespace TCC_Grupo12_III.Services;
// Metadados das fotografias licenciadas, preservados junto à versão da atividade.
public static class FotografiasHabitos
{
    public static readonly IReadOnlyList<FotoHabitos> Todas=JsonSerializer.Deserialize<List<FotoHabitos>>(Dados,new JsonSerializerOptions{PropertyNameCaseInsensitive=true})!;
    private const string Dados="""
[
    {
        "Id":  "bugio",
        "Nome":  "Bugio-ruivo na Cantareira",
        "Imagem":  "/img/habitos/bugio.jpg",
        "Autor":  "Miguelrangeljr",
        "Licenca":  "CC BY-SA 4.0",
        "LicencaUrl":  "https://creativecommons.org/licenses/by-sa/4.0",
        "Fonte":  "https://commons.wikimedia.org/wiki/File:Alouatta_guariba_clamitans_Cantareira.jpg",
        "Descricao":  "Southern brown howler monkey (Alouatta guariba clamitans) in Cantareira  State Park, Brazil.",
        "ObtidaEm":  "2026-11-22",
        "Transformacao":  "Miniatura fornecida pelo Wikimedia Commons; enquadramento visual por CSS."
    },
    {
        "Id":  "cateto",
        "Nome":  "Catetos",
        "Imagem":  "/img/habitos/cateto.jpg",
        "Autor":  "Carlos Delgado",
        "Licenca":  "CC BY-SA 3.0",
        "LicencaUrl":  "https://creativecommons.org/licenses/by-sa/3.0",
        "Fonte":  "https://commons.wikimedia.org/wiki/File:Pecari_tajacu_-_01.jpg",
        "Descricao":  "Two collared peccaries (Pecari tajacu) in the Zoo of Madrid, Spain.",
        "ObtidaEm":  "2026-11-22",
        "Transformacao":  "Miniatura fornecida pelo Wikimedia Commons; enquadramento visual por CSS."
    },
    {
        "Id":  "jagua",
        "Nome":  "Jaguatirica",
        "Imagem":  "/img/habitos/jagua.jpg",
        "Autor":  "Giles Laurent",
        "Licenca":  "CC BY-SA 4.0",
        "LicencaUrl":  "https://creativecommons.org/licenses/by-sa/4.0",
        "Fonte":  "https://commons.wikimedia.org/wiki/File:016_Ocelot_in_Encontro_das_%C3%81guas_State_Park_Photo_by_Giles_Laurent.jpg",
        "Descricao":  "Ocelot in Parque Estadual Encontro das Águas, Brazil",
        "ObtidaEm":  "2026-11-22",
        "Transformacao":  "Miniatura fornecida pelo Wikimedia Commons; enquadramento visual por CSS."
    },
    {
        "Id":  "bugio-grupo",
        "Nome":  "Grupo de bugios",
        "Imagem":  "/img/habitos/bugio-grupo.jpg",
        "Autor":  "Sinara Conessa",
        "Licenca":  "CC BY 2.0",
        "LicencaUrl":  "https://creativecommons.org/licenses/by/2.0",
        "Fonte":  "https://commons.wikimedia.org/wiki/File:Alouatta_guariba_clamitans_Male_and_Females.jpg",
        "Descricao":  "Brown howler monkey (Alouatta guariba clamitans) in Monte Alegre do Sul, São Paulo State, Brazil. Male (brownish color) and female (blackish color).",
        "ObtidaEm":  "2026-11-22",
        "Transformacao":  "Miniatura fornecida pelo Wikimedia Commons; enquadramento visual por CSS."
    },
    {
        "Id":  "folhas",
        "Nome":  "Folhas",
        "Imagem":  "/img/habitos/folhas.jpg",
        "Autor":  "Sridhar Rao",
        "Licenca":  "CC BY-SA 4.0",
        "LicencaUrl":  "https://creativecommons.org/licenses/by-sa/4.0",
        "Fonte":  "https://commons.wikimedia.org/wiki/File:Leaves_of_a_ficus_species.jpg",
        "Descricao":  "Leaves of a ficus species",
        "ObtidaEm":  "2026-11-22",
        "Transformacao":  "Miniatura fornecida pelo Wikimedia Commons; enquadramento visual por CSS."
    },
    {
        "Id":  "frutos",
        "Nome":  "Frutos",
        "Imagem":  "/img/habitos/frutos.jpg",
        "Autor":  "Vinayaraj",
        "Licenca":  "CC BY-SA 3.0",
        "LicencaUrl":  "https://creativecommons.org/licenses/by-sa/3.0",
        "Fonte":  "https://commons.wikimedia.org/wiki/File:Psidium_guajava_fruits.jpg",
        "Descricao":  "Psidium guajava fruits  - പേരക്ക",
        "ObtidaEm":  "2026-11-22",
        "Transformacao":  "Miniatura fornecida pelo Wikimedia Commons; enquadramento visual por CSS."
    },
    {
        "Id":  "roedor",
        "Nome":  "Pequeno roedor",
        "Imagem":  "/img/habitos/roedor.jpg",
        "Autor":  "Photo by Cibele Rodrigues Bonvicino",
        "Licenca":  "CC BY 4.0",
        "LicencaUrl":  "https://creativecommons.org/licenses/by/4.0",
        "Fonte":  "https://commons.wikimedia.org/wiki/File:Akodon_montensis.jpg",
        "Descricao":  "Akodon montensis",
        "ObtidaEm":  "2026-11-22",
        "Transformacao":  "Miniatura fornecida pelo Wikimedia Commons; enquadramento visual por CSS."
    },
    {
        "Id":  "copas",
        "Nome":  "Copas da floresta",
        "Imagem":  "/img/habitos/copas.jpg",
        "Autor":  "Luis Zucchi",
        "Licenca":  "CC BY-SA 4.0",
        "LicencaUrl":  "https://creativecommons.org/licenses/by-sa/4.0",
        "Fonte":  "https://commons.wikimedia.org/wiki/File:Grande_%C3%A1rvore_no_N%C3%BAcleo_da_Pedra_Grande.jpg",
        "Descricao":  "Árvore nativa da região sendo incidido por luz solar",
        "ObtidaEm":  "2026-11-22",
        "Transformacao":  "Miniatura fornecida pelo Wikimedia Commons; enquadramento visual por CSS."
    },
    {
        "Id":  "solo",
        "Nome":  "Chão da floresta",
        "Imagem":  "/img/habitos/solo.jpg",
        "Autor":  "Diogo Rodrigues Gonçalves from São Bernardo do Campo, Brasil",
        "Licenca":  "CC BY 2.0",
        "LicencaUrl":  "https://creativecommons.org/licenses/by/2.0",
        "Fonte":  "https://commons.wikimedia.org/wiki/File:Ch%C3%A3o_de_Folhas_(28134096893).jpg",
        "Descricao":  "Cantareira State Park - Pedra Grande Center and Águas Claras Center",
        "ObtidaEm":  "2026-11-22",
        "Transformacao":  "Miniatura fornecida pelo Wikimedia Commons; enquadramento visual por CSS."
    },
    {
        "Id":  "puma",
        "Nome":  "Onça-parda",
        "Imagem":  "/img/habitos/puma.jpg",
        "Autor":  "Charles J. Sharp",
        "Licenca":  "CC BY-SA 4.0",
        "LicencaUrl":  "https://creativecommons.org/licenses/by-sa/4.0",
        "Fonte":  "https://commons.wikimedia.org/wiki/File:Puma_(Puma_concolor_concolor)_female_Leona_Amarga.jpg",
        "Descricao":  "Puma (Puma concolor concolor) female, Leona Amarga, Torres del Paine, Chile",
        "ObtidaEm":  "2026-11-22",
        "Transformacao":  "Miniatura fornecida pelo Wikimedia Commons; enquadramento visual por CSS."
    },
    {
        "Id":  "macuco",
        "Nome":  "Macuco",
        "Imagem":  "/img/habitos/macuco.jpg",
        "Autor":  "miguelpodas",
        "Licenca":  "CC BY-SA 4.0",
        "LicencaUrl":  "https://creativecommons.org/licenses/by-sa/4.0",
        "Fonte":  "https://commons.wikimedia.org/wiki/File:Tinamus_solitarius_428575677.jpg",
        "Descricao":  "Solitary Tinamou (Tinamus solitarius) in Brazil",
        "ObtidaEm":  "2026-11-22",
        "Transformacao":  "Miniatura fornecida pelo Wikimedia Commons; enquadramento visual por CSS."
    },
    {
        "Id":  "capivara",
        "Nome":  "Capivara",
        "Imagem":  "/img/habitos/capivara.jpg",
        "Autor":  "Clodomiro Esteves Junior",
        "Licenca":  "CC BY-SA 4.0",
        "LicencaUrl":  "https://creativecommons.org/licenses/by-sa/4.0",
        "Fonte":  "https://commons.wikimedia.org/wiki/File:Capivara(Hydrochoerus_hydrochaeris).jpg",
        "Descricao":  "Capybaras (Hydrochoerus hydrochaeris) in the protected area of the Tietê River in São Paulo state, Brazil.",
        "ObtidaEm":  "2026-11-22",
        "Transformacao":  "Miniatura fornecida pelo Wikimedia Commons; enquadramento visual por CSS."
    },
    {
        "Id":  "sagui",
        "Nome":  "Sagui-da-serra-escuro",
        "Imagem":  "/img/habitos/sagui.jpg",
        "Autor":  "Diogo Luiz",
        "Licenca":  "CC BY-SA 4.0",
        "LicencaUrl":  "https://creativecommons.org/licenses/by-sa/4.0",
        "Fonte":  "https://commons.wikimedia.org/wiki/File:Callithrix_aurita_46745021.jpg",
        "Descricao":  "Buffy-tufted-ear Marmoset (Callithrix aurita)",
        "ObtidaEm":  "2026-11-22",
        "Transformacao":  "Miniatura do Wikimedia Commons; enquadramento visual por CSS."
    },
    {
        "Id":  "sagui-grupo",
        "Nome":  "Sagui-da-serra-escuro em Nazaré Paulista (indivíduo)",
        "Imagem":  "/img/habitos/sagui-grupo.jpg",
        "Autor":  "Jack Hynes",
        "Licenca":  "CC BY-SA 3.0",
        "LicencaUrl":  "https://creativecommons.org/licenses/by-sa/3.0",
        "Fonte":  "https://commons.wikimedia.org/wiki/File:Buffy-tufted_marmoset_(Callithrix_aurita).jpg",
        "Descricao":  "Buffy-tufted marmoset (Callithrix aurita) in Nazaré Paulista, Brazil",
        "ObtidaEm":  "2026-11-22",
        "Transformacao":  "Miniatura do Wikimedia Commons; enquadramento visual por CSS."
    },
    {
        "Id":  "gaviao",
        "Nome":  "Gavião-pega-macaco",
        "Imagem":  "/img/habitos/gaviao.jpg",
        "Autor":  "Nortondefeis",
        "Licenca":  "CC BY-SA 4.0",
        "LicencaUrl":  "https://creativecommons.org/licenses/by-sa/4.0",
        "Fonte":  "https://commons.wikimedia.org/wiki/File:Gavi%C3%A3o-pega-macaco_(Spizaetus_tyrannus).jpg",
        "Descricao":  "Gavião-pega-macaco (Spizaetus tyrannus)",
        "ObtidaEm":  "2026-11-22",
        "Transformacao":  "Miniatura do Wikimedia Commons; enquadramento visual por CSS."
    },
    {
        "Id":  "voo",
        "Nome":  "Gavião-pega-macaco em voo",
        "Imagem":  "/img/habitos/voo.jpg",
        "Autor":  "Dominic Sherony",
        "Licenca":  "CC BY-SA 2.0",
        "LicencaUrl":  "https://creativecommons.org/licenses/by-sa/2.0/",
        "Fonte":  "https://commons.wikimedia.org/wiki/File:Black_Hawk-Eagle_(Spizaetus_tyrannus)_(5783753056).jpg",
        "Descricao":  "Black Hawk-Eagle (Spizaetus tyrannus) em voo",
        "ObtidaEm":  "2026-11-22",
        "Transformacao":  "Miniatura do Wikimedia Commons; aproximação por CSS para destacar a ave em voo."
    },
    {
        "Id":  "insetos",
        "Nome":  "Gafanhoto como referência de inseto",
        "Imagem":  "/img/habitos/insetos.jpg",
        "Autor":  "Alvesgaspar",
        "Licenca":  "CC BY 2.5",
        "LicencaUrl":  "https://creativecommons.org/licenses/by/2.5",
        "Fonte":  "https://commons.wikimedia.org/wiki/File:Acrididae_grasshopper-2.jpg",
        "Descricao":  "Grassopper of Acrididae family: Anacridium aegyptium",
        "ObtidaEm":  "2026-11-22",
        "Transformacao":  "Miniatura do Wikimedia Commons; enquadramento visual por CSS."
    }
]
""";
}
