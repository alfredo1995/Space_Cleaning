# 🚀 ROADMAP DE MELHORIAS - DEBRIS

## 📊 Estado Atual do Jogo

**✅ Já Implementado:**
- Sistema de dano no chão (15 HP/seg)
- SATs com 50% de dano por colisão
- Dificuldade aumentada (SATs 2.5x rápidos)
- Sistema de pontuação por peso
- Sistema de recordes salvos
- Game Over funcional
- Proteções contra crashes e null references

**🎯 Próximos Passos Recomendados:**

---

## 🎨 CATEGORIA 1: POLISH & JUICE (Impacto Visual/Auditivo)

### 🔊 AUDIO

#### 🎵 Música e Ambiente
- [ ] **Trilha sonora de fundo**
  - Tema espacial atmosférico
  - Loop contínuo durante gameplay
  - Fade in/out em menus e Game Over
  - **Impacto:** 🔥🔥🔥🔥🔥 (Imersão total)
  - **Dificuldade:** 🟡 Média (precisa de assets de áudio)

- [ ] **Música dinâmica baseada em perigo**
  - Intensidade aumenta com baixa vida
  - Batida acelerada quando SAT próximo
  - Música tensa ao tocar o chão
  - **Impacto:** 🔥🔥🔥🔥 (Tensão emocional)
  - **Dificuldade:** 🟠 Média-Alta

#### 🔉 SFX (Sound Effects)
- [ ] **Som de coleta de lixo**
  - Som satisfatório ao coletar debris
  - Pitch diferente baseado no peso
  - **Impacto:** 🔥🔥🔥🔥🔥 (Feedback imediato)
  - **Dificuldade:** 🟢 Fácil

- [ ] **Som de colisão com SAT**
  - Som de impacto forte e assustador
  - Efeito de "dano recebido"
  - **Impacto:** 🔥🔥🔥🔥 (Clareza de dano)
  - **Dificuldade:** 🟢 Fácil

- [ ] **Som de alerta de chão**
  - Beep contínuo ao tocar o chão
  - Alerta sonoro urgente
  - **Impacto:** 🔥🔥🔥🔥 (Aviso claro)
  - **Dificuldade:** 🟢 Fácil

- [ ] **Som de alerta de vida baixa**
  - Batimento cardíaco quando < 30% vida
  - Som de sirene quando < 15% vida
  - **Impacto:** 🔥🔥🔥 (Tensão)
  - **Dificuldade:** 🟢 Fácil

- [ ] **Sons de ambiente espacial**
  - Som de propulsores da nave
  - Vento espacial sutil
  - SATs se movendo
  - **Impacto:** 🔥🔥 (Atmosfera)
  - **Dificuldade:** 🟡 Média

### ✨ EFEITOS VISUAIS (VFX)

#### 🎆 Partículas
- [ ] **Explosão de SAT destruído**
  - Partículas ao atingir 4 hits
  - Fragmentos voando
  - Flash de luz
  - **Impacto:** 🔥🔥🔥🔥 (Satisfação visual)
  - **Dificuldade:** 🟡 Média

- [ ] **Trail de movimento da nave**
  - Rastro ao se mover
  - Cor baseada em velocidade
  - **Impacto:** 🔥🔥🔥 (Dinamismo)
  - **Dificuldade:** 🟢 Fácil

- [ ] **Efeito de coleta de lixo**
  - Partículas ao absorver debris
  - Efeito magnético visual
  - **Impacto:** 🔥🔥🔥🔥 (Feedback satisfatório)
  - **Dificuldade:** 🟡 Média

- [ ] **Efeito de dano no chão**
  - Partículas de "fricção" ao tocar chão
  - Faíscas ou fumaça
  - **Impacto:** 🔥🔥🔥 (Clareza visual)
  - **Dificuldade:** 🟡 Média

#### 📺 Screen Effects
- [ ] **Screen shake ao receber dano**
  - Vibração da câmera em colisões
  - Intensidade baseada no dano
  - **Impacto:** 🔥🔥🔥🔥🔥 (Impacto visceral)
  - **Dificuldade:** 🟢 Fácil

