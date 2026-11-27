using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TCC_Grupo12_III.Data;
using TCC_Grupo12_III.Models;
using TCC_Grupo12_III.Services;
namespace TCC_Grupo12_III.Controllers;
public class JornadaController(AppDbContext db,JornadaService jornada,JornadaJogosService jogos):Controller {
 public IActionResult Index(bool bloqueado=false) {ViewBag.Bloqueado=bloqueado;return View(jornada.Historico(User));}
 [HttpGet("/Mapa")]
 public IActionResult Mapa() {
  if(jornada.MapaLiberado(User))return RedirectToAction("Index","Avistamentos");
  return View(jornada.Historico(User));
 }
 [Authorize] public IActionResult Progresso() => View(jornada.Historico(User));
 [Authorize] public IActionResult Escolher() {
  if(!jornada.PodeIniciar(User,2)){TempData["Aviso"]="Conclua o Detetive da Fauna para explorar o segundo desafio.";return RedirectToAction(nameof(Index));}
  return Redirect(Url.Action(nameof(Index))+"#desafio-2");
 }
 [Authorize,HttpPost,ValidateAntiForgeryToken]
 public IActionResult Iniciar(int desafio,bool atualizar=false,string modo="") {
  if(!jornada.PodeIniciar(User,desafio)){TempData["Aviso"]="Conclua a etapa anterior para continuar na jornada.";return RedirectToAction(nameof(Index));}
  if(desafio==2&&modo=="")modo="habitos";
  if(desafio==2&&modo is not ("habitos" or "pele" or "fotografia" or "caminhos"))return BadRequest();
  // Versões substituídas só podem retomar um registro existente do próprio usuário.
  if(desafio==2&&modo is "pele" or "fotografia" or "caminhos"){
   var dono=jornada.UsuarioId(User);
   if(!db.JornadaTentativas.Where(t=>t.UsuarioId==dono&&t.Desafio==2).AsEnumerable().Any(t=>(t.ConcluidaEm==null||t.Pausada)&&t.Jogo?.Tipo==modo))return BadRequest();
  }
  if(desafio==2)return IniciarGuardiao(modo,atualizar);
  var uid=jornada.UsuarioId(User);
  var tentativa=db.JornadaTentativas.Where(t=>t.UsuarioId==uid&&t.Desafio==desafio&&t.ConcluidaEm==null).AsEnumerable().FirstOrDefault(t=>desafio!=2||t.Jogo?.Tipo==modo);
  var missaoAnterior=desafio==3 && tentativa?.Jogo is {Versao:<7};
  if(tentativa!=null && !(atualizar&&missaoAnterior) && (tentativa.Jogo is not null || desafio==2 || !atualizar))return RedirectToAction(nameof(Jogar),new{id=tentativa.Id});
  if(desafio is 1 or 2 or 3) {
   var jogo=jogos.Criar(desafio,modo);
   if(desafio==3&&jogo.Resgates.Count==0){TempData["Aviso"]="A equipe precisa revisar o cadastro das aves antes de iniciar a nova missão.";return RedirectToAction(nameof(Index));}
   if(desafio==1 && jogo.Cartas.Count<2){TempData["Aviso"]="As cartas precisam de pelo menos duas espécies com fotografias locais. A equipe está preparando o acervo.";return RedirectToAction(nameof(Index));}
   if(desafio==2&&JornadaJogosService.Total(jogo)==0){TempData["Aviso"]="A equipe está revisando as fichas desta expedição.";return RedirectToAction(nameof(Index));}
   using var transaction=db.Database.BeginTransaction();
   if(tentativa!=null){
    // O estudante confirma a transição. Respostas e questões anteriores são preservadas.
    if(tentativa.Jogo is not null){var anterior=tentativa.EstadoJogo;anterior.EncerradaNaAtualizacao=true;tentativa.RespostasJson=JsonSerializer.Serialize(anterior);}
    else tentativa.RespostasJson=JsonSerializer.Serialize(new{Respostas=tentativa.Respostas,EncerradaNaAtualizacao=true});
    tentativa.ConcluidaEm=DateTime.UtcNow;tentativa.Aprovada=false;db.SaveChanges();
   }
   tentativa=new JornadaTentativa{UsuarioId=uid,Desafio=desafio,Total=JornadaJogosService.Total(jogo),QuestoesJson=JsonSerializer.Serialize(jogo),RespostasJson=JsonSerializer.Serialize(new EstadoJornadaJogo())};
   db.JornadaTentativas.Add(tentativa);db.SaveChanges();transaction.Commit();
   return RedirectToAction(nameof(Jogar),new{id=tentativa.Id});
  }
  var questoes=db.JornadaPerguntas.AsNoTracking().Where(p=>p.Desafio==desafio&&p.Ativa).OrderBy(p=>p.Id).ToList();
  if(questoes.Count==0){TempData["Aviso"]="Este desafio está em revisão. Explore as fichas enquanto o conteúdo é preparado.";return RedirectToAction(nameof(Index));}
  // Snapshots preservam a avaliação mesmo se um administrador editar perguntas.
  tentativa=new JornadaTentativa{UsuarioId=uid,Desafio=desafio,Total=questoes.Count,QuestoesJson=JsonSerializer.Serialize(questoes)};
  db.JornadaTentativas.Add(tentativa);db.SaveChanges();
  return RedirectToAction(nameof(Jogar),new{id=tentativa.Id});
 }
 private JornadaTentativa? Obter(int id){var uid=jornada.UsuarioId(User);return db.JornadaTentativas.FirstOrDefault(t=>t.Id==id&&t.UsuarioId==uid);}
 private IActionResult IniciarGuardiao(string modo,bool atualizar=false) {
  var uid=jornada.UsuarioId(User);
  var partidas=db.JornadaTentativas.Where(t=>t.UsuarioId==uid&&t.Desafio==2).OrderByDescending(t=>t.Id).ToList();
  var ativa=partidas.FirstOrDefault(t=>t.ConcluidaEm==null);
  if(ativa?.Jogo?.Tipo==modo&&(modo!="habitos"||ativa.Jogo.Versao>=3))return RedirectToAction(nameof(Jogar),new{id=ativa.Id});
  var retomar=partidas.FirstOrDefault(t=>t.Pausada&&t.Jogo?.Tipo==modo&&(modo!="habitos"||t.Jogo.Versao>=3));
  var snapshot=retomar is null?jogos.Criar(2,modo):null;
  if(snapshot is not null&&JornadaJogosService.Total(snapshot)==0){TempData["Aviso"]="A equipe está revisando as fichas desta expedição.";return RedirectToAction(nameof(Escolher));}
  using var transaction=db.Database.BeginTransaction();
  // O banco já admite apenas uma partida ativa por desafio. A outra dinâmica fica
  // pausada, com seu snapshot intacto, e pode ser retomada sem criar novas tabelas.
  if(ativa is not null){
   if(ativa.Jogo is not null){var estado=ativa.EstadoJogo;if(ativa.Jogo.Tipo is "habitos" or "pele" or "rastros" or "fotografia" or "caminhos")estado.Pausada=true;else estado.EncerradaNaAtualizacao=true;ativa.RespostasJson=JsonSerializer.Serialize(estado);}
   else ativa.RespostasJson=JsonSerializer.Serialize(new{Respostas=ativa.Respostas,EncerradaNaAtualizacao=true});
   ativa.ConcluidaEm=DateTime.UtcNow;db.SaveChanges();
  }
  if(retomar is not null){var estado=retomar.EstadoJogo;estado.Pausada=false;retomar.RespostasJson=JsonSerializer.Serialize(estado);retomar.ConcluidaEm=null;db.SaveChanges();}
  else{retomar=new JornadaTentativa{UsuarioId=uid,Desafio=2,Total=JornadaJogosService.Total(snapshot!),QuestoesJson=JsonSerializer.Serialize(snapshot),RespostasJson=JsonSerializer.Serialize(new EstadoJornadaJogo())};db.JornadaTentativas.Add(retomar);db.SaveChanges();}
  transaction.Commit();return RedirectToAction(nameof(Jogar),new{id=retomar.Id});
 }
 [Authorize] public IActionResult Jogar(int id) {
  var t=Obter(id);if(t==null)return NotFound();
  if(t.Jogo?.Tipo=="rastros")return RedirectToAction(nameof(Resultado),new{id});
  if(t.Pausada){TempData["Aviso"]="Esta partida está pausada. Escolha Continuar para retomá-la de onde parou.";return RedirectToAction(nameof(Escolher));}
  if(t.Jogo is { } jogo){
   if(t.ConcluidaEm!=null && jogo.Tipo=="cartas")return RedirectToAction(nameof(Resultado),new{id});
   return View(jogo.Tipo switch{"habitos"=>"TabuleiroHabitos","pele"=>"PeleAnimal","rastros"=>"Rastros","cartas"=>"Cartas","observatorio"=>"Observatorio","fotografia"=>"Fotografia","caminhos"=>"Caminhos",_=>"Missao"},new JornadaJogoViewModel(t,jogo,t.EstadoJogo));
  }
  if(t.ConcluidaEm!=null)return RedirectToAction(nameof(Resultado),new{id});
  if(t.Desafio is 1 or 3)return View("AtualizacaoJogo",t);
  var pos=t.Respostas.Count;return View(new JornadaQuestaoViewModel(t,t.Questoes[pos],pos,false));
 }
 [Authorize,HttpPost,ValidateAntiForgeryToken]
 public IActionResult Responder(int id,int posicao,int? resposta) {
  var t=Obter(id);if(t==null)return NotFound();
  if(t.ConcluidaEm!=null)return RedirectToAction(nameof(Resultado),new{id});
  if(t.Jogo is not null || t.Desafio!=2)return RedirectToAction(nameof(Jogar),new{id});
  var respostas=t.Respostas;
  if(posicao!=respostas.Count)return RedirectToAction(nameof(Jogar),new{id});
  if(resposta is null or <1 or >4){TempData["Aviso"]="Selecione uma alternativa para continuar.";return RedirectToAction(nameof(Jogar),new{id});}
  var jsonAnterior=t.RespostasJson;
  respostas.Add(resposta.Value);
  var novoJson=JsonSerializer.Serialize(respostas);
  var pontos=respostas.Select((r,i)=>r==t.Questoes[i].Correta).Count(c=>c);
  var final=respostas.Count==t.Total;
  // Compare-and-swap impede respostas simultâneas e envio duplicado de pontuação.
  var changed=db.JornadaTentativas.Where(x=>x.Id==id&&x.UsuarioId==t.UsuarioId&&x.RespostasJson==jsonAnterior&&x.ConcluidaEm==null)
   .ExecuteUpdate(s=>s.SetProperty(x=>x.RespostasJson,novoJson).SetProperty(x=>x.Pontos,pontos)
   .SetProperty(x=>x.ConcluidaEm,final?(DateTime?)DateTime.UtcNow:null).SetProperty(x=>x.Aprovada,final&&pontos*100>=t.Total*70));
  if(changed==0)return RedirectToAction(nameof(Jogar),new{id});
  return RedirectToAction(nameof(Feedback),new{id});
 }
 [Authorize,HttpPost,ValidateAntiForgeryToken]
 public IActionResult Agir(int id,int revisao,string acao,string alvo="",string ferramenta="observar",string destino="",bool? aberta=null,int? periodo=null,int? altura=null,int? distancia=null) {
  var t=Obter(id);if(t==null)return NotFound();
  if(t.Jogo?.Tipo=="rastros")return StatusCode(StatusCodes.Status410Gone,new{mensagem="Esta dinâmica foi encerrada. Seus registros estão preservados no histórico."});
  if(t.ConcluidaEm!=null)return DestinoJogo(t,true);
  if(t.Jogo is not { } jogo)return BadRequest();
  if(jogo.Tipo=="observatorio"&&acao=="observar"){
   if(periodo is null||altura is null||distancia is null)return BadRequest();
   alvo=JsonSerializer.Serialize(new AjusteObservacao(periodo.Value,altura.Value,distancia.Value));
  }
  var estado=t.EstadoJogo;
  if(estado.Revisao!=revisao)return DestinoJogo(t,false,409);
  var mensagem=JornadaJogosService.Agir(jogo,estado,acao,alvo,ferramenta,destino,aberta);
  if(mensagem is null)return BadRequest();
  var novoJson=JsonSerializer.Serialize(estado);
  var pontos=JornadaJogosService.Pontos(jogo,estado);
  var final=pontos==t.Total;
  var mudou=db.JornadaTentativas.Where(x=>x.Id==t.Id && x.UsuarioId==t.UsuarioId && x.RespostasJson==t.RespostasJson && x.ConcluidaEm==null)
   .ExecuteUpdate(s=>s.SetProperty(x=>x.RespostasJson,novoJson).SetProperty(x=>x.Pontos,pontos)
    .SetProperty(x=>x.Aprovada,final).SetProperty(x=>x.ConcluidaEm,final?(DateTime?)DateTime.UtcNow:null));
  if(mudou==0)return DestinoJogo(t,false,409);
  if(jogo.Tipo=="habitos"&&Request.Headers["X-Eco-Board"]=="1")
   return Json(new{revisao=estado.Revisao,conexoes=estado.ConexoesHabitos,objetivos=estado.Objetivos,pontos,total=t.Total,concluida=final,avancou=pontos>t.Pontos,mensagem,url=Url.Action(final?nameof(Resultado):nameof(Jogar),new{id=t.Id})});
  if(jogo.Tipo=="pele"&&Request.Headers["X-Eco-Life"]=="2")
   return Json(new{revisao=estado.Revisao,vida=estado.VidaAtual,posicao=estado.PosicaoAnimal,objetivos=estado.Objetivos,pontos,total=t.Total,concluida=final,mensagem,url=Url.Action(final?nameof(Resultado):nameof(Jogar),new{id=t.Id})});
  if(jogo.Tipo=="cartas" && acao=="estudar" && Request.Headers.Accept.ToString().Contains("application/json"))
   return Json(new{revisao=estado.Revisao,cartasEstudadas=estado.Estudadas,cartaAberta=estado.CartaAberta,mensagem});
  TempData[$"JogoFeedback-{t.Id}"]=mensagem;
  return DestinoJogo(t,final);
 }
 private IActionResult DestinoJogo(JornadaTentativa tentativa,bool final,int status=200) {
  var resultado=final && tentativa.Jogo?.Tipo!="missao";
  var url=Url.Action(resultado?nameof(Resultado):nameof(Jogar),new{id=tentativa.Id});
  if(Request.Headers.Accept.ToString().Contains("application/json"))return new JsonResult(new{url,concluida=resultado}){StatusCode=status};
  return Redirect(url!);
 }
 [Authorize] public IActionResult Feedback(int id) {var t=Obter(id);if(t==null)return NotFound();if(t.Jogo is not null || (t.ConcluidaEm==null && t.Desafio!=2))return RedirectToAction(nameof(Jogar),new{id});if(t.Respostas.Count==0)return NotFound();var pos=t.Respostas.Count-1;return View("Jogar",new JornadaQuestaoViewModel(t,t.Questoes[pos],pos,true));}
 [Authorize] public IActionResult Resultado(int id) {var t=Obter(id);if(t==null)return NotFound();if(t.Jogo?.Tipo=="rastros")return View(t);if(t.Pausada)return RedirectToAction(nameof(Escolher));if(t.ConcluidaEm==null)return RedirectToAction(nameof(Jogar),new{id});return View(t);}
}
