# Estado Atual — O Alquimista das Estações

## Trilha 3 — Projeto Individual
- **Repositório atual (fork):** `ruan-gouveia/O-Alquimista-das-Estacoes-P3` (Unity `6000.4.6f1`, 2D Top-Down URP, MCP conectado).
- **Branch atual:** `fix/bomba-segurar-e-lancar` (criada a partir da `main` `1403bbc` após merge do PR #1 — pronta para testes na Unity antes de push/PR).
- **Estado herdado da Trilha 2:**
  - Fluxo completo de 7 cenas em `EditorBuildSettings` `[0..6]`: `Menu` → `Ilha_01_Primavera` até `Ilha_05_Vulcanica` → `VitoriaFinal`.
  - Áudio completo (`MusicManager` em `Streaming`, `PlayerAudio`, `SFXManager` `DontDestroyOnLoad`), UI pixel art padronizada e limpeza pré-build concluída.

## Evoluções Implementadas (Trilha 3)
- **Dash Alquímico (`Shift Esquerdo`):** impulso rápido em `PlayerMovement.cs` (`0.18s`, cooldown `1.8s`, `Rigidbody2D` em modo `Continuous` preservando `Tilemap_ColisaoAgua`), invulnerabilidade durante o dash (`PlayerVida`, `InimigoElemental`, `ProjetilInimigo`), partículas/fantasmas de rastro sazonal + squash/stretch, SFX `sfx_dash` e indicador compacto `PainelDash` na HUD.
- **Bomba Alquímica (`R` segurar + Clique lançar):** receita na `BancadaCraft` (`2 Cristais + 2 Pedras + 1 Essência` → `2` bombas). Pressionar `R` (ou clicar no slot `R`) equipa a bomba na mão do Alquimista com faíscas e destaque na HUD; o clique do mouse lança mirando o cursor (`BombaAlquimica.cs`), explodindo em área (raio `2.2`, `3` de dano em inimigos/fendas, knockback e mineração) com bola de fogo expansiva, dupla onda de choque, partículas, `sfx_bomba_explosao` e tremor de câmera (`CameraFollow`).
- **Escudo Elemental (`C`):** receita na `BancadaCraft` (`2 Cristais + 2 Madeiras + 1 Essência` → `1` escudo), envolve o Alquimista em `AuraEscudo` absorvendo `2` hits e bloqueando lentidão do Espectro, com SFX `sfx_escudo_ativar` / `sfx_escudo_quebrar`.
- **UI, Prefabs e Cenas:** mini-painel tático (`PainelTatico`) preservando os 5 slots `1-5`, `PainelBancada` com 6 receitas, `PainelControles` e `Menu.unity` atualizados nas 5 ilhas + Menu.

## Validação Realizada
- `script recompile` e `console status`: `0` erros e `0` warnings.
- Play Mode via MCP: validados modo segurar bomba com `[R]` (`Item_BombaAlquimica` na mão), lançamento com clique, efeito visual de explosão em área (`ExplosaoArea2D` + `OndaExplosao2D`) e saída automática ao zerar bombas.

## Próximos Passos
- Aguardar validação do usuário na Unity para fazer `git push -u origin fix/bomba-segurar-e-lancar` e abrir/mesclar PR para a `main`.
