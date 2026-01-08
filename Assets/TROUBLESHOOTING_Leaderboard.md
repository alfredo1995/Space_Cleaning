# 🐛 Troubleshooting - Leaderboard

## 🔍 Sistema de Debug Ativado

Adicionei logs detalhados e comandos de teste. Siga este guia:

## 📋 Passo a Passo para Resolver

### 1️⃣ Teste com Dados Manuais

1. **Pressione Play** no Unity
2. **Durante o jogo**, pressione a tecla **T**
3. Isso adiciona 3 pontuações de teste automaticamente
4. Verifique o **Console** - deve aparecer:
```
[LeaderboardManager] AddScore chamado: TESTE1 - 100.0 KG
[LeaderboardManager] Nova entrada criada: TESTE1 - 100.0 KG - 15/01/2025 15:30
[LeaderboardManager] Entrada adicionada. Total agora: 1
[LeaderboardManager] Leaderboard salvo. JSON: {...}
[LeaderboardManager] ✅ Nova pontuação adicionada: TESTE1 - 100.0 KG
```

### 2️⃣ Verificar Dados Salvos

1. **Durante o jogo**, pressione a tecla **Y**
2. Isso mostra todos os dados do leaderboard no Console:
```
[DEBUG] ===== DADOS DO LEADERBOARD =====
[DEBUG] Total de entradas: 3
[DEBUG] 1º - TESTE1 - 100.0 KG - 15/01/2025 15:30
[DEBUG] 2º - TESTE2 - 85.5 KG - 15/01/2025 15:30
[DEBUG] 3º - TESTE3 - 72.3 KG - 15/01/2025 15:30
[DEBUG] ===================================
```

### 3️⃣ Ver no Ranking

1. **Abra o painel Game Over** (termine o jogo ou pause)
2. Clique no botão **"🏆 VER RANKING"**
3. Verifique o **Console** - deve aparecer:
```
[LeaderboardUI] ShowLeaderboard chamado
[LeaderboardUI] LeaderboardManager encontrado. Limpando entradas antigas...
[LeaderboardUI] Populando leaderboard...
[LeaderboardUI] Populando leaderboard com 3 entradas
[LeaderboardUI] Criando entrada 1: TESTE1 - 100.0 KG
[LeaderboardUI] Entrada criada: 1º     TESTE1              100.0 KG
[LeaderboardUI] Criando entrada 2: TESTE2 - 85.5 KG
...
[LeaderboardUI] Ativando painel...
[LeaderboardUI] Pausando jogo (Time.timeScale = 0)
```

### 4️⃣ Limpar Leaderboard

Se quiser resetar tudo:
1. **Durante o jogo**, pressione **Shift + R**
2. Isso limpa todos os dados
3. Console mostra:
```
[DEBUG] ===== LIMPANDO LEADERBOARD =====
[LeaderboardManager] Leaderboard resetado
[DEBUG] ===== LEADERBOARD LIMPO =====
```

## 🎮 Teclas de Atalho

| Tecla | Ação |
|-------|------|
| **T** | Adiciona 3 pontuações de teste |
| **Y** | Mostra dados do leaderboard no Console |
| **Shift + R** | Limpa todos os dados do leaderboard |

## ❌ Problemas Comuns

### Problema: "LeaderboardManager não encontrado!"

**Causa:** GameObject `/LeaderboardManager` não está na cena ou script não está anexado.

**Solução:**
1. Na Hierarchy, procure por `LeaderboardManager`
2. Se não existir, crie:
   - Clique direito na Hierarchy
   - Create Empty
   - Nome: `LeaderboardManager`
   - Add Component: `LeaderboardManager`

### Problema: "leaderboardPanel é null!"

**Causa:** Referências não conectadas no Inspector.

**Solução:**
1. Selecione `/Canvas_Gameplay/UI/LeaderboardPanel`
2. No Inspector, componente `LeaderboardUI`:
   - **Leaderboard Panel:** Arraste `/Canvas_Gameplay/UI/LeaderboardPanel`
   - **Entries Container:** Arraste `/Canvas_Gameplay/UI/LeaderboardPanel/Container/ScrollView/Viewport/Content`
   - **Title Text:** Arraste `/Canvas_Gameplay/UI/LeaderboardPanel/Container/TxtTitle`

