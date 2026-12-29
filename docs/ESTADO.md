# Estado Atual — O Alquimista das Estações

## Trilha 3 — Projeto Individual
- **Repositório atual (fork):** `ruan-gouveia/O-Alquimista-das-Estacoes-P3` (Unity `6000.4.6f1`, 2D Top-Down URP, MCP conectado).
- **Branch atual:** `feat/dash-alquimia-tatica` (criada a partir da `main` `7a9162c` — pronta para testes do usuário na Unity antes de push/PR).
- **Estado herdado da Trilha 2:**
  - Fluxo completo de 7 cenas em `EditorBuildSettings` `[0..6]`: `Menu` → `Ilha_01_Primavera` até `Ilha_05_Vulcanica` → `VitoriaFinal`.
  - Áudio completo (`MusicManager` em `Streaming`, `PlayerAudio`, `SFXManager` `DontDestroyOnLoad`), UI pixel art padronizada e limpeza pré-build concluída.

## Evolução Implementada (`feat/dash-alquimia-tatica`)
- **Dash Alquímico (`Shift Esquerdo`):** impulso rápido em `PlayerMovement.cs` (`0.18s`, cooldown `1.8s`, `Rigidbody2D` em modo `Continuous` preservando `Tilemap_ColisaoAgua`), invulnerabilidade durante o dash (`PlayerVida`, `InimigoElemental`, `ProjetilInimigo`), partículas/fantasmas de rastro sazonal + squash/stretch, SFX dedicado (`sfx_dash`) e indicador compacto de recarga na HUD (`PainelDash` + `UI_IconeDash.png`).
- **Bomba Alquímica (`R` / Clique Direito):** receita na `BancadaCraft` (`2 Cristais + 2 Pedras + 1 Essência` → `2` bombas), projétil `BombaAlquimica.cs` + `Projetil_BombaAlquimica.prefab`, explode em `0.45s` ou ao impactar inimigo/fenda/recurso causando `3` de dano em área (raio `2.2`), empurrando inimigos e minerando recursos; sprite `Item_BombaAlquimica.png`, onda/partículas de explosão e `sfx_bomba_explosao`.
- **Escudo Elemental (`C`):** receita na `BancadaCraft` (`2 Cristais + 2 Madeiras + 1 Essência` → `1` escudo), envolve o Alquimista em `AuraEscudo` (`Aura_EscudoElemental.png`) absorvendo `2` hits e bloqueando lentidão do Espectro; sprite `Item_EscudoElemental.png` e SFX `sfx_escudo_ativar` / `sfx_escudo_quebrar`.
- **UI, Prefabs e Cenas:** mini-painel tático (`PainelTatico`) à esquerda da Hotbar preservando os 5 slots `1-5`, `PainelBancada` expandido para 6 receitas, `PainelControles` e `Menu.unity` ("Como Jogar") atualizados, aplicados em `Player.prefab`, `Canvas_Gameplay.prefab`, `SFXManager.prefab` e sincronizados nas 5 ilhas + Menu.

## Validação Realizada
- `script recompile` e `console status`: `0` erros e `0` warnings.
- Auditoria nas 7 cenas via MCP: `MissingScripts = 0`, `SFXManager` com `13/13` clipes, `Player` (`Continuous` + `AuraEscudo` + `Projetil_BombaAlquimica`), `HUDReceita` completa e `Tilemap_ColisaoAgua` íntegra (`40..67` shapes) nas 5 ilhas.
- Play Mode via MCP: craft de Bomba/Escudo, ativação do Escudo (2 hits + imunidade à lentidão), Dash com invulnerabilidade sem consumir escudo, arremesso/explosão de Bomba e screenshots da HUD e Bancada verificados.

## Próximos Passos
- Aguardar teste do usuário na Unity para então fazer `git push -u origin feat/dash-alquimia-tatica` e abrir PR para a `main`.