- [ ] **Vinheta vermelha ao tocar chão**
  - Bordas vermelhas aumentam com tempo
  - Post-processing effect
  - **Impacto:** 🔥🔥🔥🔥 (Alerta visual forte)
  - **Dificuldade:** 🟡 Média

- [ ] **Flash branco em colisões**
  - Hit flash ao colidir com SAT
  - Feedback instantâneo de dano
  - **Impacto:** 🔥🔥🔥🔥 (Clareza de impacto)
  - **Dificuldade:** 🟢 Fácil

- [ ] **Slow motion em morte**
  - Tempo lento 0.3 seg antes Game Over
  - Efeito dramático
  - **Impacto:** 🔥🔥🔥 (Drama)
  - **Dificuldade:** 🟢 Fácil

- [ ] **Chromatic aberration ao receber dano**
  - Distorção RGB temporária
  - Efeito de "glitch"
  - **Impacto:** 🔥🔥 (Estilo)
  - **Dificuldade:** 🟡 Média

### 🎬 ANIMAÇÕES

- [ ] **Animação de coleta suave**
  - Lixo se move em direção ao jogador
  - Curva ease-in de movimento
  - **Impacto:** 🔥🔥🔥🔥 (Polish)
  - **Dificuldade:** 🟡 Média

- [ ] **Squash & Stretch na nave**
  - Compressão ao colidir
  - Esticamento ao acelerar
  - **Impacto:** 🔥🔥🔥 (Personalidade)
  - **Dificuldade:** 🟡 Média

- [ ] **Rotação suave da nave**
  - Inclinação baseada em direção
  - Rotação smooth ao virar
  - **Impacto:** 🔥🔥🔥 (Realismo)
  - **Dificuldade:** 🟢 Fácil

- [ ] **Pulsação de vida baixa**
  - Barra de vida pulsa quando < 30%
  - Aumento de escala rítmico
  - **Impacto:** 🔥🔥🔥 (Alerta)
  - **Dificuldade:** 🟢 Fácil

---

## 🎮 CATEGORIA 2: GAMEPLAY (Mecânicas e Features)

### ⚡ POWER-UPS

- [ ] **Shield (Escudo Temporário)**
  - Aparece raramente no mapa
  - Protege de 1 colisão com SAT
  - Duração: 10 segundos
  - Visual: Aura azul ao redor da nave
  - **Impacto:** 🔥🔥🔥🔥🔥 (Game changer)
  - **Dificuldade:** 🟡 Média

- [ ] **Speed Boost**
  - Aumenta velocidade 50% por 5 seg
  - Útil para escapar de SATs
  - Visual: Trail laranja
  - **Impacto:** 🔥🔥🔥🔥 (Estratégia)
  - **Dificuldade:** 🟡 Média

- [ ] **Magnet (Ímã Poderoso)**
  - Aumenta alcance de coleta 3x
  - Duração: 8 segundos
  - Coleta automática de tudo próximo
  - **Impacto:** 🔥🔥🔥🔥 (Score boost)
  - **Dificuldade:** 🟡 Média

- [ ] **Health Pack**
  - Restaura 30 HP
  - Raro (spawn a cada 30 seg)
  - **Impacto:** 🔥🔥🔥🔥🔥 (Sobrevivência)
  - **Dificuldade:** 🟢 Fácil

- [ ] **Score Multiplier (2x)**
  - Dobra pontos por 10 seg
  - Visual: Estrelas douradas
  - **Impacto:** 🔥🔥🔥 (Recordes)
  - **Dificuldade:** 🟢 Fácil

- [ ] **Ground Immunity**
  - Permite tocar chão sem dano por 5 seg
  - Visual: Aura verde
  - **Impacto:** 🔥🔥🔥🔥 (Respiração)
  - **Dificuldade:** 🟢 Fácil

### 🎯 OBJETIVOS E MISSÕES

