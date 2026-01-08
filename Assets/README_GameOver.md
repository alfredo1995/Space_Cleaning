# Sistema de Game Over - Derbis

## 📋 Resumo
Sistema completo de Game Over implementado com:
- ✅ Tela de Game Over ao fim do tempo
- ✅ Sistema de restart do jogo
- ✅ Salvamento automático da melhor pontuação
- ✅ Indicação visual de novo recorde

## 🎮 Como Funciona

### Timer
- **Duração**: 120 segundos (2 minutos)
- **Localização**: Topo da tela durante o jogo
- **Formato**: MM:SS (exemplo: 02:00)
- **Quando acaba**: Automaticamente aciona o Game Over

### Game Over
Quando o tempo termina:
1. O jogo pausa (Time.timeScale = 0)
2. Salva a pontuação atual se for novo recorde
3. Exibe tela com:
   - Pontuação final
   - Melhor recorde
   - Indicador de novo recorde (se aplicável)
   - Botões de Reiniciar e Sair

### Sistema de Pontuação
- **Salva automaticamente** usando PlayerPrefs
- **Persiste** entre sessões do jogo
- **Compara** pontuação atual com recorde
- **Exibe** mensagem especial quando quebra recorde

## 📁 Scripts Criados/Atualizados

### Novos Scripts
1. **GameOverUI.cs** - Gerencia UI do painel de Game Over
2. **MainMenuUI.cs** - Funções auxiliares de menu

### Scripts Atualizados
1. **TimeVictory.cs** - Timer melhorado com formato MM:SS
2. **WinLose.cs** - Gerencia estados Win/Lose/GameOver
3. **RecordManager.cs** - Sistema de salvamento de recordes

## 🎨 Elementos de UI

### Painel de Game Over
```
CanvasGameOver
└── GameOverPanel
    ├── TxtGameOverTitle ("TEMPO ESGOTADO!")
    ├── TxtCurrentScore (Pontuação final)
    ├── TxtHighScore (Melhor recorde)
    ├── TxtNewRecord (Aparece só em novo recorde)
    ├── BtnRestart (Botão verde - Reinicia o jogo)
    └── BtnQuit (Botão vermelho - Sai do jogo)
```

### Timer no Jogo
```
Canvas_Gameplay/UI
└── Timer (Topo da tela, formato 02:00)
```

## ⚙️ Configuração no Inspector

### RecordManager
- `recordDisplay`: /Canvas_Gameplay/UI/WeightCounterActual/RecordText
- `currentScoreDisplay`: /CanvasGameOver/GameOverPanel/TxtCurrentScore
- `_weightCounter`: /Canvas_Gameplay/UI

### TimeVictory (em RecordManager)
- `timeToWin`: 120 (segundos)
- `timerText`: /Canvas_Gameplay/UI/Timer

### WinLose (em GameController)
- `gameOverPanel`: /CanvasGameOver

### GameOverUI (em GameOverPanel)
- `finalScoreText`: /CanvasGameOver/GameOverPanel/TxtCurrentScore
- `highScoreText`: /CanvasGameOver/GameOverPanel/TxtHighScore
- `newRecordText`: /CanvasGameOver/GameOverPanel/TxtNewRecord

## 🎯 Como Testar

1. **Inicie o jogo** no Unity
2. **Colete lixo** para aumentar sua pontuação
3. **Aguarde o timer** chegar a zero
4. **Verifique** a tela de Game Over:
   - Mostra sua pontuação final
   - Mostra o melhor recorde
   - Se bateu o recorde, aparece "✨ NOVO RECORDE! ✨"
5. **Clique em REINICIAR** para jogar novamente
6. **Tente bater** seu próprio recorde!

## 🔧 Personalização

### Ajustar Tempo do Jogo
Em `RecordManager` → componente `TimeVictory`:
- Altere `timeToWin` (em segundos)
- Ex: 180 = 3 minutos, 60 = 1 minuto

### Resetar Recorde
Para resetar o recorde salvo durante desenvolvimento:
```csharp
PlayerPrefs.DeleteKey("HighScoreWeight");
PlayerPrefs.Save();
```

### Cores dos Botões
- **BtnRestart**: Verde (0.2, 0.8, 0.3)
- **BtnQuit**: Vermelho (0.8, 0.2, 0.2)

## 📊 Salvamento de Dados

Os dados são salvos usando **PlayerPrefs**:
- **Chave**: "HighScoreWeight"
- **Valor**: Float (pontuação em KG)
- **Local**: Registro do Windows / PlayerPrefs do Unity
- **Persistência**: Mesmo após fechar o jogo

## ✨ Recursos Implementados

- [x] Timer com contagem regressiva
- [x] Game Over ao fim do tempo
- [x] Salvamento automático de recorde
- [x] Tela de Game Over completa
- [x] Botão de Restart funcional
- [x] Botão de Sair funcional
- [x] Indicador visual de novo recorde
- [x] Formatação MM:SS do timer
- [x] Pausar jogo durante Game Over

## 🎉 Pronto para Jogar!

O sistema está completamente implementado e funcional. Bom jogo!
