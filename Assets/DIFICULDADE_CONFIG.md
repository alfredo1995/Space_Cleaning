# ⚙️ Configuração de Dificuldade do Jogo

## 🎯 Mudanças Aplicadas - PERFIL DIFÍCIL

Aumentei significativamente a dificuldade do jogo! Agora está muito mais desafiador:

### Valores Atuais (DIFÍCIL)

| Parâmetro | Valor Antigo | Valor Novo | Impacto |
|-----------|--------------|------------|---------|
| **loseLifePercent** | 30% | **50%** | ⚠️ **2 colisões com SAT = Game Over** |
| **timeToSpawn** | 1 seg | **8 seg** | SATs aparecem mais frequentemente |
| **speed** | 1 | **2.5** | SATs se movem 2.5x mais rápido |
| **amountDebris** | 5 | **8** | 60% mais lixo quando SAT explode |

### 💀 Como Isso Afeta o Jogador

**Antes:**
- Precisava colidir **4 vezes** com SAT para morrer
- SATs eram lentos e fáceis de desviar
- Menos lixo na tela

**Agora:**
- **2 colisões** com SAT = Game Over! 💀
- SATs são **2.5x mais rápidos** - muito mais difícil desviar
- **8 SATs** na tela criando mais caos
- Quando explode um SAT, **8 debris** aparecem (mais obstáculos)

---

## 📊 Outros Perfis de Dificuldade Disponíveis

Se você quiser ajustar a dificuldade, use os valores abaixo no arquivo:
`/Assets/Config/DebrisDragonConfig.asset`

### 🟢 FÁCIL - Para Iniciantes
```
life: 100
loseLifePercent: 20      // 5 colisões com SAT para morrer
timeToSpawn: 15          // SATs aparecem devagar
speed: 1                 // SATs lentos
amountDebris: 3          // Pouco lixo
```

### 🟡 MÉDIO - Balanceado
```
life: 100
loseLifePercent: 33      // 3 colisões com SAT para morrer
timeToSpawn: 10          // SATs aparecem moderadamente
speed: 1.5               // SATs moderados
amountDebris: 5          // Lixo moderado
```

### 🔴 DIFÍCIL - Atual (Aplicado)
```
life: 100
loseLifePercent: 50      // 2 colisões com SAT para morrer
timeToSpawn: 8           // SATs aparecem frequentemente
speed: 2.5               // SATs rápidos
amountDebris: 8          // Muito lixo
```

### 💀 EXTREMO - Modo Hardcore
```
life: 100
loseLifePercent: 80      // 1 colisão + 1 toque = morte
timeToSpawn: 5           // SATs aparecem muito rápido
speed: 3.5               // SATs muito rápidos
amountDebris: 10         // Lixo extremo
```

### 🔥 INSANO - Quase Impossível
```
life: 100
loseLifePercent: 100     // 1 colisão = MORTE INSTANTÂNEA
timeToSpawn: 3           // SATs constantes
speed: 4                 // SATs super rápidos
amountDebris: 12         // Caos total
```

---

## 🎮 Como Ajustar a Dificuldade

### Método 1: Pelo Unity Inspector (Recomendado)
1. No Unity, navegue até `/Assets/Config/DebrisDragonConfig.asset`
2. Clique no arquivo para abrir no Inspector
3. Ajuste os valores:
   - **Lose Life Percent**: Quanto maior, mais dano por colisão
   - **Time To Spawn**: Quanto menor, mais SATs aparecem
   - **Speed**: Quanto maior, mais rápidos os SATs
   - **Amount Debris**: Quanto maior, mais lixo na tela

### Método 2: Programaticamente
Use o Bezi para aplicar um perfil:

**Para MÉDIO:**
```typescript
createOrUpdateScriptableObject({
  assetPath: '/Assets/Config/DebrisDragonConfig.asset',
  scriptableObject: {
    scriptableObjectType: 'GameConfigSO',
    props: {
      life: 100,
      loseLifePercent: 33,
      timeToSpawn: 10,
      speed: 1.5,
      amountDebris: 5
    }
  }
});
```

---

## 📝 Entendendo os Parâmetros

### life (Vida do Jogador)
- **Padrão:** 100
- Vida total do jogador
- Recomendo manter em 100 e ajustar o dano

### loseLifePercent (Dano por Colisão com SAT)
- **Fórmula:** `dano = (loseLifePercent / 100) * life`
- **Exemplo:** 50% de 100 = 50 de dano
- **Impacto direto:** Quanto maior, menos colisões para morrer

### timeToSpawn (Intervalo entre SATs)
- Tempo em **segundos** entre criação de novos SATs
- **Menor valor** = mais SATs na tela = mais difícil

### speed (Velocidade dos SATs)
- Multiplicador de velocidade de movimento dos SATs
- **Maior valor** = SATs mais rápidos = mais difícil desviar

### amountDebris (Lixo ao Destruir SAT)
- Quantidade de debris criados quando SAT explode
- **Maior valor** = mais obstáculos na tela

---

## ⚠️ Dano do Lixo (Garbage)

O dano do lixo é baseado na **massa do Rigidbody2D** de cada objeto.
Isso é definido em cada prefab de lixo individual.

### Como Aumentar Dano do Lixo:
1. Navegue até `/Assets/Prefabs/lixo/OnGame/`
2. Selecione um prefab de lixo (ex: `lixo_01.prefab`)
3. No Inspector, encontre o componente **Rigidbody2D**
4. Aumente o valor de **Mass** (ex: de 0.5 para 2.0)
5. Repita para todos os prefabs de lixo

**Valores Sugeridos de Mass:**
- **Fácil:** 0.5 - 1.0
- **Médio:** 1.0 - 2.0
- **Difícil:** 2.0 - 5.0
- **Extremo:** 5.0 - 10.0

---

## 🧪 Testando a Dificuldade

Após ajustar, teste o jogo e verifique:
- ✅ É possível sobreviver por pelo menos 30 segundos?
- ✅ É desafiador mas não frustrante?
- ✅ Os jogadores morrem em situações justas?
- ✅ Há tempo para reagir aos SATs?

Se for **muito fácil:** Aumente `loseLifePercent` e `speed`
Se for **muito difícil:** Diminua `loseLifePercent` e aumente `timeToSpawn`

---

## 📌 Notas Importantes

1. **Balanceamento é iterativo:** Teste e ajuste gradualmente
2. **Considere o público:** Jogadores casuais vs hardcore
3. **Feedback visual:** Certifique-se que o jogador vê claramente os SATs
4. **Curva de dificuldade:** Considere aumentar dificuldade ao longo do tempo
5. **Diversão > Dificuldade:** Difícil deve ser desafiador, não frustrante

---

**Arquivo de configuração:** `/Assets/Config/DebrisDragonConfig.asset`
**Perfil atual aplicado:** 🔴 **DIFÍCIL**
