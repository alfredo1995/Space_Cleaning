# 🏆 Sistema de Leaderboard

## Visão Geral

Sistema completo de ranking dos melhores jogadores com entrada de nome e persistência de dados.

## Funcionalidades

- ✅ Entrada de nome do jogador ao terminar o jogo
- ✅ Salvamento automático das pontuações no leaderboard
- ✅ Ranking TOP 10 melhores jogadores
- ✅ Persistência usando PlayerPrefs (dados salvos entre sessões)
- ✅ Interface visual com cores para posições (Ouro, Prata, Bronze)
- ✅ Sistema só aparece se a pontuação for TOP 10

## Arquivos Criados

### Scripts

- **`LeaderboardEntry.cs`** - Classe que representa uma entrada (nome, pontuação, data)
- **`LeaderboardData.cs`** - Classe container com lista de entradas e métodos de ordenação
- **`LeaderboardManager.cs`** - Gerenciador singleton de save/load do leaderboard
- **`LeaderboardUI.cs`** - Interface visual do ranking
- **`GameOverUI.cs`** - *Atualizado* para incluir entrada de nome

## Como Funciona

### 1. Fim do Jogo

Quando o tempo acaba:
1. **GameOver()** é chamado
2. Sistema verifica se a pontuação é TOP 10
3. Se SIM → Mostra painel de entrada de nome
4. Se NÃO → Não mostra nada

### 2. Entrada de Nome

- Campo de texto com limite de 15 caracteres
- Aceita apenas letras e números (Alphanumeric)
- Botão "CONFIRMAR" envia o nome
- Se deixar vazio, salva como "Jogador"

### 3. Salvamento

```csharp
LeaderboardManager.Instance.AddScore(playerName, score);
```

- Adiciona nova entrada à lista
- Ordena por maior pontuação
- Mantém apenas TOP 10
- Salva em JSON no PlayerPrefs
- Chave: `"LeaderboardData"`

### 4. Visualização do Ranking

```csharp
LeaderboardUI.ShowLeaderboard();
```

- Mostra painel com TOP 10
- Cores especiais:
  - 🥇 **1º lugar** - Dourado
  - 🥈 **2º lugar** - Prateado
  - 🥉 **3º lugar** - Bronze
  - 4º-10º - Branco

## Estrutura de Dados

### LeaderboardEntry
```csharp
public class LeaderboardEntry
{
    public string playerName;   // Nome do jogador
    public float score;          // Pontuação em KG
    public string date;          // Data/hora do registro
}
```

### Exemplo de Dados Salvos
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

## Estrutura de UI

```
Canvas_Gameplay/UI/GameOverPanel/Container/
├── NameInputPanel (desativado por padrão)
│   ├── TxtLabel ("Digite seu nome:")
│   ├── InputField
│   │   ├── TextArea
│   │   │   ├── Text (texto digitado)
│   │   │   └── Placeholder ("Nome do Jogador...")
│   │   └── BtnSubmit ("CONFIRMAR")
```

## API Pública

### LeaderboardManager

```csharp
// Adicionar pontuação
LeaderboardManager.Instance.AddScore("NOME", 100.5f);

// Obter leaderboard
LeaderboardData data = LeaderboardManager.Instance.GetLeaderboard();

// Verificar se é TOP 10
bool isTop = LeaderboardManager.Instance.IsTopScore(100.5f);

// Obter posição no ranking
int rank = LeaderboardManager.Instance.GetRank(100.5f);

// Limpar todos os dados
LeaderboardManager.Instance.ClearLeaderboard();
```

### LeaderboardUI

```csharp
// Mostrar ranking (pausa o jogo)
LeaderboardUI.ShowLeaderboard();

// Esconder ranking (despausa o jogo)
LeaderboardUI.HideLeaderboard();
```

## Configuração na Cena

### 1. Criar LeaderboardManager GameObject

```
Hierarchy > Create Empty
Nome: "LeaderboardManager"
Add Component: LeaderboardManager
```

### 2. Criar Leaderboard Panel UI

```
Canvas_Gameplay > Create > UI > Panel
Nome: "LeaderboardPanel"
Add Component: LeaderboardUI
Configurar referências no Inspector
```

### 3. Configurar GameOverUI

```
Container > GameOverUI (Inspector)
- Player Name Input: /.../ NameInputPanel/InputField
- Name Input Panel: /.../ NameInputPanel
```

## Integração com Game Over

O sistema está integrado automaticamente:

1. **TimeVictory** chama **WinLose.GameOver()**
2. **WinLose** ativa o **GameOverPanel**
3. **GameOverUI.OnEnable()** verifica se é TOP 10
4. Se SIM → Mostra **NameInputPanel**
5. Jogador digita nome e clica **CONFIRMAR**
6. **GameOverUI.OnSubmitName()** salva no leaderboard
7. **NameInputPanel** é escondido

## Botão Ver Ranking

Para adicionar um botão que mostra o ranking:

```csharp
// No Inspector do botão
onClick -> LeaderboardUI.ShowLeaderboard
```

## Resetar Leaderboard

Para desenvolvimento/testes:

```csharp
// Adicionar em algum script de debug
if (Input.GetKeyDown(KeyCode.R))
{
    LeaderboardManager.Instance.ClearLeaderboard();
    Debug.Log("Leaderboard resetado!");
}
```

Ou no Console do Unity:
```csharp
PlayerPrefs.DeleteKey("LeaderboardData");
PlayerPrefs.Save();
```

## Personalização

### Mudar Máximo de Entradas

Em `LeaderboardManager.cs`:
```csharp
if (entries.Count > 10)  // Mudar para 5, 20, etc
```

### Mudar Limite de Caracteres do Nome

No Inspector do `InputField`:
```
TMP Input Field > Character Limit: 15
```

### Cores do Ranking

Em `LeaderboardUI.CreateEntryUI()`:
```csharp
if (rank == 1) {
    entryText.color = new Color(1f, 0.84f, 0f);  // Dourado
}
```

## Troubleshooting

### Nome não aparece
- Verifique se `LeaderboardManager` está na cena
- Verifique referências no Inspector do `GameOverUI`

### Dados não salvam
- Verifique Console por erros de serialização
- `PlayerPrefs.Save()` está sendo chamado?

### Ranking vazio
- Pontuação foi > 0?
- `LeaderboardManager.Instance` existe?

### Painel não aparece
- Pontuação está no TOP 10?
- `IsTopScore()` retorna true?

## Próximos Passos

1. ⬜ Adicionar botão "VER RANKING" no Game Over
2. ⬜ Adicionar botão "VER RANKING" no menu principal
3. ⬜ Adicionar animação ao mostrar ranking
4. ⬜ Destacar jogador atual no ranking
5. ⬜ Adicionar opção de deletar dados

---

**Versão:** 1.0  
**Última atualização:** Janeiro 2025
