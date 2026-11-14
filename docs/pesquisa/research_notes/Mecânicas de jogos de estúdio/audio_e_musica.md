# Áudio e música para jogos de gestão/tycoon e cozy 2D pixel-art (referência para Kanban Dev Studio)

> Contexto: o jogo sintetiza ~9 SFX em código (Unity, sem assets de áudio), não tem música, e roda também em WebGL. Plano: música chiptune procedural em código. Referências de jogos servem só como inspiração; nada de copiar melodias.

## 1. Como jogos de gestão/cozy usam música e SFX (Game Dev Tycoon, Kairosoft, Two Point Hospital, Stardew Valley, Software Inc.)

### Takeaway
As fontes primárias encontradas descrevem a *intenção* (música de fundo leve, tipo "elevator music", ligada a estações/contextos, e muito SFX diegético e de UI), mas quase nada sobre loop, tempo ou camadas de intensidade. Two Point Hospital e Stardew Valley têm a melhor documentação. Kairosoft, Game Dev Tycoon e Software Inc. não têm material de design de áudio confiável.

### Cited Findings
- **Two Point Hospital:** a Cedar Studios (Tom Puttick, Phil French) fez todo o áudio: UI, exclamações dos personagens, ambiência, anúncios de alto-falante, a rádio do condado com anúncios cômicos, e a música de fundo — [Audient](https://audient.com/news/2018/09/17/two-point-hospital-880/)
- **Two Point Hospital:** o briefing da música era "elevator music with a jukebox feel" (música de elevador com cara de jukebox), com liberdade artística — [Audient](https://audient.com/news/2018/09/17/two-point-hospital-880/)
- **Two Point Hospital:** a ambiência usa gravações de campo (árvores, rios, ondas, e o murmúrio de fundo de um hospital real). Os sons das máquinas foram criados do zero com objetos do dia a dia (canudos, iogurte, guarda-chuva) — [Audient](https://audient.com/news/2018/09/17/two-point-hospital-880/)
- **Two Point Hospital:** as faixas começavam com um riff de guitarra ou piano e depois ganhavam percussão — [Audient](https://audient.com/news/2018/09/17/two-point-hospital-880/)
- **Two Point Hospital:** a rádio do jogo, com DJs, nasceu da ideia de ter Alan Partridge (DJ fictício) como apresentador — [PC Gamer](https://www.pcgamer.com/two-point-hospital-wanted-fictional-dj-alan-partridge-to-host-its-in-game-radio-station). Os jogadores podem trocar as músicas da rádio — [Two Point wiki: Radio Customisation](https://wiki.twopointstudios.com/Radio_Customisation)
- **Stardew Valley:** Eric Barone (ConcernedApe) compôs toda a trilha sozinho, e a música acompanha as estações — [Wikipedia: Stardew Valley (soundtrack)](https://en.wikipedia.org/wiki/Stardew_Valley_(soundtrack)); [NPR](https://www.npr.org/transcripts/g-s1-44510)
- **Stardew Valley:** uma nota sobre a faixa de outono a descreve como mais lenta e esparsa que as de primavera e verão (a variação de densidade entre contextos é intencional) — citado em busca; fonte de origem não lida por completo: [inkl/Guardian](https://inkl.com/news/music-to-harvest-and-relax-to-how-the-stardew-valley-soundtrack-caught-the-rhythms-of-the-seasons)
- **Stardew Valley:** a wiki lista a trilha faixa por faixa, por local e estação, o que mostra temas separados por tela ou contexto — [Stardew Valley Wiki: Soundtrack](https://stardewvalleywiki.com/Soundtrack)
- **Game Dev Tycoon:** os compositores creditados são Alexander Lisenkov ([RAWG](https://rawg.io/creators/alexander-lisenkov)) e Jack White (espelho da Wikipedia). Não encontrei nada sobre o design da música.
- **Uso de silêncio (Minecraft, referência de jogo de sessão longa):** segundo a wiki e a comunidade, as faixas tocam com um atraso aleatório de 10–20 minutos entre elas — [Mojang bug tracker MCPE-115167](https://bugs-legacy.mojang.com/browse/MCPE-115167). Uma análise interpreta esse silêncio como intencional — [Kill Screen](https://www.killscreen.com/quiet-importance-minecraft-soundtrack/). Mas há jogadores pedindo um slider de frequência — [Minecraft Feedback](https://feedback.minecraft.net/hc/en-us/community/posts/18204474789645-Minecraft-music-frequency) — e mods que reduzem a pausa para 2–5 s ou 5–20 s — [Music Delay Reducer](https://www.modpackindex.com/mod/157160/mdr-music-delay-reducer)

### Inferences
- Um padrão útil para Kanban Dev Studio, inspirado em Two Point: música de fundo leve e "funcional" que não compete com a leitura do board, mais SFX diegéticos de escritório (teclado, café, impressora, burburinho) como camada de ambiência.
- Um tema por tela ou contexto (menu, sprint/board, review/retro, resultados), seguindo o modelo de Stardew de um tema por local ou estação. Contextos mais calmos devem soar mais esparsos.
- Silêncio entre faixas reduz fadiga, mas 10–20 min é longo demais para muitos jogadores. Pausas curtas e configuráveis (por exemplo 15–60 s, ou um slider "frequência da música") são um meio-termo (inferência).
- Uma "rádio" opcional no estúdio, com troca de faixa, é um gancho temático barato (inferência).

### Gaps
- Não encontrei fontes primárias sobre a música da Kairosoft (Game Dev Story etc.), nem sobre loop, tempo ou instrumentação.
- Não encontrei nada sobre o áudio de Software Inc.
- Nenhuma fonte dá durações de loop ou BPM dos jogos citados. Para isso seria preciso ouvir e analisar as trilhas.
- Não encontrei nenhum desses jogos usando camadas de intensidade para deadlines.

## 2. Música adaptativa: re-sequenciamento horizontal, camadas verticais, stingers, transições no tempo, fadiga

### Takeaway
Quase toda música adaptativa se reduz a duas técnicas, que podem ser combinadas:
- **Horizontal:** troca de segmentos em sequência.
- **Vertical:** stems paralelos ligados e desligados conforme o jogo.

Um "success layer" ou stinger que se encaixa harmonicamente funciona como recompensa. No Unity, o agendamento sample-accurate (`AudioSettings.dspTime` + `PlayScheduled`) é o mecanismo para transições alinhadas ao compasso, e ele existe no WebGL.

### Cited Findings
- **Horizontal re-sequencing** "slices a track up into segments", ou seja, fatia a faixa em segmentos. **Vertical layering** empilha stems e liga/desliga cada um — [Game Developer (Winifred Phillips, GDC 2021)](https://www.gamedeveloper.com/game-platforms/hybrid-horizontal-vertical-structure-for-game-music-composers-from-spyder-to-sackboy-gdc-2021-)
- **Exemplo híbrido (Sackboy: A Big Adventure):** a valsa foi dividida em 7 segmentos que avançam com o progresso do jogador (horizontal). Uma camada de coral entra e sai para dar variedade (vertical). Uma melodia de "success" de 6 notas toca como camada vertical separada, que se funde harmonicamente com qualquer segmento, a cada objetivo cumprido. Três funções no total: segmentos para progresso, camadas para novidade, camada extra para recompensa — [Game Developer](https://www.gamedeveloper.com/game-platforms/hybrid-horizontal-vertical-structure-for-game-music-composers-from-spyder-to-sackboy-gdc-2021-)
- **Spyder:** camadas verticais puras evitaram que a música soasse repetitiva — [Game Developer](https://www.gamedeveloper.com/game-platforms/hybrid-horizontal-vertical-structure-for-game-music-composers-from-spyder-to-sackboy-gdc-2021-)
- Uma melodia longa num sistema de camadas precisa tolerar ser cortada a qualquer momento (analogia com Jenga) — [Game Developer, pt. 5](https://gamedeveloper.com/audio/game-composers-and-the-importance-of-themes-interactivity-in-game-music-pt-5-) (resumo via busca)
- **Unity `AudioSource.PlayScheduled`:** "the preferred way to stitch AudioClips in music players because it is independent of the frame rate", ou seja, é a forma preferida de emendar clips num player de música, porque não depende do frame rate. Agende ~100–200 ms no futuro. O exemplo oficial alterna dois AudioSources e avança `nextEventTime += 60.0/bpm * beatsPerSegment` — [Unity 6 ScriptReference: PlayScheduled](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/audiosource/playscheduled)
- `SetScheduledStartTime` e `SetScheduledEndTime` permitem transições sem gap nem clique — [Unity 6: PlayScheduled](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/audiosource/playscheduled)
- `PlayScheduled`, `SetScheduledStartTime`, `SetScheduledEndTime`, `PlayDelayed` e `timeSamples` aparecem como suportados no WebGL — [Unity 6 Manual: Audio in Web](https://docs.unity.com/en-us/engine/6000.0/manual/platform-specific/webgl/develop/audio)
- Na seção horizontal, a nova seção não precisa contrastar totalmente com a anterior — [Oak National Academy](https://www.thenational.academy/teachers/programmes/music-secondary-ks4-aqa/units/computer-game-music/lessons/horizontal-resequencing)

### Inferences
Mapeamento sugerido para o Kanban (inferência):
- **Vertical:** uma camada base (pad/baixo em triângulo) sempre ligada. A camada de percussão (noise) e o arpejo (square) entram conforme o WIP ou a proximidade da deadline. Na reta final do sprint, entra um hi-hat mais denso e o tempo sobe uns +5–10 BPM. É melhor trocar de segmento no próximo compasso do que mexer no BPM em tempo real, porque com clips pré-gerados isso exige re-render.
- **Horizontal:** segmentos de 4–8 compassos (A, B, A', ponte) sorteados com regras, tipo "não repetir o mesmo duas vezes". Trocar de tela ou de fase (planning → sprint → review) só no fim do compasso, via `PlayScheduled`.
- **Stingers:** "card entregue", "sprint concluído", "bug encontrado", "deadline perdida". Curtos (0,5–2 s) e na mesma tonalidade da música. Disparar na próxima colcheia ou semínima, quantizado, para soar musical.
- **Contra a fadiga:**
  - loops longos, com 16–32 compassos antes de repetir exatamente;
  - variação procedural (inversões de acordes, ornamentos aleatórios com seed);
  - silêncio periódico curto;
  - música baixa por padrão (por exemplo 40–60% do volume de SFX).
  - Todos esses números são heurísticas não sustentadas pelas fontes.

### Gaps
- O artigo de Phillips sobre "dynamic transitions" (no beat ou compasso) é citado, mas não foi lido.
- Não encontrei fonte autoritativa com números de duração mínima de loop ou volume padrão de música contra fadiga.

## 3. Boas práticas de som de UI (categorias, pitch, cooldown, consistência, acessibilidade)

### Takeaway
SFX de UI devem ser curtos, com ataque rápido, agradáveis e organizados em famílias consistentes por categoria. Micro-variação de pitch e volume reduz a sensação "robótica". A acessibilidade exige sliders ou mutes separados de música, efeitos e voz, e esse é um requisito *Basic* das Game Accessibility Guidelines.

### Cited Findings
- **Volumes separados:** as Game Accessibility Guidelines pedem controles ou mutes separados para efeitos, fala e música. É nível Basic para audição e Intermediate para visão e cognição. Motivos: a perda auditiva afeta frequências de forma desigual, e muitas fontes simultâneas dificultam o foco (transtorno de processamento auditivo) — [Game Accessibility Guidelines](https://gameaccessibilityguidelines.com/provide-separate-volume-controls-or-mutes-for-effects-speech-and-background-music/)
- **Slider extra:** vale considerar um slider próprio para sons que carregam informação. O exemplo é o slider de HUD de Killer Instinct, citado por um jogador cego como "crucial" — [Game Accessibility Guidelines](https://gameaccessibilityguidelines.com/provide-separate-volume-controls-or-mutes-for-effects-speech-and-background-music/)
- **Frequência:** sons de UI disparam com muita frequência, então devem ser agradáveis, sutis e não ásperos — [Bugnet](https://bugnet.io/blog/how-to-make-ui-sounds-satisfying)
- **Resposta:** cues funcionais devem ser curtos e ter ataque rápido. Variantes de sons repetidos e famílias consistentes evitam a sensação robótica — [Morphic](https://morphic.com/resources/how-to/how-to-make-sound-effects-for-games)
- **Pitch aleatório:** uma sugestão é randomizar ~±2 semitons e ~1,5 dB por disparo — [sfxengine](https://sfxengine.com/blog/common-game-audio-mistakes). É fonte de qualidade média; trate como ponto de partida.
- **Variação demais:** variação excessiva também distrai — [creatorsoundspro](https://creatorsoundspro.com/adaptive-audio-in-dynamic-game-ui-environments)
- **Prioridade:** priorize os sons de UI cedo no desenvolvimento e varie sons repetitivos — [Game Developer](https://www.gamedeveloper.com/audio/how-to-ace-your-game-audio-for-an-alpha-launch)
- **WebGL e AudioMixer:** no WebGL o AudioMixer só aceita alterar *volume* (via `AudioMixer.SetFloat`), e efeitos do mixer não funcionam. Mesmo assim, ele basta para canais Master, Música e SFX — [Unity 6 Manual: Audio in Web](https://docs.unity.com/en-us/engine/6000.0/manual/platform-specific/webgl/develop/audio)
- **Pitch no WebGL:** `AudioSource.pitch` só aceita valores positivos — [Unity 6 Manual: Audio in Web](https://docs.unity.com/en-us/engine/6000.0/manual/platform-specific/webgl/develop/audio)

### Inferences
- **Categorias com assinatura tímbrica e direção de pitch (inferência):**
  - navegação/hover: blip square curto e agudo, baixo volume;
  - confirmar/mover card: dois tons ascendentes;
  - cancelar/erro: dois tons descendentes, ou noise curto;
  - sucesso/entrega: arpejo maior ascendente, na tonalidade da música;
  - alerta/deadline: pulso repetido em intervalo de trítono ou segunda menor;
  - dinheiro/recompensa: "coin" (tom com salto de pitch).
- **Cooldowns e anti-spam (inferência):**
  - mínimo de 40–80 ms entre o mesmo SFX;
  - limite de vozes por categoria (2–3);
  - ao arrastar vários cards, tocar um único som agregado;
  - "pitch ladder": cartas entregues em sequência sobem de semitom em semitom e resetam após ~1 s.
- **Menu de opções (inferência):** Master, Música, Efeitos e Ambiência, cada um com mute. Opcionalmente um toggle "reduzir sons repetitivos". Salvar em PlayerPrefs.
- **Pitch via AudioSource:** como o pitch só aceita valores positivos no WebGL, a variação pode ser feita com `pitch` = 0.94–1.06 ou gerando a variante já transposta no próprio sintetizador.

### Gaps
- Não encontrei estudo acadêmico ou GDC com valores ideais de cooldown ou de faixa de variação de pitch para UI.

## 4. Música procedural/sintetizada no Unity: OnAudioFilterRead x AudioClip.Create, limites do WebGL, sequenciador, progressões, referências open source

### Takeaway
**Confirmado na documentação do Unity 6:** `OnAudioFilterRead` **não é suportado na plataforma Web**. `AudioClip.Create` só funciona no WebGL com `stream = false`, porque os navegadores não suportam streaming dinâmico.

A arquitetura viável e portável é pré-renderizar a música em `float[]` (no load ou em background, por segmento ou compasso) e criar clips não-streamed. Depois, emendar os segmentos com `PlayScheduled` em `dspTime`, com um AudioSource por camada vertical, todas sincronizadas.

### Cited Findings
- **OnAudioFilterRead:** "OnAudioFilterRead is not supported on the Web platform." Ele roda na thread de áudio (não dá para chamar a maioria das APIs Unity) e é chamado a cada ~20 ms. Os dados são floats intercalados por canal em [-1, 1]. Sem clip, o filtro vira a própria fonte, o que permite gerar áudio procedural no desktop — [Unity 6 ScriptReference: OnAudioFilterRead](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/monobehaviour/onaudiofilterread)
- **AudioClip.Create no WebGL:** "Unity WebGL partially supports AudioClip.Create. Browsers don't support dynamic streaming, so to use AudioClip.Create, set the Stream to false." — [Unity 6 Manual: Audio in Web](https://docs.unity.com/en-us/engine/6000.0/manual/platform-specific/webgl/develop/audio)
- **Por que o áudio Web é limitado:** o áudio no Web tem "limited audio functionality" porque "FMOD relies on threads, which the WebGL API doesn't support." — [Unity 6 Manual: Audio in Web](https://docs.unity.com/en-us/engine/6000.0/manual/platform-specific/webgl/develop/audio)
- **AudioClip.Create:**
  - assinatura: `Create(string name, int lengthSamples, int channels, int frequency, bool stream[, PCMReaderCallback[, PCMSetPositionCallback]])`;
  - clips não-streamed chamam o callback **uma vez**, na criação; os streamed chamam continuamente;
  - amostras em float entre -1 e 1, e é preciso preencher com zeros quando não há dados;
  - alternativa: `AudioClip.SetData`.
  - Fonte: [Unity 6 ScriptReference: AudioClip.Create](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/audioclip/create)
- **SetData/GetData no WebGL:** constam como parcialmente suportados, "only on compressed audio files with Load Type set to Decompress on Load". O doc não detalha o caso de clips criados via `AudioClip.Create`, então convém testar no build Web — [Unity 6 Manual: Audio in Web](https://docs.unity.com/en-us/engine/6000.0/manual/platform-specific/webgl/develop/audio)
- **Autoplay:** "browsers don't allow audio playback until an end user interacts with your application webpage via a mouse click, touch event, or key press". A recomendação é uma tela inicial ou de loading que peça interação antes de começar a música — [Unity 6 Manual: Audio in Web](https://docs.unity.com/en-us/engine/6000.0/manual/platform-specific/webgl/develop/audio)
- **AAC e loops:** o encoder AAC pode alterar as primeiras 1024 amostras e causar glitch no ponto de loop dos assets importados. Isso não se aplica a clips gerados em código, mas vale se no futuro houver músicas importadas — [Unity 6 Manual: Audio in Web](https://docs.unity.com/en-us/engine/6000.0/manual/platform-specific/webgl/develop/audio)
- **iOS em modo silencioso:** clips `DecompressOnLoad` podem ficar inaudíveis no Web em iOS com o modo silencioso ligado — [Unity 6 Manual: Audio in Web](https://docs.unity.com/en-us/engine/6000.0/manual/platform-specific/webgl/develop/audio). Não está claro se isso afeta clips gerados por `AudioClip.Create`; é preciso testar.
- **Crash no WebGL:** há um issue do Unity sobre um build WebGL que crasha usando OnAudioFilterRead — [Unity Issue Tracker](https://issuetracker-mig.prd.it.unity3d.com/issues/webgl-build-crashes-when-using-onaudiofilterread-function)
- **Bridge .jslib:** a alternativa de gerar áudio no JS via Web Audio API existe em projetos experimentais, como o uLipSyncWebGL, que usa ScriptProcessorNode na main thread e se declara experimental — [uLipSyncWebGL](https://gh.hhj520.top/uezo/uLipSyncWebGL) (espelho do GitHub). Não encontrei exemplo testado de síntese musical via jslib para Unity.
- **sfxr/jsfxr:**
  - forma de onda: `wave_type` (square, saw, sine, noise);
  - envelope: `p_env_attack`, `p_env_sustain`, `p_env_punch`, `p_env_decay`;
  - pitch: `p_base_freq`, `p_freq_limit`, `p_freq_ramp` (slide), `p_freq_dramp` (delta slide);
  - vibrato: `p_vib_strength`, `p_vib_speed`;
  - arpejo: `p_arp_mod`, `p_arp_speed`;
  - duty: `p_duty`, `p_duty_ramp`;
  - repetição e phaser: `p_repeat_speed`, `p_pha_offset`, `p_pha_ramp`;
  - filtros: `p_lpf_freq`, `p_lpf_ramp`, `p_lpf_resonance`, `p_hpf_freq`, `p_hpf_ramp`;
  - presets: pickupCoin, laserShoot, explosion, powerUp, hitHurt, jump, blipSelect, synth, tone, click, random;
  - licença: **Unlicense** (domínio público).
  - Fonte: [jsfxr no GitHub](https://github.com/chr15m/jsfxr)
- **Progressões calmas/lo-fi:**
  - ii–V–I com sétimas (Dm7–G7–Cmaj7);
  - I–vi–ii–V (Cmaj7–Am7–Dm7–G7), loop "infinito" que nunca resolve totalmente;
  - IVmaj7–iii7–vi7–V7 (Fmaj7–Em7–Am7–G7), "flutuante", sem resolução forte;
  - maj7 soa quente e "sonhador", m7 soa suave.
  - Fontes: [Orphiq](https://orphiq.com/resources/lofi-chord-progressions); [Violet Recording](https://violetrecording.com/what-is-lofi-music/); [Flat](https://blog.flat.io/lofi-chord-progressions/). Os blogs às vezes divergem na numeração romana.

### Inferences
**Arquitetura recomendada (inferência sustentada pelos docs acima):**

1. **Sintetizador em C# puro**, que escreve em `float[]`, com estes canais:
   - 2× pulse/square (duty 12,5/25/50%) para lead e harmonia;
   - 1× triangle para o baixo;
   - 1× noise (LFSR) para percussão;
   - envelope ADSR simples por nota;
   - mono, com 22 050 ou 44 100 Hz.

   O mesmo código serve ao desktop e ao WebGL.
2. **Renderização por segmento** (por exemplo 4 ou 8 compassos) em `AudioClip.Create(..., stream:false)` + `SetData`, ou com o callback chamado uma única vez. Uma camada por clip (base, percussão, lead) permite vertical layering ajustando apenas `volume`.
   - **Custo:** 8 compassos a 90 BPM ≈ 21 s; a 22 050 Hz mono são ≈ 470 mil floats ≈ 1,9 MB por camada.
   - **Tempo de geração:** gerar em corrotina, fatiada por frame, para não travar o WebGL, que é single-thread.
3. **Sequenciamento** com `AudioSettings.dspTime` e `PlayScheduled` agendado ~0,1–0,2 s antes. Dois AudioSources por camada em flip-flop, como no exemplo oficial, para transições sem gap entre segmentos.
4. **Stingers** pré-renderizados no startup e quantizados ao próximo beat: `nextBeat = start + ceil((dsp-start)/beatLen)*beatLen`.
5. **Variação com seed:**
   - escolher progressões de uma lista curta, como as acima;
   - variar a densidade do arpejo e o duty cycle;
   - ornamentos aleatórios (notas de passagem da escala pentatônica, que quase nunca "erram");
   - re-gerar segmentos novos enquanto o atual toca.
6. **Desktop opcional:** `OnAudioFilterRead` daria síntese em tempo real (BPM contínuo), mas criaria dois caminhos de código. Pelo doc, não funciona no WebGL. Recomenda-se o caminho único com clips pré-renderizados.
7. **WebGL:**
   - iniciar a música só após o primeiro clique (o botão "Jogar" já resolve);
   - testar no navegador local o desempenho da geração e o comportamento no iOS;
   - os mesmos parâmetros estilo sfxr podem descrever os novos SFX: um `struct` com os campos do jsfxr, renderizado pelo mesmo sintetizador.
8. **Tempo e caráter (heurística, sem fonte):**
   - música de trabalho a 70–100 BPM, em modo maior com acordes de sétima;
   - lead esparso, square a 12,5–25% de duty com volume baixo;
   - tema de menu um pouco mais melódico;
   - camada de "crunch" (deadline) com hi-hat noise em colcheias e baixo em oitavas.

### Gaps
- O doc do Unity 6 não diz explicitamente se `SetData` funciona em clips criados por `AudioClip.Create(stream:false)` no WebGL. A nota de "Decompress on Load" refere-se a assets importados. Há relatos comuns de que funciona, mas não localizei confirmação oficial; teste no build.
- Não verifiquei o tempo real de geração de vários MB de amostras em WebGL (IL2CPP/wasm).
- Não pesquisei a fundo trackers open source (FamiTracker, LMMS, BeepBox). Não há fonte citada sobre eles aqui.

## 5. Licenciamento (música original x assets livres)

### Takeaway
Música e SFX gerados pelo próprio código do projeto são obra original e não precisam de atribuição. Se forem usados assets de terceiros, CC0 não exige atribuição. CC-BY exige atribuição no formato TASL (Título, Autor, Fonte, Licença). O jsfxr é Unlicense.

### Cited Findings
- **Formato TASL** (Title, Author, Source, License), com links para a obra original, o autor e o deed da licença. Exemplo: "Título" de Autor está licenciado sob CC BY 4.0 — [Creative Commons Wiki: Recommended practices for attribution](https://wiki.creativecommons.org/wiki/Recommended_practices_for_attribution)
- **CC0:** obras CC0 não exigem atribuição legalmente, mas citar a fonte é recomendado como boa prática — [Creative Commons Wiki](https://wiki.creativecommons.org/wiki/Recommended_practices_for_attribution)
- **jsfxr:** está sob a Unlicense (domínio público) — [jsfxr no GitHub](https://github.com/chr15m/jsfxr)

### Inferences
- Se o projeto portar a lógica do jsfxr ou sfxr para C#, a Unlicense permite isso sem obrigações. Ainda assim, vale creditar nos créditos do jogo (inferência). O sfxr original de DrPetter tem licença própria (MIT, pelo que se sabe), mas isso não foi verificado nesta pesquisa.
- Evite assets "CC-BY-NC" se houver qualquer chance de uso comercial, e "ND" se precisar editar (conhecimento geral sobre CC, não verificado aqui).
- Crie um arquivo de créditos (por exemplo em `docs/` ou na tela de créditos) com TASL para cada asset de terceiros.

### Gaps
- Não verifiquei a licença exata do sfxr original (DrPetter) nem a do bfxr.
