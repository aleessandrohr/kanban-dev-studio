# ADR-0054: Trilha sonora original gerada no jogo e efeitos novos

- **Status:** Aceito; implementado em 14/11/2026 (ajustes, parte 2H)
- **Data:** 2026-11-14
- **Origem:** usuário ("criar uma trilha sonora, musiquinha e diversificar os efeitos sonoros e até pegar referência do game dev tycoon")
- **Relacionado a:** [pesquisa de mecânicas](../pesquisa/reports/Mecânicas%20de%20jogos%20de%20estúdio.md), [LICENSES](../LICENSES.md)

## Contexto
O jogo tinha 9 efeitos sintetizados em código (`SynthAudioService`) e nenhuma música. A pesquisa da parte I apontou o padrão dos jogos de gestão: trilha calma que não cansa em sessões longas, uma música por contexto e uma camada de tensão quando o prazo aperta. Também apontou um limite técnico do WebGL: no navegador, `OnAudioFilterRead` não funciona. O caminho é criar o clipe com `AudioClip.Create` sem stream, gerando o áudio aos poucos numa corrotina.

## Decisão
- **Trilha original gerada por regra (`Core/Music.cs`):**
  - Sem arquivos de áudio, sem amostras de terceiros e sem copiar nenhuma melodia existente. O Game Dev Tycoon serviu só como referência de clima: música leve de escritório, em loop.
  - **Compositor (`MusicComposer`):** monta um loop de 8 compassos com semente fixa. Tem pad de acordes, baixo, melodia em pulso de 25% (timbre de videogame), bumbo, caixa e chimbal. A melodia usa notas do acorde nos tempos fortes e da escala no resto, e o último compasso volta para a tônica. O som que passa do fim volta para o começo, para o loop não estalar.
  - **Quatro trilhas:**

| Trilha | Tela | Andamento | Tom | Caráter |
|---|---|---|---|---|
| Menu | Tela inicial | 84 bpm | Dó maior, I–vi–IV–V | Calma, pouca melodia |
| Escritório | Escritório | 96 bpm | Fá maior, I–iii–vi–IV | Leve, com caixa e chimbal |
| Quadro | Projeto | 108 bpm | Lá menor, i–VI–III–VII | Foco |
| Tensão | Fim do prazo | 128 bpm | Lá menor, i–VII–VI–V | Bumbo em todo tempo, baixo em colcheias, arpejo |

- **Tocador (`MusicPlayer`):** cada trilha é gerada uma vez, aos poucos (6 notas por quadro), a 22.050 Hz, e fica guardada. A troca de tela faz crossfade de 1,2 s.
- **Tensão:** a trilha muda quando faltam 3 dias ou um quinto do prazo, o que for maior. No resultado a música para e toca o jingle: vitória se entregou, derrota se não entregou.
- **Volume:** nas opções entra **TRILHA** (padrão 50%), além do volume geral. O volume geral continua valendo para tudo.
- **Efeitos novos, todos sintetizados:**

| Efeito | Onde toca |
|---|---|
| Moeda | Aceitar contrato, pegar empréstimo |
| Compra | Estação, licença, melhoria, contratar, pagar |
| Promoção | Promover alguém |
| Demissão | Demitir |
| Hover | Passar o mouse num objeto do cenário |
| Fala | Balão da equipe andando |
| Bug | Entrega que gerou bug |
| Painel | Abrir janela do escritório |
| Derrota | Projeto que não fechou |

  O efeito de entrega de cartão, que existia sem uso, agora toca a cada cartão entregue.

## Conceito de Kanban
A tensão sonora sinaliza o prazo sem texto, e o som de bug na entrega marca o custo da qualidade no momento em que ele acontece. Esses sinais ajudam a ligar a causa ao efeito, um ponto fraco dos jogos de Kanban apontado na pesquisa.

## Alternativas consideradas
| Opção | Prós | Contras |
|---|---|---|
| Trilha gerada por regra no jogo (escolhida) | Original, sem licença, leve no download | Timbre simples (chiptune) |
| Música de banco livre (CC0) | Produção melhor | Download maior, licença a conferir, menos identidade |
| Síntese em tempo real (`OnAudioFilterRead`) | Música adaptativa por camada | Não funciona no WebGL |

## Consequências
- **Positivas:** cada tela tem clima próprio, e o fim do prazo se ouve.
- **Negativas e custos:**
  - Cada trilha leva cerca de 50 quadros para ser gerada na primeira vez. Nesse tempo a tela começa em silêncio.
  - Cada trilha ocupa cerca de 2 MB de memória.
  - O som ainda precisa ser conferido de ouvido no Windows e no navegador.
