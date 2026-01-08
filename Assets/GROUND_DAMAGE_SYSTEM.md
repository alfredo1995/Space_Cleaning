# ⚠️ Sistema de Dano no Chão - Ground Damage

## 🎯 Objetivo

Tornar o jogo mais desafiador forçando o jogador a **SEMPRE ficar no ar**! Tocar no chão causa dano contínuo, punindo jogadores que não gerenciam bem o movimento.

---

## 🔴 Como Funciona

### Dano Contínuo
- **Quando o jogador toca o chão:** Começa a receber dano
- **Dano aplicado:** **15 pontos por segundo**
- **Efeito visual:** O sprite do jogador fica **vermelho** enquanto toca o chão
- **Para o dano:** Basta sair do chão (voar para cima)

### Mecânica Punitiva
```
Toca o Chão → Sprite Vermelho → 15 dano/segundo → Morte em ~6.6 segundos
```

Com **100 de vida total** e **15 de dano por segundo**:
- **~6.6 segundos** tocando o chão = Game Over
- Combinado com colisões de satélites (50 dano) = morte muito mais rápida!

---

## ⚙️ Configuração Atual

### Parâmetros no Componente `/Canvas_Gameplay/Player`

| Parâmetro | Valor | Descrição |
|-----------|-------|-----------|
| **Damage Per Second** | 15 | Dano aplicado a cada segundo no chão |
| **Ground Tag** | "Untagged" | Tag do objeto que é considerado chão |
| **Life UI** | `/Canvas_Gameplay/UI` | Referência ao sistema de vida |
| **Damage Color** | Vermelho | Cor do sprite quando no chão |
| **Show Debug Logs** | true | Mostra logs no Console |

---

## 🎮 Impacto no Gameplay

### ANTES (Sem Ground Damage)
- ✅ Jogador podia ficar parado no chão sem punição
- ✅ Estratégia "segura" de ficar em baixo
- ✅ Dificuldade apenas de colisões com SATs e lixo

### AGORA (Com Ground Damage)
- 🔴 **Tocar o chão = dano contínuo!**
- 🔴 **Impossível ficar parado** - precisa sempre se mover
- 🔴 **Gestão constante de altitude** - skill crucial
- 🔴 **Pressão adicional** - evitar chão + SATs + lixo
- 🔴 **Combos mortais:**
  - Colidir com SAT (50) + Ficar no chão 3 seg (45) = 95 de dano!
  - 1 SAT + 4 seg no chão = Game Over!

---

## 💡 Estratégias Para o Jogador

### Dicas de Sobrevivência
1. **Mantenha-se no ar constantemente** - Use os controles para hover
2. **Fique na parte superior da tela** - Mais seguro
3. **Toque o chão apenas brevemente** - Se precisar, saia RÁPIDO
4. **Observe a cor do sprite** - Vermelho = PERIGO!
5. **Gerencie a vida cuidadosamente** - Todo dano conta agora

### Punições Combinadas
```
CENÁRIO 1: Colisão + Chão
- Colide com SAT: -50 HP (resta 50)
- Cai no chão 3 seg: -45 HP
- GAME OVER!

CENÁRIO 2: Múltiplas Quedas
- 2 segundos no chão: -30 HP
- 2 segundos no chão: -30 HP
- 3 segundos no chão: -45 HP
- GAME OVER! (105 de dano)

CENÁRIO 3: Combo Mortal
- 1 colisão SAT: -50 HP
- 4 segundos no chão: -60 HP
- GAME OVER INSTANTÂNEO!
```

---

## 🔧 Ajustes de Dificuldade

Se quiser modificar a intensidade do dano:

### No Unity Inspector:
1. Selecione `/Canvas_Gameplay/Player`
2. Encontre o componente **Ground Damage**
3. Ajuste **Damage Per Second**

### Perfis Recomendados:

#### 🟢 FÁCIL - Aviso Leve
```
Damage Per Second: 5
Tempo até morte: ~20 segundos
Uso: Jogadores iniciantes
```

#### 🟡 MÉDIO - Desafiador
```
Damage Per Second: 10
Tempo até morte: ~10 segundos
Uso: Jogadores intermediários
```

#### 🔴 DIFÍCIL - Atual (Aplicado)
```
Damage Per Second: 15
Tempo até morte: ~6.6 segundos
Uso: Jogadores experientes
```

#### 💀 EXTREMO - Punitivo
```
Damage Per Second: 25
Tempo até morte: ~4 segundos
Uso: Modo hardcore
```