- [ ] **Sistema de Missões Diárias**
  - "Colete 1000kg de lixo"
  - "Sobreviva 2 minutos sem tocar o chão"
  - "Destrua 5 SATs"
  - Recompensas: Skins, Títulos
  - **Impacto:** 🔥🔥🔥🔥🔥 (Replayability)
  - **Dificuldade:** 🟠 Alta

- [ ] **Achievements (Conquistas)**
  - "Primeira Coleta"
  - "Never Touch Ground" - Complete sem tocar chão
  - "SAT Hunter" - Destrua 100 SATs
  - "Weight Champion" - Colete 10.000kg
  - "Survivor" - Sobreviva 5 minutos
  - **Impacto:** 🔥🔥🔥🔥 (Motivação)
  - **Dificuldade:** 🟡 Média

- [ ] **Combo System**
  - Coletas consecutivas sem intervalo = multiplicador
  - Visual de combo na tela
  - Combo quebra se não coletar por 3 seg
  - **Impacto:** 🔥🔥🔥🔥 (Skill ceiling)
  - **Dificuldade:** 🟡 Média

### 🌟 PROGRESSÃO

- [ ] **Sistema de Níveis de Jogador**
  - XP por partida baseado em score
  - Unlock de skins, efeitos
  - **Impacto:** 🔥🔥🔥🔥🔥 (Long-term engagement)
  - **Dificuldade:** 🟠 Alta

- [ ] **Upgrade System**
  - Melhorar velocidade da nave (moedas)
  - Aumentar capacidade de carga
  - Mais vida inicial (100 → 150)
  - Alcance magnético maior
  - **Impacto:** 🔥🔥🔥🔥🔥 (Meta progression)
  - **Dificuldade:** 🟠 Alta

- [ ] **Moeda Coletável (Space Coins)**
  - Aparece raramente no mapa
  - Usada para comprar upgrades
  - Persistente entre partidas
  - **Impacto:** 🔥🔥🔥🔥 (Economia)
  - **Dificuldade:** 🟡 Média

### 🎲 VARIEDADE

- [ ] **Tipos Especiais de Lixo**
  - **Radioativo:** Vale 3x pontos, mas causa dano ao coletar
  - **Pesado:** Vale muito mas deixa nave lenta
  - **Volátil:** Explode se não coletado rápido
  - **Dourado:** Raro, vale 10x pontos
  - **Impacto:** 🔥🔥🔥🔥 (Decisões táticas)
  - **Dificuldade:** 🟡 Média

- [ ] **Tipos Especiais de SAT**
  - **SAT Rápido:** 5x velocidade, 25% dano
  - **SAT Tanque:** Lento, 75% dano, 8 hits
  - **SAT Rastreador:** Segue o jogador
  - **SAT Explosivo:** Explode em área ao destruir
  - **Impacto:** 🔥🔥🔥🔥🔥 (Variedade)
  - **Dificuldade:** 🟠 Alta

- [ ] **Eventos Temporários**
  - **Chuva de Meteoros:** Muito lixo por 10 seg
  - **Solar Storm:** Tela pisca, SATs desaparecem
  - **Gravity Well:** Tudo é puxado para baixo
  - **Impacto:** 🔥🔥🔥🔥 (Surpresa)
  - **Dificuldade:** 🟠 Alta

---

## 🎨 CATEGORIA 3: UI/UX (Interface e Experiência)

### 📊 HUD (Interface de Jogo)

- [ ] **Indicador de proximidade de SAT**
  - Seta apontando para SAT mais próximo
  - Cor: Verde (longe) → Amarelo → Vermelho (perto)
  - **Impacto:** 🔥🔥🔥🔥🔥 (Awareness)
  - **Dificuldade:** 🟡 Média

- [ ] **Minimapa**
  - Mostra posição de SATs e lixo
  - Canto superior direito
  - **Impacto:** 🔥🔥🔥 (Planejamento)
  - **Dificuldade:** 🟡 Média

