# Estado Atual — O Alquimista das Estações

## Trilha 3 — Projeto Individual
- **Repositório atual (fork):** `ruan-gouveia/O-Alquimista-das-Estacoes-P3` (Unity `6000.4.6f1`, 2D Top-Down URP, MCP conectado).
- **Branch atual:** `feat/save-mentor-upgrades` (criada a partir da `main` `9adfd2c` após merges dos PRs #1 e #2 — pronta para teste manual na Unity antes de push/PR).
- **Base herdada + Sprint 1 (já na `main`):**
  - 7 cenas (`Menu` → `Ilha_01_Primavera..Ilha_05_Vulcanica` → `VitoriaFinal`), trilhas/SFX completos (`13/13`), UI pixel art, Dash Alquímico (`Shift`), Bomba Alquímica (`R` segurar + Clique lançar) e Escudo Elemental (`C`).

## Sprint 2 Implementada (`feat/save-mentor-upgrades`)
- **Save Persistente de 3 Slots (`SaveManager.cs` + `SaveManager.prefab`):** 3 arquivos JSON independentes (`save_slot_1..3.json` em `Application.persistentDataPath`) com `ilhaMaisAltaDesbloqueada`, `essenciasPuras`, `estrelasPorIlha[5]`, `melhoresTempos[5]` e níveis dos 4 upgrades, além de modo seguro em memória ao abrir ilhas direto no Editor.
- **Menu de 3 Slots e Mapa de Ilhas (`MenuManager.cs` + `Menu.unity`):** `PainelSlotsSave` (Novo Jogo / Continuar / Apagar com confirmação `Confirmar`/`Cancelar`) e `PainelSelecaoIlhas` (5 ilhas com estrelas, melhor tempo, cadeado e botão Trocar Slot).
- **NPC Mentor Alquímico e 4 Upgrades Permanentes (`NPCMentorAlquimico.cs` + `NPC_Mentor.prefab`):** 4 frames animados pixel art (`NPC_Mentor_Idle_0..3.png`) + ícones `UI_EstrelaCheia`, `UI_EstrelaVazia`, `UI_EssenciaPura`, `UI_Cadeado`. Posicionado em área livre do acampamento das 5 ilhas (`>= 2.5u` de `Player`/`Bancada`/`Caldeirao`). Upgrades: **Vigor Alquímico** (`5→6→7` corações), **Maestria de Coleta** (`+1` mineração/nv), **Passos de Vento** (`-0.3s` Dash/nv) e **Poder Elemental** (`+1` Espada/Bomba/nv).
- **Essências Puras, Cronômetro e Estrelas (`GameManager.cs`, `FendaElemental.cs`, `TemaEstacao.cs`, `HUDReceita.cs`):** `+1` Essência Pura por Fenda selada, `+3` + `+1`/nova estrela ao purificar ilha, cronômetro `mm:ss` + Essências Puras no topo-centro (`PainelProgressoHUD`), metas `180/210/240/270/300s`, barra de até `7` corações sem colidir com `PainelDash`, `PainelMentor` e estrelas no `PainelVitoria`.

## Validação Realizada
- `script recompile` e `console status`: `0` erros e `0` warnings; `MissingScripts = 0` nas 7 cenas; `Tilemap_ColisaoAgua` íntegra nas 5 ilhas (`40..67` shapes).
- Play Mode via MCP + screenshots: criação Slots 1 e 2 + exclusão confirmada do Slot 2 preservando Slot 1, compra de Vigor (6 corações limpos ao lado de `PainelDash`) e Passos de Vento (`1.8s → 1.5s`), vitória na Ilha 1 gravando 3★ + desbloqueio da Ilha 2 em `save_slot_1.json` (arquivos de teste limpos ao final) e modo temporário no Editor confirmado sem gravar JSON.

## Próximos Passos
- Aguardar teste manual do usuário na Unity antes de rodar `git push -u origin feat/save-mentor-upgrades` e abrir PR para a `main`.