### Problema: Ranking vazio mas Console mostra entradas

**Causa:** TextMeshProUGUI não está sendo criado corretamente.

**Solução:**
1. Pressione **T** para adicionar dados de teste
2. Pressione **Y** para verificar se os dados existem
3. Clique em **VER RANKING**
4. Verifique o Console por erros
5. Se nada aparecer, verifique:
   - A cor do texto (pode estar invisível)
   - O tamanho do Container (ScrollView/Viewport/Content)
   - Se o VerticalLayoutGroup está configurado

### Problema: Nome não salva ao digitar

**Causa:** Referências do `GameOverUI` não conectadas.

**Solução:**
1. Selecione `/Canvas_Gameplay/UI/GameOverPanel/Container`
2. No Inspector, componente `GameOverUI`:
   - **Player Name Input:** Arraste `NameInputPanel/InputField`
   - **Name Input Panel:** Arraste `NameInputPanel`

## 🔧 Verificação Manual

Execute estes passos para verificar se está tudo ok:

### Passo 1: Hierarchy
```
✅ LeaderboardManager (raiz)
   └── LeaderboardManager (script)
   └── LeaderboardDebug (script)

✅ Canvas_Gameplay/UI/LeaderboardPanel
   └── LeaderboardUI (script)
   └── Referências conectadas no Inspector

✅ Canvas_Gameplay/UI/GameOverPanel/Container
   └── GameOverUI (script)
   └── NameInputPanel existe
   └── BtnViewLeaderboard existe
```

### Passo 2: Inspector - LeaderboardUI

Selecione `LeaderboardPanel`, verifique:
- ✅ Leaderboard Panel: LeaderboardPanel
- ✅ Entries Container: Content
- ✅ Title Text: TxtTitle
- ⚠️ Entry Prefab: (None) - OK, é criado dinamicamente

### Passo 3: Inspector - GameOverUI

Selecione `GameOverPanel/Container`, verifique:
- ✅ Final Score Text: conectado
- ✅ High Score Text: conectado
- ✅ Player Name Input: InputField
- ✅ Name Input Panel: NameInputPanel

### Passo 4: PlayerPrefs

Para ver os dados salvos:

**Windows:**
- `regedit`
- `HKEY_CURRENT_USER\Software\[CompanyName]\Derbis`
- Procure por chave `LeaderboardData`

**Mac:**
- Terminal: `defaults read com.[CompanyName].Derbis`

## 📊 Análise de Logs

Se pressionar **T** e **Y**, você deve ver no Console:

✅ **Bom (funcionando):**
```
[LeaderboardManager] AddScore chamado: TESTE1 - 100.0 KG
[LeaderboardManager] Leaderboard salvo. JSON: {"entries":[...]}
[DEBUG] Total de entradas: 3
```

❌ **Ruim (com problema):**
```
[DEBUG] LeaderboardManager não encontrado!
```
ou
```
[DEBUG] Total de entradas: 0
```

## 🎯 Próximos Passos

Depois de testar com as teclas T e Y:

1. **Se aparecer os dados no Console** mas não na UI:
   - Problema é no `LeaderboardUI.CreateEntryUI()`
   - Verifique o Container (Content) no Inspector
   - Verifique se o VerticalLayoutGroup está habilitado

2. **Se NÃO aparecer os dados no Console**:
   - Problema é no `LeaderboardManager.AddScore()`
   - Verifique se o LeaderboardManager existe na cena
   - Verifique logs de erro no Console

3. **Se funcionar com T mas não ao jogar**:
   - Problema é no `GameOverUI.OnSubmitName()`
   - Verifique se o botão está conectado
   - Verifique referências do GameOverUI no Inspector

---

**Teste agora usando as teclas T e Y e me avise o que aparece no Console! 🐛🔍**