- [ ] **Contador de Combo Visual**
  - Mostra combo atual em destaque
  - Animação ao atingir milestones
  - **Impacto:** 🔥🔥🔥🔥 (Motivação)
  - **Dificuldade:** 🟢 Fácil

- [ ] **Timer de Sobrevivência**
  - Quanto tempo sobreviveu
  - Exibir no Game Over
  - **Impacto:** 🔥🔥🔥 (Métricas)
  - **Dificuldade:** 🟢 Fácil

- [ ] **Indicador de Peso/Carga**
  - Barra mostrando capacidade usada
  - Fica vermelha ao sobrecarregar
  - **Impacto:** 🔥🔥🔥 (Gestão de recursos)
  - **Dificuldade:** 🟢 Fácil

- [ ] **Floating Damage Numbers**
  - Números aparecem ao receber dano
  - "-50" em vermelho ao colidir SAT
  - "-15" ao tocar chão
  - **Impacto:** 🔥🔥🔥🔥 (Clareza)
  - **Dificuldade:** 🟡 Média

### 🏠 MENUS

- [ ] **Menu Principal Melhorado**
  - Animações smooth
  - Preview de recordes
  - Botões com hover effects
  - **Impacto:** 🔥🔥🔥 (Primeira impressão)
  - **Dificuldade:** 🟡 Média

- [ ] **Tela de Estatísticas**
  - Total de lixo coletado (all-time)
  - SATs destruídos
  - Tempo total jogado
  - Mortes por tipo (SAT, Chão, Lixo)
  - **Impacto:** 🔥🔥🔥🔥 (Engagement)
  - **Dificuldade:** 🟡 Média

- [ ] **Pause Menu Funcional**
  - Continuar
  - Reiniciar
  - Opções
  - Menu Principal
  - **Impacto:** 🔥🔥🔥🔥🔥 (QoL essencial)
  - **Dificuldade:** 🟢 Fácil

- [ ] **Tela de Opções**
  - Volume Master/SFX/Music
  - Dificuldade (Fácil/Médio/Difícil)
  - Controles customizáveis
  - **Impacto:** 🔥🔥🔥🔥🔥 (Acessibilidade)
  - **Dificuldade:** 🟡 Média

- [ ] **Game Over Screen Melhorada**
  - Estatísticas da partida
  - Comparação com recorde
  - Botão "Tentar Novamente" grande
  - Compartilhar score (screenshot)
  - **Impacto:** 🔥🔥🔥🔥 (Replayability)
  - **Dificuldade:** 🟡 Média

### 🎓 TUTORIAL

- [ ] **Tutorial Interativo**
  - Primeira vez: Ensina controles
  - Coleta guiada de primeiro lixo
  - Aviso sobre SATs
  - Explica dano do chão
  - **Impacto:** 🔥🔥🔥🔥🔥 (Onboarding)
  - **Dificuldade:** 🟡 Média

- [ ] **Tips na Tela de Carregamento**
  - "Evite o chão para não receber dano!"
  - "Destrua SATs para criar mais lixo"
  - "Lixo maior vale mais pontos"
  - **Impacto:** 🔥🔥🔥 (Educação)
  - **Dificuldade:** 🟢 Fácil

---

## 🏆 CATEGORIA 4: COMPETITIVO (Leaderboards & Social)

- [ ] **Leaderboard Online Global**
  - Top 100 jogadores mundiais
  - Integração com Steam/PlayFab
  - **Impacto:** 🔥🔥🔥🔥🔥 (Competição)
  - **Dificuldade:** 🔴 Difícil

- [ ] **Leaderboard Local (Offline)**
  - Top 10 locais salvos
  - Iniciais do jogador (3 letras)
  - **Impacto:** 🔥🔥🔥🔥 (Arcade feel)
  - **Dificuldade:** 🟡 Média

- [ ] **Sistema de Replay**
  - Gravar e assistir melhores partidas
  - Compartilhar replays
  - **Impacto:** 🔥🔥🔥 (Showcase)
  - **Dificuldade:** 🔴 Difícil

