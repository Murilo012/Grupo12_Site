using TCC_Grupo12_III.Models;
using TCC_Grupo12_III.Services;

namespace TCC_Grupo12_III.Data;

public static class HabitosFaunaSeeder
{
    public static void Seed(AppDbContext db)
    {
        // Acréscimo idempotente: não substitui textos editados pela equipe.
        if(!db.Especies.Any(e=>e.NomeCientifico=="Tinamus solitarius"))
        db.Especies.Add(new Especie {
            Nome="Macuco",NomeCientifico="Tinamus solitarius",Categoria="Aves",
            StatusConservacao="Vulnerável em São Paulo",StatusDetalhe="VU — lista paulista do Decreto 63.853/2018. Esta categoria não representa uma avaliação global ou nacional.",
            ConservacaoRegional="Vulnerável (VU), São Paulo — Decreto estadual 63.853/2018.",
            Habitat="Florestas maduras da Mata Atlântica. Sua ocorrência na Cantareira está documentada no inventário de aves de Tonetti e colaboradores (2017).",
            Alimentacao="Frutos, sementes e insetos encontrados no chão da floresta.",
            Caracteristicas="Ave de hábitos principalmente terrestres. Percorre o chão da mata em busca de alimento.",
            Comportamento="Geralmente solitário; pode formar pares na época reprodutiva. É capaz de voar e costuma repousar empoleirado à noite.",
            Ameacas="Caça\nPerda de florestas preservadas",
            ImportanciaEcologica="Participa das relações alimentares da floresta ao consumir frutos, sementes e pequenos invertebrados.",
            AcoesPreservacao="Conserve a mata e sua vegetação nativa. Observe sem capturar, perseguir ou oferecer alimento e respeite as trilhas autorizadas.",
            ImagemUrl="/img/habitos/macuco.jpg",Tags="Mata Atlântica, Cantareira, hábitos terrestres",
            FonteCientifica="Guia de aves da Mata Atlântica Paulista, p. 19: "+TabuleiroHabitosService.Macuco+" | Ocorrência: "+TabuleiroHabitosService.Ocorrencia+" | Conservação estadual: "+TabuleiroHabitosService.ListaSP+" | Foto: miguelpodas, CC BY-SA 4.0 — https://commons.wikimedia.org/wiki/File:Tinamus_solitarius_428575677.jpg — https://creativecommons.org/licenses/by-sa/4.0/"
        });
        if(!db.Especies.Any(e=>e.NomeCientifico=="Callithrix aurita"))db.Especies.Add(new Especie {
            Nome="Sagui-da-serra-escuro",NomeCientifico="Callithrix aurita",Categoria="Mamíferos",
            StatusConservacao="Em perigo em São Paulo",StatusDetalhe="EN — lista paulista do Decreto 63.853/2018. Não representa classificação global ou nacional.",ConservacaoRegional="Em perigo (EN), São Paulo — Decreto 63.853/2018.",
            Habitat="Florestas da Mata Atlântica. Há registro no Parque Estadual da Cantareira no levantamento de mamíferos do Instituto Florestal (AP 149).",
            Alimentacao="Frutos, insetos, gomas e outros recursos vegetais e animais. A dieta não se limita às peças do jogo.",
            Caracteristicas="Pequeno primata da Mata Atlântica, com tufos nas orelhas e cauda longa.",Comportamento="Diurno, desloca-se pela vegetação e vive em grupos sociais.",
            Ameacas="Perda e fragmentação da floresta",ImportanciaEcologica="Integra as relações alimentares da mata, consumindo recursos vegetais e pequenos animais.",AcoesPreservacao="Conserve a vegetação nativa e as conexões entre árvores. Não capture nem ofereça alimento aos saguis.",ImagemUrl="/img/habitos/sagui-grupo.jpg",Tags="Mata Atlântica, Cantareira, primata, arborícola",
            FonteCientifica="Hábitos: "+TabuleiroHabitosService.Sagui+" | ICMBio: "+TabuleiroHabitosService.SaguiICMBio+" | Ocorrência: "+TabuleiroHabitosService.MamiferosCantareira+" | Lista paulista: "+TabuleiroHabitosService.ListaSP+" | Foto: Jack Hynes, CC BY-SA 3.0 — https://commons.wikimedia.org/wiki/File:Buffy-tufted_marmoset_(Callithrix_aurita).jpg — https://creativecommons.org/licenses/by-sa/3.0/"
        });
        if(!db.Especies.Any(e=>e.NomeCientifico=="Spizaetus tyrannus"))db.Especies.Add(new Especie {
            Nome="Gavião-pega-macaco",NomeCientifico="Spizaetus tyrannus",Categoria="Aves",
            StatusConservacao="Quase ameaçado em São Paulo",StatusDetalhe="NT — lista paulista do Decreto 63.853/2018, subespécie Spizaetus tyrannus tyrannus. Quase ameaçado não equivale a ameaçado de extinção.",ConservacaoRegional="Quase ameaçado (NT), São Paulo — Decreto 63.853/2018, subespécie Spizaetus tyrannus tyrannus.",
            Habitat="Florestas, bordas e clareiras. O inventário de Tonetti e colaboradores (2017) registra a espécie no Parque Estadual da Cantareira.",
            Alimentacao="Mamíferos, aves e outros vertebrados, como répteis. Roedores são um exemplo de presa, sem representar a dieta inteira.",
            Caracteristicas="Ave de rapina com penacho e plumagem escura no adulto, com marcas claras nas partes inferiores.",Comportamento="Usa o voo para percorrer a floresta. Pode ser observado solitário ou em pares.",
            Ameacas="Perda de floresta e de presas naturais\nPerseguição e abate",ImportanciaEcologica="Predador que participa das relações alimentares e da regulação de populações de presas.",AcoesPreservacao="Proteja as florestas e observe à distância. Não persiga nem abata aves de rapina.",ImagemUrl="/img/habitos/gaviao.jpg",Tags="Mata Atlântica, Cantareira, ave de rapina",
            FonteCientifica="Hábitos e ameaças: "+TabuleiroHabitosService.Gaviao+" | Biologia: "+TabuleiroHabitosService.HabitosGaviao+" | Ocorrência: "+TabuleiroHabitosService.Ocorrencia+" | Lista paulista: "+TabuleiroHabitosService.ListaSP+" | Foto: Nortondefeis, CC BY-SA 4.0 — https://commons.wikimedia.org/wiki/File:Gavi%C3%A3o-pega-macaco_(Spizaetus_tyrannus).jpg — https://creativecommons.org/licenses/by-sa/4.0/"
        });
        db.SaveChanges();
    }
}
