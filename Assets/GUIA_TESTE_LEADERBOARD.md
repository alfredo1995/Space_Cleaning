# 🎮 Guia de Teste - Sistema de Leaderboard

## ✅ Sistema Instalado com Sucesso!

Todos os componentes foram criados e conectados na cena **Scene.Game.Debris**.

## 🎯 Como Testar

### 1️⃣ Teste Básico - Primeira Vez

1. **Pressione Play** no Unity Editor
2. **Jogue normalmente** até o tempo acabar
3. Ao terminar o jogo:
   - Se sua pontuação for **maior que zero** (TOP 10 vazio)
   - Aparecerá o painel **"🏆 NOVO RECORDE! Digite seu nome:"**
4. **Digite seu nome** (até 15 caracteres)
5. Clique em **CONFIRMAR**
6. O nome será salvo no leaderboard!

### 2️⃣ Ver o Ranking

Após salvar pelo menos uma pontuação:

1. No **GameOverPanel**, clique no botão **"🏆 VER RANKING"**
2. Aparecerá o painel com o **TOP 10**
3. Cores especiais:
   - 🥇 **1º lugar** - Dourado
   - 🥈 **2º lugar** - Prateado  
   - 🥉 **3º lugar** - Bronze
4. Clique em **FECHAR** para voltar

### 3️⃣ Testar Ranking Completo

Para testar o sistema completo:

1. **Jogue 10+ vezes** com pontuações diferentes
2. Tente fazer:
   - Pontuações altas (aparecem no topo)
   - Pontuações baixas (não aparecem se já tiver TOP 10)
3. Verifique se:
   - Apenas as **10 melhores** aparecem
   - Estão **ordenadas** (maior para menor)
   - **Cores corretas** (ouro, prata, bronze)

### 4️⃣ Verificar Persistência

1. **Jogue** e salve algumas pontuações
2. **Feche** o Unity Editor completamente
3. **Reabra** o projeto
4. **Pressione Play** novamente
5. Clique em **"VER RANKING"**
6. ✅ **Os dados devem estar lá!** (salvos em PlayerPrefs)

## 🎨 O Que Foi Criado

### Hierarquia da Cena

```
Canvas_Gameplay/UI/
├── GameOverPanel/Container/
│   ├── NameInputPanel (painel de entrada de nome)
│   │   ├── TxtLabel
│   │   ├── InputField (campo de texto)
│   │   │   └── TextArea
│   │   │       ├── Text
│   │   │       └── Placeholder
│   │   └── BtnSubmit
│   │       └── Text (TMP)
│   └── BtnViewLeaderboard (botão ver ranking)
│       └── Text (TMP)
│
└── LeaderboardPanel (painel do ranking)
    └── Container
        ├── TxtTitle ("🏆 TOP 10 MELHORES 🏆")
        ├── ScrollView
        │   └── Viewport
        │       └── Content (entradas são criadas aqui)
        └── BtnClose
            └── Text (TMP)

LeaderboardManager (na raiz da cena)
```

### Scripts

- ✅ `LeaderboardEntry.cs` - Dados de uma entrada
- ✅ `LeaderboardData.cs` - Lista e ordenação
- ✅ `LeaderboardManager.cs` - Save/Load (Singleton)
- ✅ `LeaderboardUI.cs` - Interface visual do ranking
- ✅ `GameOverUI.cs` - Atualizado com entrada de nome

## 🔧 Configurações no Inspector

### GameOverUI (Container)
- **Player Name Input:** `.../NameInputPanel/InputField` ✅
- **Name Input Panel:** `.../NameInputPanel` ✅

### LeaderboardUI (LeaderboardPanel)
- **Leaderboard Panel:** `.../LeaderboardPanel` ✅
- **Entries Container:** `.../Content` ✅
- **Title Text:** `.../TxtTitle` ✅