- [ ] **Daily Challenge**
  - Mesma seed para todos jogadores
  - Leaderboard do dia
  - Recompensas especiais
  - **Impacto:** 🔥🔥🔥🔥🔥 (Daily engagement)
  - **Dificuldade:** 🟠 Alta

---

## ⚙️ CATEGORIA 5: SISTEMAS TÉCNICOS

### 📈 BALANCEAMENTO

- [ ] **Sistema de Dificuldade Progressiva**
  - SATs ficam mais rápidos com tempo
  - Mais SATs spawnando simultaneamente
  - Lixo mais pesado após X pontos
  - **Impacto:** 🔥🔥🔥🔥🔥 (Curva de dificuldade)
  - **Dificuldade:** 🟡 Média

- [ ] **Modo de Dificuldade Selecionável**
  - Fácil, Médio, Difícil, Insano
  - Ajusta todos parâmetros
  - Leaderboards separadas
  - **Impacto:** 🔥🔥🔥🔥 (Acessibilidade)
  - **Dificuldade:** 🟢 Fácil (já temos base)

### 🛠️ QUALIDADE DE VIDA

- [ ] **Reinício Rápido**
  - Botão R para reiniciar instantâneo
  - Sem volta ao menu
  - **Impacto:** 🔥🔥🔥🔥🔥 (Flow state)
  - **Dificuldade:** 🟢 Fácil

- [ ] **Salvar Configurações**
  - PlayerPrefs para volume, controles
  - Persistência entre sessões
  - **Impacto:** 🔥🔥🔥🔥 (UX)
  - **Dificuldade:** 🟢 Fácil

- [ ] **Controles Alternativos**
  - Suporte a Gamepad
  - Configuração de sensibilidade
  - **Impacto:** 🔥🔥🔥🔥 (Acessibilidade)
  - **Dificuldade:** 🟡 Média

### 🐛 POLISH TÉCNICO

- [ ] **Object Pooling para Tudo**
  - Pool de partículas
  - Pool de power-ups
  - Otimização de performance
  - **Impacto:** 🔥🔥🔥🔥 (Performance)
  - **Dificuldade:** 🟡 Média

- [ ] **Loading Screen**
  - Evitar freeze ao carregar
  - Tips durante loading
  - **Impacto:** 🔥🔥🔥 (Polish)
  - **Dificuldade:** 🟢 Fácil

---

## 🎨 CATEGORIA 6: CONTEÚDO (Assets Visuais)

### 🖼️ VISUAL

- [ ] **Background Parallax**
  - Camadas de estrelas se movendo
  - Terra ao fundo
  - Sensação de profundidade
  - **Impacto:** 🔥🔥🔥🔥🔥 (Imersão)
  - **Dificuldade:** 🟡 Média

- [ ] **Skins para Nave**
  - Desbloqueáveis por conquistas
  - Diferentes cores/temas
  - **Impacto:** 🔥🔥🔥🔥 (Customização)
  - **Dificuldade:** 🟡 Média

- [ ] **Diferentes Tipos Visuais de Lixo**
  - Painéis solares quebrados
  - Tanques de combustível
  - Antenas
  - Maior variedade visual
  - **Impacto:** 🔥🔥🔥 (Variedade)
  - **Dificuldade:** 🟡 Média (precisa assets)

- [ ] **Animação da Terra**
  - Terra girando ao fundo
  - Dano visual quando lixo atinge
  - **Impacto:** 🔥🔥🔥🔥 (Narrativa visual)
  - **Dificuldade:** 🟡 Média

---

## 📱 CATEGORIA 7: PLATAFORMAS E DISTRIBUIÇÃO

- [ ] **Build para WebGL**
  - Jogar no browser
  - Upload para Itch.io
  - **Impacto:** 🔥🔥🔥🔥🔥 (Alcance)
  - **Dificuldade:** 🟢 Fácil