#### 🔥 INSANO - Morte Instantânea
```
Damage Per Second: 50
Tempo até morte: ~2 segundos
Uso: Desafio extremo
```

---

## 🎨 Feedback Visual

### Indicadores para o Jogador:

1. **Cor do Sprite**
   - Normal: Cor original
   - No chão: **Vermelho** (r:1.0, g:0.3, b:0.3)

2. **Barra de Vida**
   - Diminui visualmente enquanto no chão

3. **Console (Debug)**
   - "Jogador tocou no chão! Começando dano contínuo"
   - "Aplicando 15 de dano por estar no chão!"
   - "Jogador saiu do chão! Parando dano"

---

## 📋 Detalhes Técnicos

### Script: `/Assets/Scripts/Hover/GroundDamage.cs`

**Componentes Usados:**
- `OnCollisionEnter2D` - Detecta quando toca o chão
- `OnCollisionStay2D` - Mantém detecção enquanto no chão
- `OnCollisionExit2D` - Detecta quando sai do chão
- `Update` - Aplica dano a cada segundo

**Sistema de Dano:**
```csharp
// Timer acumula deltaTime
damageTimer += Time.deltaTime;

// A cada 1 segundo completo
if (damageTimer >= 1f)
{
    ApplyDamage(damagePerSecond);  // Aplica 15 de dano
    damageTimer = 0f;               // Reseta timer
}
```

**Detecção de Chão:**
- Por padrão usa **Tag** "Untagged"
- Pode ser configurado para usar **Layer** em vez de Tag
- Qualquer GameObject com a tag/layer configurada é considerado chão

---

## ⚠️ Notas Importantes

1. **Compatibilidade com Colisões**
   - Sistema funciona em paralelo com dano de SATs e lixo
   - Todos os danos são cumulativos

2. **Performance**
   - Script otimizado - só aplica dano a cada 1 segundo
   - Não causa lag ou problemas de performance

3. **Debug Logs**
   - Atualmente ativados (`showDebugLogs: true`)
   - Desative em produção para melhor performance
   - Útil para testar e balancear dificuldade

4. **Ajustes em Runtime**
   - Valores podem ser ajustados no Inspector mesmo com jogo rodando
   - Útil para testes de balanceamento

---

## 🧪 Como Testar

1. **Inicie o jogo**
2. **Deixe o jogador cair no chão**
3. **Observe:**
   - Sprite fica vermelho
   - Console mostra "Jogador tocou no chão!"
   - Barra de vida diminui a cada segundo
   - Após ~6.6 segundos, Game Over
4. **Teste combinações:**
   - Colidir com SAT + cair no chão
   - Múltiplas quedas curtas
   - Ficar muito tempo no chão

---

## 🎯 Resultado Esperado

### Experiência do Jogador:
- ✅ **Mais desafiador** - Precisa gerenciar altitude constantemente
- ✅ **Mais dinâmico** - Não pode ficar parado
- ✅ **Mais skill-based** - Requer controle preciso
- ✅ **Mais tenso** - Múltiplas fontes de perigo
- ✅ **Mais recompensador** - Scores altos são conquistas reais

### Curva de Aprendizado:
1. **Iniciantes:** Vão morrer no chão várias vezes
2. **Intermediários:** Aprendem a evitar o chão
3. **Avançados:** Dominam controle de altitude
4. **Experts:** Nunca tocam o chão

---

## 📊 Estatísticas de Dano

### Dano Total em Diferentes Tempos no Chão:

| Tempo | Dano Acumulado | Vida Restante | Status |
|-------|----------------|---------------|---------|
| 1 seg | 15 | 85 | 🟢 Seguro |
| 2 seg | 30 | 70 | 🟡 Atenção |
| 3 seg | 45 | 55 | 🟠 Perigo |
| 4 seg | 60 | 40 | 🔴 Crítico |
| 5 seg | 75 | 25 | 💀 Quase Morto |
| 6 seg | 90 | 10 | 💀 Morte Iminente |
| 6.6 seg | 100 | 0 | ☠️ GAME OVER |

### Combos com Colisões SAT (50 dano cada):

| Combinação | Dano Total | Resultado |
|------------|------------|-----------|
| 1 SAT + 4 seg chão | 110 | ☠️ Morte |
| 2 SATs | 100 | ☠️ Morte |
| 1 SAT + 3 seg chão | 95 | 🔴 5 HP |
| 1 SAT + 2 seg chão | 80 | 🔴 20 HP |

---

**Sistema implementado e ativo! O jogo agora é MUITO mais desafiador!** 🔥