### Botões Conectados
- **BtnSubmit** → `GameOverUI.OnSubmitName()` ✅
- **BtnViewLeaderboard** → `LeaderboardUI.ShowLeaderboard()` ✅
- **BtnClose** → `LeaderboardUI.HideLeaderboard()` ✅

## 🐛 Troubleshooting

### ❌ Painel de Nome Não Aparece

**Possível causa:** Pontuação muito baixa ou ranking já tem 10 melhores pontuações.

**Solução:**
- Tente fazer uma pontuação alta
- Ou limpe o leaderboard (veja abaixo)

### ❌ Ranking Vazio ao Abrir

**Possível causa:** Nenhuma pontuação foi salva ainda.

**Solução:**
- Jogue pelo menos uma vez
- Digite um nome e confirme

### ❌ Dados Não Persistem

**Possível causa:** PlayerPrefs não está salvando.

**Solução:**
- Verifique Console por erros
- No Windows: `HKEY_CURRENT_USER\Software\[CompanyName]\[ProductName]`
- No Mac: `~/Library/Preferences/com.[CompanyName].[ProductName].plist`

### 🗑️ Limpar Leaderboard (Reset)

Para testes, você pode resetar o ranking de 3 formas:

#### Opção 1: Pelo Console do Unity
```csharp
PlayerPrefs.DeleteKey("LeaderboardData");
PlayerPrefs.Save();
```

#### Opção 2: Criar Script de Debug
Adicione este código em algum script:
```csharp
void Update()
{
    if (Input.GetKeyDown(KeyCode.R) && Input.GetKey(KeyCode.LeftShift))
    {
        LeaderboardManager.Instance.ClearLeaderboard();
        Debug.Log("🗑️ Leaderboard resetado!");
    }
}
```
Depois pressione **Shift+R** durante o jogo.

#### Opção 3: Menu Tools
Crie este script em `/Assets/Editor/LeaderboardTools.cs`:
```csharp
using UnityEditor;
using UnityEngine;

public class LeaderboardTools
{
    [MenuItem("Tools/Leaderboard/Clear All Data")]
    public static void ClearLeaderboard()
    {
        PlayerPrefs.DeleteKey("LeaderboardData");
        PlayerPrefs.Save();
        Debug.Log("🗑️ Leaderboard limpo!");
    }
}
```
Depois vá em **Tools > Leaderboard > Clear All Data**

## 🎯 Próximos Passos (Opcional)

- [ ] Adicionar animação ao mostrar/esconder painéis
- [ ] Destacar a pontuação do jogador atual no ranking
- [ ] Adicionar data/hora de cada pontuação
- [ ] Adicionar botão "VER RANKING" no menu principal
- [ ] Adicionar som ao salvar nova pontuação
- [ ] Exportar/importar dados do leaderboard

## 📊 Estrutura de Dados

Os dados são salvos em **PlayerPrefs** com a chave `"LeaderboardData"` no formato JSON:

```json
{
  "entries": [
    {
      "playerName": "JOAO",
      "score": 125.5,
      "date": "15/01/2025 14:30"
    },
    {
      "playerName": "MARIA",
      "score": 98.3,
      "date": "15/01/2025 13:15"
    }
  ]
}
```

## ✨ Recursos Implementados

- ✅ Entrada de nome com limite de 15 caracteres
- ✅ Validação Alphanumeric (apenas letras e números)
- ✅ Salvamento automático em PlayerPrefs
- ✅ TOP 10 melhores pontuações
- ✅ Ordenação automática (maior → menor)
- ✅ Cores especiais para 1º, 2º e 3º lugares
- ✅ Pausa do jogo ao ver ranking (Time.timeScale = 0)
- ✅ Persistência entre sessões
- ✅ Interface responsiva com ScrollView
- ✅ Botão "VER RANKING" no Game Over

---

**Bom teste! 🎮🏆**

Se encontrar algum problema, verifique o Console do Unity para mensagens de erro.
