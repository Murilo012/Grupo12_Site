# EcoCanta

Plataforma *web* voltada à conscientização ambiental de estudantes do Ensino Médio sobre a preservação das espécies terrestres e aviárias da Serra da Cantareira, desenvolvida como Trabalho de Conclusão de Curso (TCC) no curso Técnico em Informática para a Internet integrado ao Ensino Médio da **ETEC de Campo Limpo Paulista**.

---

## Sobre o Projeto

A **EcoCanta** integra conteúdo educativo sobre a biodiversidade da Serra da Cantareira, mecânicas de gamificação e recursos colaborativos de ciência cidadã para aproximar estudantes da preservação da fauna nativa.

### Principais Funcionalidades

- **Acesso e Apresentação:** página inicial, páginas informativas (*Sobre o projeto* e *Preservar a Cantareira* com orientações de conduta e encaminhamento para canais oficiais de denúncia), cadastro de conta de estudante e autenticação.
- **Catálogo "CantaDex":** consulta e busca de nove espécies nativas (quatro aves e cinco animais terrestres) por nome popular ou científico, filtro por categoria (*Aves* e *Animais terrestres*), fichas educativas ilustradas, referências de conservação e *quizzes* interativos por espécie.
- **Jornada de Aprendizagem Gamificada:** três desafios sequenciais (*Detetive da Fauna*, *Tabuleiro dos Hábitos / Guardião da Cantareira* e *Missão de Preservação*), linha evolutiva de conquistas (*Visitante* até *Guardião e mapa*), recompensas e histórico de partidas.
- **Mapa Interativo de Avistamentos:** mapa da Serra da Cantareira (desbloqueado após concluir os três desafios) com áreas aproximadas de proteção, consulta de registros aprovados, avisos éticos de observação e formulário de envio de avistamentos com seleção no mapa e anexos de foto ou vídeo (coordenadas exatas e evidências originais restritas à equipe administrativa).
- **Campanhas Socioambientais:** listagem com capas temáticas, detalhes de participação e mural colaborativo moderado para publicações sobre cada ação.
- **Conteúdos Educativos:** acervo didático de artigos e estudos sobre a fauna da Cantareira e conservação, com pesquisa por palavra-chave e leitura focalizada com referências informadas. A criação, publicação direta, edição, ocultação e exclusão de conteúdos são restritas exclusivamente aos administradores.
- **Central de Ajuda e "Minha Conta":** perguntas frequentes (FAQ), abertura de chamados e histórico de atendimento ao suporte, além da edição de dados cadastrais e alteração de senha.
- **Área do Administrador:** *dashboard* com visão geral e central de pendências, gestão de usuários, catálogo de espécies, desafios, *quizzes* por espécie, gerenciamento completo de Conteúdos Educativos, campanhas, análise e aprovação de avistamentos, atendimento de suporte e moderação de murais.

---

## Tecnologias Utilizadas

- **Back-end e Interface:** .NET 10 com ASP.NET Core MVC (C#), CSHTML, CSS e JavaScript
- **Banco de Dados e Segurança:** SQLite com Entity Framework Core e *hash* de senhas com BCrypt (`BCrypt.Net-Next`)
- **Mapas Interativos:** Leaflet e OpenStreetMap
- **Prototipação e Teste de Usabilidade:** Figma e Maze

---

## Como Executar Localmente

### Pré-requisitos
- [.NET SDK 10](https://dotnet.microsoft.com/) instalado (`dotnet --version`)
- Não é necessário instalar servidor de banco de dados externo: o projeto utiliza SQLite com Entity Framework Core (no primeiro boot, `Program.cs` aplica as migrações e popula os dados iniciais automaticamente em `TCC_Grupo12_III/app.db`).
- Conexão com a internet é necessária apenas para carregar os blocos de mapa do OpenStreetMap.

### Executando pelo Terminal
```bash
cd TCC_Grupo12_III
dotnet restore
dotnet build
dotnet run --launch-profile http
```

Depois que aparecer `Now listening on: http://localhost:5046`, acesse `http://localhost:5046` no navegador (ou abra `TCC_Grupo12_III.slnx` no Visual Studio e execute no perfil `http` / `https`). O guia completo também está em `COMO_RODAR_O_PROJETO.docx`.

---

## Estrutura Principal do Repositório

- `TCC_Grupo12_III/` — código-fonte da aplicação ASP.NET Core MVC, modelos, migrações e *seeders* SQLite
- `Documentação.docx` — monografia completa do TCC
- `prints/` — capturas de tela organizadas da aplicação
- `Avaliacao_Acessibilidade_EcoCanta.docx` e `Avaliacao_Acessibilidade_EcoCanta.pptx` — documentação e apresentação da avaliação de acessibilidade
- `Roteiro_Pitch_Feira_Tecnologia.txt` — roteiro de apresentação para feira de tecnologia
- `COMO_RODAR_O_PROJETO.docx` — instruções detalhadas de execução local

---

## Autores e Orientação

**Autores:**
- Gustavo Henrique de Souza Faria
- Murilo Henrique Almeida de Santana
- Pedro Gabriel Farias da Silva

**Orientadoras:**
- Prof.ª Barbara Kathellen Andrade Porfirio
- Prof.ª Thaynara Cristina Maia dos Santos

---

## Referência do TCC, Contato e Links

FARIA, Gustavo Henrique de Souza; SANTANA, Murilo Henrique Almeida de; SILVA, Pedro Gabriel Farias da. **Desenvolvimento de uma plataforma web para ajudar na conscientização ambiental de estudantes do Ensino Médio sobre a preservação das espécies terrestres e aviárias da Serra da Cantareira**. 2026. 67 p.

Em caso de dúvidas entre em contato com [gustavo.faria2@aluno.cps.sp.gov.br](mailto:gustavo.faria2@aluno.cps.sp.gov.br), [murilo.santana2@aluno.cps.sp.gov.br](mailto:murilo.santana2@aluno.cps.sp.gov.br) ou [pedro.silva@aluno.cps.sp.gov.br](mailto:pedro.silva@aluno.cps.sp.gov.br).

- **Para acessar o trabalho escrito do projeto:** https://ric.cps.sp.gov.br/
- **Materiais complementares (fichamento, questionário, teste de usabilidade e identidade visual):** https://drive.google.com/drive/folders/1a0hHfFMQXOp_r7in5EGLklX3fGklaDOp?usp=sharing