- [ ] **Build para Android**
  - Controles touch
  - Google Play Store
  - **Impacto:** 🔥🔥🔥🔥🔥 (Mobile market)
  - **Dificuldade:** 🟡 Média

- [ ] **Build para Steam**
  - Integração Steamworks
  - Achievements Steam
  - **Impacto:** 🔥🔥🔥🔥 (PC market)
  - **Dificuldade:** 🟠 Alta

---

## 🎯 PRIORIZAÇÃO RECOMENDADA

### 🔴 PRIORIDADE MÁXIMA (Impacto Alto, Esforço Baixo)
1. ✅ **Sons básicos** (coleta, colisão, chão) - Fácil, impacto gigante
2. ✅ **Screen shake** - Muito fácil, muito impacto
3. ✅ **Pause Menu** - Essencial, fácil
4. ✅ **Reinício Rápido (R)** - Muito fácil, QoL crítico
5. ✅ **Timer de sobrevivência** - Fácil, métrica importante
6. ✅ **Power-up de Health** - Médio, game changer

### 🟠 PRIORIDADE ALTA (Próximos Passos)
7. ✅ **Sistema de Power-ups** (Shield, Speed, Magnet)
8. ✅ **Background Parallax** - Visual impact
9. ✅ **Efeitos de partículas** (explosão SAT, coleta)
10. ✅ **Indicador de proximidade SAT**
11. ✅ **Combo System**
12. ✅ **Leaderboard Local**

### 🟡 PRIORIDADE MÉDIA (Depois do Core)
13. Tutorial Interativo
14. Achievements
15. Modo de dificuldade selecionável
16. Estatísticas detalhadas
17. Tipos especiais de lixo/SAT
18. Build WebGL

### 🟢 PRIORIDADE BAIXA (Long-term)
19. Sistema de progressão/upgrades
20. Leaderboard online
21. Daily challenges
22. Mobile port
23. Steam release

---

## 📊 QUICK WINS (Rápido e Efetivo)

**Implementar em 1-2 horas cada:**

1. 🔊 Som de coleta (+ asset gratuito)
2. 📳 Screen shake em colisões
3. ⏸️ Pause menu básico
4. 🔄 Botão R para restart
5. ⏱️ Timer de sobrevivência
6. 💥 Flash branco em hit
7. 🎯 Floating damage numbers
8. ⭐ Pulsação de vida baixa
9. 📝 Tips na tela de carregamento
10. 🎨 Sprite rotation baseada em movimento

**Total: ~10-20 horas para transformar completamente o game feel!**

---

## 🚀 SUGESTÃO DE SPRINT

### SPRINT 1: Polish Básico (1 semana)
- [ ] Sons (coleta, colisão, chão, vida baixa)
- [ ] Screen shake
- [ ] Pause menu
- [ ] Reinício rápido
- [ ] Flash de dano

### SPRINT 2: Juice & Feedback (1 semana)
- [ ] Partículas (explosão, coleta, trail)
- [ ] Floating damage numbers
- [ ] Background parallax
- [ ] Pulsação de vida
- [ ] Timer e stats no Game Over

### SPRINT 3: Gameplay Expansion (2 semanas)
- [ ] 3 Power-ups (Health, Shield, Magnet)
- [ ] Combo system
- [ ] Indicador de proximidade SAT
- [ ] Leaderboard local

### SPRINT 4: Content & Polish (2 semanas)
- [ ] Tutorial
- [ ] Achievements básicos
- [ ] Modos de dificuldade
- [ ] Opções (volume, controles)
- [ ] Build WebGL

---

## 💡 DICA FINAL

**Ordem de implementação recomendada:**
1. **Audio primeiro** - Maior impacto com menor esforço
2. **Screen effects** - Rápido e efetivo
3. **Power-ups** - Adiciona profundidade
4. **Polish visual** - Partículas e animações
5. **Content** - Variedade e replayability

**Foco em "Game Feel" antes de adicionar features complexas!**

---

Quer que eu implemente alguma dessas melhorias agora? 🚀
