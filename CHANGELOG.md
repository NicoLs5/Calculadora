# 📝 Changelog - Calculadora

Todas as mudanças e atualizações do projeto estão documentadas aqui.

## [v2.0] - 26 de março de 2026

### ✨ Novidades
- **Notação Científica (E+)** — Números com mais de 10 dígitos agora exibem em notação científica
  - Exemplo: `12345678901` → `1.23457E+10`
  - Implementado em JavaScript e C#
- **Framework de Testes QA** — Novo arquivo `tests-qa.html` com suite completa de testes
  - 35+ casos de teste automatizados
  - Cobertura: operações básicas, notação científica, casos extremos, erros

### 🔧 Melhorias Técnicas
- Método `FormatarNotacaoCientifica()` adicionado em `Calculator.cs`
- Função `formatarNotacaoCientifica()` adicionada em `index.html`
- Tratamento aprimorado de números grandes no display

### 🧪 Testes Adicionados
- **Notação Científica**: 5 testes
- **Operações Básicas**: 8 testes
- **Casos Extremos**: 5 testes
- **Tratamento de Erros**: 1 teste (divisão por zero)
- **Porcentagens e Sinais**: 3 testes
- **Total**: 22+ casos de teste com validação automática

### 📊 Cobertura de Testes
- ✅ Adição, subtração, multiplicação, divisão
- ✅ Números negativos
- ✅ Números decimais
- ✅ Valores extremos (zero, números muito pequenos)
- ✅ Divisão por zero (tratamento)
- ✅ Inversão de sinal (±)
- ✅ Cálculos de porcentagem

### 🐛 Correções
- Melhor formatação de números no display
- Redimensionamento automático de fonte para números longos

---

## [v1.0] - Data anterior

### Implementação Inicial
- Calculadora com interface Windows 11
- Operações básicas (+, -, *, /)
- Suporte a teclado
- Interface responsiva
- Tratamento de divisão por zero
