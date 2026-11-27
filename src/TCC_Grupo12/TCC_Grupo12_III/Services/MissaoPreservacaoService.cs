using TCC_Grupo12_III.Data;
using TCC_Grupo12_III.Models;

namespace TCC_Grupo12_III.Services;

public static class MissaoPreservacaoService
{
    public const string Coleta="https://conama.mma.gov.br/images/conteudo/LivroConama.pdf";
    public const string Protecao="https://www.gov.br/pt-br/servicos/apresentar-denuncia-ambiental";
    public const string Fogo="https://www.gov.br/ibama/pt-br/hotsites/amazoniasemincendios/orientacoes";
    public static readonly MaterialReciclavel[] Materiais=[new("papel","Folha de papel","Papel","Azul"),new("garrafa","Garrafa plástica","Plástico","Vermelho"),new("vidro","Frasco de vidro","Vidro","Verde"),new("lata","Lata de alumínio","Metal","Amarelo")];
    public static List<string> EmbaralharResiduos()
    {
        var original=Materiais.Select(m=>m.Id).ToArray();var ordem=original.ToArray();
        do {Random.Shared.Shuffle(ordem.AsSpan());}while(ordem.Where((id,i)=>id==original[i]).Any());
        return ordem.ToList();
    }
    public static JornadaJogo Criar(AppDbContext db)
    {
        var casos=new List<CasoResgate>();
        var saira=db.Especies.FirstOrDefault(e=>e.NomeCientifico=="Tangara seledon");
        if(saira is not null)casos.Add(new("saira",saira.Id,saira.Nome,saira.NomeCientifico,
            "Onde a saíra encontra seu habitat?",
            [new("mata","Mata preservada","mata"),new("asfalto","Só asfalto","asfalto"),new("areia","Dunas sem mata","areia"),new("gaiola","Gaiola","gaiola")],"mata",
            "A saíra vive na Mata Atlântica. Preservar a vegetação protege seu habitat.","https://paginasdabio.ufpr.br/saira-sete-cores/","ave",$"Habitat: {saira.Habitat}"));
        var papagaio=db.Especies.FirstOrDefault(e=>e.NomeCientifico=="Amazona vinacea");
        if(papagaio is not null)casos.Add(new("papagaio",papagaio.Id,papagaio.Nome,papagaio.NomeCientifico,
            "O que faz parte da alimentação do papagaio?",
            [new("frutos","Frutos e sementes","frutos-sementes"),new("peixes","Peixes","peixes"),new("doces","Doces","doces"),new("carne","Carne","carne")],"frutos",
            "Frutos e sementes fazem parte de sua dieta. Na visita, observe sem oferecer comida.","https://protecaoanimal.curitiba.pr.gov.br/animais-silvestres-curitiba/vertebrados/aves/papagaio-peito-roxo","ave",$"Alimentação: {papagaio.Alimentacao}"));
        var bugio=db.Especies.FirstOrDefault(e=>e.NomeCientifico.StartsWith("Alouatta guariba"));
        if(bugio is not null)casos.Add(new("bugio",bugio.Id,bugio.Nome,bugio.NomeCientifico,
            "Qual é a refeição do bugio na floresta?",
            [new("folhas","Folhas e frutos","folhas-frutos"),new("peixes","Peixes","peixes"),new("carne","Carne","carne"),new("doces","Doces","doces")],"folhas",
            "O bugio se alimenta principalmente de folhas, brotos e frutos. As árvores oferecem alimento e abrigo.","https://protecaoanimal.curitiba.pr.gov.br/animais-silvestres-curitiba/vertebrados/mamiferos/bugio-ruivo","mamifero",$"Folívoro e frugívoro. {bugio.Alimentacao}"));
        var cateto=db.Especies.FirstOrDefault(e=>e.NomeCientifico=="Pecari tajacu");
        if(cateto is not null)casos.Add(new("cateto",cateto.Id,cateto.Nome,cateto.NomeCientifico,
            "Qual marca ajuda a reconhecer o cateto?",
            [new("colar","Colar claro","colar"),new("pintas","Pintas escuras","pintas"),new("listras","Listras pelo corpo","listras"),new("chifres","Chifres","chifres")],"colar",
            "O cateto tem uma faixa clara no pescoço, parecida com um colar. Observe essa marca no desenho.","https://zoo.df.gov.br/cateto","mamifero","Procure uma faixa clara que passa pelo peito e pelos ombros."));
        // Perguntas de temas distintos, fundamentadas nas fichas usadas pelo Detetive.
        casos=casos.Select(c=>{
            var especie=db.Especies.Single(s=>s.Id==c.EspecieId);
            return c.Id switch {
                "saira"=>c with {Pergunta="A saíra está em perigo de captura. Segundo sua carta, em qual ambiente ela vive?",Correta="bordas",
                    Opcoes=[new("bordas","Bordas de floresta e mata secundária","mata-borda"),new("copas","Interior de floresta densa, nas copas","mata-copa"),new("solo","Solo da floresta, perto da água","mata-solo"),new("campo","Campos abertos com pouca vegetação","campo")],Explicacao=especie.Habitat,Dica="Revise o habitat da saíra nas cartas do Detetive."},
                "bugio"=>c with {Pergunta="O bugio está ameaçado de captura. Qual característica sua carta destaca?",Correta="voz",
                    Opcoes=[new("voz","Vocalização potente ouvida à distância","som-forte"),new("assobio","Canto assobiado e melodioso","som-assobio"),new("estalos","Estalos curtos e discretos","som-curto"),new("metalico","Canto de som metálico","som-metalico")],Explicacao=especie.Caracteristicas,Dica="Relembre as características do bugio no Detetive."},
                "cateto"=>c with {Pergunta="O cateto corre risco de captura. Qual hábito aparece em sua carta?",Correta="grupo",
                    Opcoes=[new("grupo","Viver em grupos familiares","grupo"),new("sozinho","Viver e buscar alimento sozinho","sozinho"),new("casal","Viver apenas em casais","casal"),new("aves","Acompanhar bandos de aves","bando-aves")],Explicacao=especie.Caracteristicas,Dica="Relembre como o cateto vive, segundo a ficha educativa."},
                _=>c with {Pergunta="O papagaio está em perigo. Qual alimentação sua carta descreve?",Correta="frutos",
                    Opcoes=[new("insetos","Pequenos frutos e insetos","frutos-insetos"),new("frutos","Frutos, sementes e pinhões","frutos-sementes"),new("folhas","Folhas, brotos e frutos","folhas-frutos"),new("raizes","Raízes, frutos e invertebrados","raizes-frutos")],Explicacao=especie.Alimentacao,Dica="Revise a alimentação do papagaio no Detetive."}
            };
        }).ToList();
        foreach(var c in casos){var shuffled=c.Opcoes.OrderBy(_=>Random.Shared.Next()).ToList();c.Opcoes.Clear();c.Opcoes.AddRange(shuffled);}
        var escolhas=new List<OpcaoResgate>{new("extintor","Entrar com extintor","acao-extintor"),new("agua","Levar água sozinho","acao-agua"),new("filmar","Ficar filmando","acao-filmar"),new("avisar","Afastar e avisar","acao-avisar")}.OrderBy(_=>Random.Shared.Next()).ToList();
        return new(){Versao=7,Tipo="missao",Resgates=SelecionarResgates(casos),OrdemResiduos=EmbaralharResiduos(),EscolhasIncendio=escolhas,Missoes=[
            new("reciclagem","Coleta seletiva","Leve cada material ao coletor correspondente.","Papel no azul, plástico no vermelho, vidro no verde e metal no amarelo. Na vida real, siga a coleta local, leve seus resíduos de volta e não manuseie vidro quebrado.",Coleta),
            new("resgate","Fauna em liberdade","O animal está em perigo. Conheça a espécie e peça ajuda.","Aves e mamíferos pertencem à natureza. Na vida real, não confronte pessoas nem abra armadilhas: avise um responsável e os órgãos competentes.",Protecao),
            new("incendio","Floresta protegida","Reconheça o risco, busque segurança e chame a brigada.","O fogo destrói habitats. Mantenha distância do fogo e da fumaça, procure segurança e avise a equipe. No Brasil, o telefone dos Bombeiros é 193. O combate mostrado na cena cabe à brigada capacitada.",Fogo)]};
    }
    public static List<CasoResgate> SelecionarResgates(List<CasoResgate> casos)
    {
        var aves=casos.Where(c=>c.Grupo=="ave").OrderBy(_=>Random.Shared.Next()).ToList();
        var mamiferos=casos.Where(c=>c.Grupo=="mamifero").OrderBy(_=>Random.Shared.Next()).ToList();
        var resultado=new List<CasoResgate>();var ave=Random.Shared.Next(2)==0;
        while(resultado.Count<3&&(aves.Count>0||mamiferos.Count>0)){
            var grupo=ave?aves:mamiferos;if(grupo.Count==0)grupo=ave?mamiferos:aves;
            resultado.Add(grupo[0]);grupo.RemoveAt(0);ave=!ave;
        }
        return resultado;
    }
    public static PassoMissao Passo(JornadaJogo j,EstadoJornadaJogo e)
    {
        if(!JornadaJogosService.MissaoConcluida("reciclagem",e))return new(1,"Um lugar para cada material","Arraste os quatro resíduos até os coletores de reciclagem. Escolha pelo material, pelo nome e pela cor.","","","","recolher");
        if(j.Versao>=5&&!e.ResgatesConcluidos)return e.SituacaoResgate switch{
            "correta"=>new(2,"Acertou! Agora peça ajuda.","Toque em chamar a proteção ambiental.","","","","observar"),
            "liberta"=>new(2,"Você venceu este resgate!","Animal protegido. Continue quando quiser.","","","","observar"),
            "capturada"=>new(2,"Vamos mudar esse final?","Veja a pista e tente outra vez.","","","","observar"),
            _=>new(2,j.Versao>=7?"Animal em perigo!":e.AmeacaEncontrada?"Conhecer para proteger":"Encontre a ameaça",j.Versao>=7?"Um capturador ameaça este animal. Use o que aprendeu no Detetive para ajudá-lo.":e.AmeacaEncontrada?"Escolha a imagem que responde à pergunta.":"Alguém está tentando capturar um animal. Encontre essa pessoa no cenário.","","","","observar")};
        if(!e.ResgatesConcluidos)return e.SituacaoResgate=="correta"
            ?new(2,"Resposta correta! Agora proteja a ave.","Arraste o rádio até o posto para acionar a equipe. A sua ação muda o final desta história.","radio","Rádio do parque","apoio-resgate","radio")
            :new(2,e.SituacaoResgate=="liberta"?"Você venceu: ave protegida!":"Conhecer para proteger",e.SituacaoResgate=="liberta"?"Resgate concluído. Veja a ave em liberdade e continue quando quiser.":"Observe a ave e responda à pergunta dentro do cenário.","","","","observar");
        if(j.Versao>=5&&!e.Objetivos.Contains("incendio-risco"))return new(3,e.SituacaoIncendio=="consequencia"?"Essa escolha trouxe risco":"Você avistou fogo!",e.SituacaoIncendio=="consequencia"?"Observe o que mudou e tente outra ação.":"Você é visitante, sem treinamento de combate. Escolha uma ação pelas imagens.","","","","observar");
        if(j.Versao>=4&&!e.Objetivos.Contains("incendio-risco"))return new(3,"Você foi o primeiro a ver o incêndio",e.SituacaoIncendio=="consequencia"?"Veja a consequência da escolha, leia a explicação e reveja sua decisão.":"Você é visitante e não tem treinamento de combate. Escolha o que fazer ao ver fogo na vegetação.","","","","observar");
        if(!e.Objetivos.Contains("incendio-risco"))return new(3,"Um sinal de perigo","Arraste o alerta até a fumaça para identificar o risco à distância.","alerta","Alerta de incêndio","foco","observar");
        if(j.Versao>=5&&!e.Objetivos.Contains("incendio-seguranca"))return new(3,"Boa decisão! Afaste-se.","Toque no ponto seguro para levar o visitante até lá.","","","seguro","observar");
        if(j.Versao>=5&&!e.Objetivos.Contains("incendio-equipe"))return new(3,"Em segurança, peça ajuda.","Acione o 193. A brigada assume o combate.","","","brigada","observar");
        if(!e.Objetivos.Contains("incendio-seguranca"))return new(3,"Primeiro, fique em segurança","Leve o visitante até o ponto seguro, longe do fogo e da fumaça.","visitante","Visitante","seguro","sinalizar");
        if(!e.Objetivos.Contains("incendio-equipe"))return new(3,"A brigada entra em ação","Do ponto seguro, arraste o rádio até o posto. A equipe capacitada assume o combate.","radio","Rádio da equipe","brigada","radio");
        return new(4,"A floresta respira de novo!","Resíduos separados, aves protegidas e brigada no local. Sua missão foi concluída.","","","","observar");
    }
    public static string? Agir(JornadaJogo j,EstadoJornadaJogo e,string acao,string alvo,string destino)
    {
        var passo=Passo(j,e);
        if(j.Versao>=6&&passo.Etapa==2&&e.SituacaoResgate=="correta"&&acao=="proteger-resgate"&&alvo!="190")return "Para uma captura ilegal em andamento em São Paulo, acione 190 (Polícia Militar). Tente novamente no discador.";
        if(j.Versao>=6&&passo.Etapa==3&&e.Objetivos.Contains("incendio-seguranca")&&acao=="ligar-emergencia"){
            if(alvo!="193")return "Incêndio na vegetação: o serviço adequado é o Corpo de Bombeiros, 193. Tente novamente.";
            acao="interagir";alvo="brigada";
        }else if(j.Versao>=6&&passo.Etapa==3&&acao=="interagir"&&alvo=="brigada")return null;
        if(passo.Etapa==1){
            if(acao=="interagir"&&Materiais.Any(m=>m.Id==alvo)){if(e.Objetivos.Contains("reciclagem-"+alvo))return "Este material já foi separado.";e.Carregando=alvo;return "Material selecionado. Agora escolha o coletor correspondente.";}
            if(acao=="interagir"&&alvo.StartsWith("coletor-")){destino=alvo;alvo=e.Carregando??"";acao="mover";if(alvo=="")return "Selecione um resíduo primeiro.";}
            if(acao!="mover")return null;
            var material=Materiais.FirstOrDefault(m=>m.Id==alvo);var coletor=Materiais.FirstOrDefault(m=>"coletor-"+m.Id==destino);
            if(material is null||coletor is null)return null;
            if(e.Objetivos.Contains("reciclagem-"+alvo))return "Este material já chegou ao coletor correto.";
            if(material.Id!=coletor.Id){e.Revisoes++;return j.Versao>=5?$"Tente de novo: {material.Nome.ToLowerInvariant()} vai no coletor de {material.Material} ({material.Cor}).":$"Vamos tentar de novo: {material.Nome.ToLowerInvariant()} pertence a {material.Material}. Escolha o coletor identificado como {material.Material} ({material.Cor}). Separar os materiais facilita a reciclagem.";}
            e.Objetivos.Add("reciclagem-"+alvo);e.Carregando=null;
            if(j.Versao>=5)return JornadaJogosService.MissaoConcluida("reciclagem",e)?"✓ Coleta concluída! Vamos proteger a fauna.":$"✓ {material.Material} no coletor {material.Cor.ToLowerInvariant()}. Muito bem!";
            return $"Você separou {material.Nome.ToLowerInvariant()}! Destino: {material.Material} · {material.Cor}. Na visita real, siga a coleta local e nunca manuseie vidro quebrado.";
        }
        if(passo.Etapa==2){
            if(e.ResgateAtual<0||e.ResgateAtual>=j.Resgates.Count)return null;
            var caso=j.Resgates[e.ResgateAtual];
            if(j.Versao>=5){
                if(destino!=caso.Id)return "Confira o animal desta rodada.";
                if(j.Versao<7&&acao=="encontrar-ameaca"&&e.SituacaoResgate=="observando"&&!e.AmeacaEncontrada){e.AmeacaEncontrada=true;return "Ameaça encontrada! Agora ajude a proteger o animal.";}
                if(j.Versao<7&&!e.AmeacaEncontrada)return null;
            }
            if(j.Versao>=4&&e.SituacaoResgate=="correta"&&((j.Versao==4&&acao=="mover"&&alvo=="radio"&&destino=="apoio-resgate")||(acao=="proteger-resgate"&&destino==caso.Id))){
                e.SituacaoResgate="liberta";e.Objetivos.Add("resgate-"+caso.Id);
                if(j.Versao>=5)return $"RESGATE CONCLUÍDO! {caso.Nome} em liberdade. Você chamou a proteção ambiental!";
                return $"RESGATE CONCLUÍDO! Você acertou e acionou a equipe pelo rádio. {caso.Nome} venceu esta rodada e está em liberdade!";
            }
            if(destino!=caso.Id)return "A cena já mudou. Confira a ave atual antes de responder.";
            if(acao=="responder-resgate"){
                if(e.SituacaoResgate!="observando")return "Confira o resultado da rodada antes de continuar ou tentar novamente.";
                if(caso.Opcoes.All(o=>o.Id!=alvo))return null;
                if(alvo!=caso.Correta){e.SituacaoResgate="capturada";e.Revisoes++;return j.Versao>=5?"Resposta incorreta. O animal foi capturado nesta história. Você pode tentar novamente.":$"O traficante capturou a ave nesta rodada. {caso.Explicacao} A história pode mudar: revise a pista e tente novamente.";}
                if(j.Versao>=5){e.SituacaoResgate="correta";return "RESPOSTA CORRETA! Chame a proteção ambiental para concluir o resgate.";}
                if(j.Versao>=4){e.SituacaoResgate="correta";return $"RESPOSTA CORRETA! {caso.Explicacao} Agora use o rádio no posto para solicitar a proteção da ave.";}
                e.SituacaoResgate="liberta";e.Objetivos.Add("resgate-"+caso.Id);
                return $"Você acertou! {caso.Explicacao} A equipe chegou, impediu o tráfico e a ave voltou à floresta nesta simulação.";
            }
            if(acao=="repetir-resgate"&&e.SituacaoResgate=="capturada"){e.SituacaoResgate="observando";return j.Versao>=5?"Nova chance. Use a pista e escolha uma imagem.":"Nova chance! A ave voltou ao ponto de observação. Use o que aprendeu para ajudar a protegê-la.";}
            if(acao=="continuar-resgate"&&e.SituacaoResgate=="liberta"){
                e.ResgateAtual++;e.SituacaoResgate="observando";e.AmeacaEncontrada=false;e.ResgatesConcluidos=e.ResgateAtual==j.Resgates.Count;
                if(j.Versao>=5)return e.ResgatesConcluidos?"Fauna protegida! Siga para a última etapa.":j.Versao>=7?"Outro animal está em perigo. Conheça a espécie e ajude a protegê-la.":"Um novo animal apareceu. Encontre a ameaça!";
                return e.ResgatesConcluidos?"As aves foram protegidas. Siga para a última missão: um risco de incêndio na floresta.":"Uma nova ave precisa de ajuda. Observe suas características e mude o rumo desta história.";
            }
            return null;
        }
        if(passo.Etapa!=3)return null;
        if(j.Versao>=4&&!e.Objetivos.Contains("incendio-risco")){
            if(acao=="rever-incendio"&&e.SituacaoIncendio=="consequencia"){e.SituacaoIncendio="escolha";return j.Versao>=5?"Nova chance. Escolha uma ação segura.":"Você pode rever a decisão. O cenário foi retomado antes da escolha; procure segurança e peça ajuda sem se aproximar do fogo.";}
            if(acao!="decidir-incendio"||e.SituacaoIncendio!="escolha"||j.EscolhasIncendio.All(o=>o.Id!=alvo))return null;
            if(alvo!="avisar"){e.SituacaoIncendio="consequencia";e.EscolhaIncendio=alvo;e.ErrosIncendio++;e.Revisoes++;return j.Versao>=5?ConsequenciaCurta(alvo):ConsequenciaIncendio(alvo);}
            e.SituacaoIncendio="seguranca";e.EscolhaIncendio="avisar";e.Objetivos.Add("incendio-risco");
            return j.Versao>=5?"ESCOLHA CORRETA! Vá ao ponto seguro e acione o 193.":"ESCOLHA CORRETA! Sua prioridade é afastar-se e pedir ajuda. Agora leve o visitante até o ponto seguro e acione a brigada pelo rádio.";
        }
        if(j.Versao>=5&&acao=="interagir"&&alvo==passo.Destino){
            var seguro=alvo=="seguro";e.Objetivos.Add(seguro?"incendio-seguranca":"incendio-equipe");
            return seguro?"Visitante em segurança! Agora ligue 193.":"193 acionado no jogo. A brigada chegou: floresta protegida!";
        }
        if(j.Versao>=5)return null;
        if(acao=="interagir"){destino=alvo;alvo=passo.Item;acao="mover";}
        if(acao!="mover"||alvo!=passo.Item||destino!=passo.Destino)return null;
        var objetivo=destino switch{"foco"=>"incendio-risco","seguro"=>"incendio-seguranca","brigada"=>"incendio-equipe",_=>""};if(objetivo=="")return null;
        e.Objetivos.Add(objetivo);
        return objetivo switch{
            "incendio-risco"=>"Fumaça na vegetação é um sinal de perigo. Não se aproxime para investigar ou apagar o fogo. Leve o visitante para um ponto seguro.",
            "incendio-seguranca"=>"Visitante em segurança! Agora avise a equipe. Na vida real, mantenha distância do fogo e da fumaça e siga as orientações dos responsáveis.",
            _=>"A brigada chegou e controla o foco na simulação! O visitante permanece protegido. Em uma emergência real no Brasil, ligue 193 de um local seguro; o combate cabe a profissionais capacitados."
        };
    }
    public static string ConsequenciaCurta(string escolha)=>escolha switch{
        "extintor"=>"Escolha inadequada. Calor e fumaça cercaram o visitante. O aviso atrasou e mais vegetação queimou.",
        "agua"=>"Escolha inadequada. Aproximar-se sozinho foi perigoso. Sem ajuda a tempo, o fogo avançou pela vegetação.",
        _=>"Escolha inadequada. Enquanto o visitante filmava, o socorro atrasou. A fumaça se espalhou e os animais fugiram."
    };
    public static string ConsequenciaIncendio(string escolha)=>escolha switch{
        "extintor"=>"ESCOLHA INADEQUADA. Entrar na vegetação sem treinamento expõe o visitante ao fogo e atrasa o pedido de socorro. Na simulação, o fogo avança e mais vegetação é atingida durante esse atraso. Um extintor não torna seguro enfrentar um incêndio florestal sozinho.",
        "agua"=>"ESCOLHA INADEQUADA. Aproximar-se das chamas para levar água sozinho coloca o visitante perto do calor e da fumaça e adia o pedido de ajuda. Enquanto o aviso é adiado, o fogo alcança mais vegetação nesta simulação. Afaste-se e acione o 193 de um local seguro, sem tentar enfrentar o incêndio sozinho.",
        _=>"ESCOLHA INADEQUADA. Ficar perto filmando mantém o visitante exposto à fumaça e adia o aviso. Na simulação, mais habitat é atingido enquanto a equipe não é acionada. Afaste-se e comunique a emergência de um lugar seguro."
    };
}
