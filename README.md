# 🧮 Calculadora

Uma calculadora funcional implementada em **C#** e **HTML/CSS/JavaScript**. Realiza operações básicas de soma, subtração, multiplicação e divisão com interface moderna estilo Windows 11.

## 📁 Arquivos

- **Calculator.cs** — Lógica backend em C# com a classe `Calculator`
- **index.html** — Interface frontend com HTML, CSS e JavaScript
- **tests-qa.html** — Suite completa de testes QA (22+ casos de teste)
- **CHANGELOG.md** — Histórico de versões e atualizações
- **README.md** — Este arquivo

## 🎯 Funcionalidades

### Operações suportadas:
- ➕ Adição
- ➖ Subtração
- ✖️ Multiplicação
- ➗ Divisão (com proteção contra divisão por zero)
- ➗ Cálculo de porcentagens
- ➕/➖ Inversão de sinal
- 🔄 Cálculos encadeados
- 🔢 **Notação Científica (E+)** — Números com 10+ dígitos em formato E+

### Recursos adicionais:
- **Interface responsiva** — Estilo visual moderno inspirado no Windows 11
- **Suporte a teclado** — Números, operadores, Enter, Backspace, Esc
- **Display duplo** — Mostra expressão + número atual
- **Tratamento de erros** — Mensagem clara para operações inválidas
- **Formatação inteligente** — Limita casas decimais automaticamente
- **Notação científica automática** — Para números muito grandes

## 🚀 Como usar

### Frontend (HTML/CSS/JavaScript)

1. Abra `index.html` em um navegador web
2. Clique nos botões ou use o teclado para inserir operações
3. Pressione `=` ou `Enter` para calcular

**Atalhos do teclado:**
- `0-9` → Dígitos
- `+ - * /` → Operadores
- `Enter` ou `=` → Calcular
- `Backspace` → Apagar dígito
- `Esc` → Limpar tudo (C)

### Backend (C#)

```csharp
Calculator calc = new Calculator();

// Soma
double resultado = calc.Calcular(10, 5, "+");  // 15

// Divisão
double resultado = calc.Calcular(20, 4, "/");  // 5

// Notação científica
string formatado = calc.FormatarNotacaoCientifica(12345678901);  // "1.23457E+10"

// Teste com divisão por zero
try {
    double resultado = calc.Calcular(10, 0, "/");
}
catch (DivideByZeroException ex) {
    Console.WriteLine(ex.Message); // "Erro: Não é possível dividir por zero!"
}
```

## 🧪 Testes QA

Acesse `tests-qa.html` para executar a suite completa de testes automatizados.

### Cobertura de Testes (22+ casos):
- ✅ **Notação Científica** (5 testes)
  - Números sem E+ (< 10 dígitos)
  - Números com E+ (> 10 dígitos)
  - Números negativos
  - Decimais com E+
  
- ✅ **Operações Básicas** (8 testes)
  - Soma, subtração, multiplicação, divisão
  - Números positivos e negativos
  
- ✅ **Casos Extremos** (5 testes)
  - Zero + zero
  - Números muito pequenos
  - Multiplicação/divisão por 1
  - Números negativos
  
- ✅ **Tratamento de Erros** (1 teste)
  - Divisão por zero
  
- ✅ **Porcentagens e Sinais** (3 testes)
  - Inversão de sinal
  - Cálculos percentuais

## 📊 Exemplos

### Cálculos simples:
- 5 + 3 = 8
- 10 - 4 = 6
- 7 × 8 = 56
- 24 ÷ 3 = 8

### Cálculos encadeados:
- 5 + 3 × 2 = (5 + 3 = 8) × 2 = 16

### Porcentagens:
- 200 + 10% = 220

### Notação Científica:
- 99999999999 = `1E+11`
- 12345678901 = `1.23457E+10`
- -987654321910 = `-9.87654E+11`

## 📚 Paradigmas

- **Programação Orientada a Objetos (POO)** — Uso de classes em C#
- **Programação Funcional** — Funções puras em JavaScript
- **Tratamento de Exceções** — Validação de entrada
- **Testes Automatizados** — Framework QA integrado

## 🛠️ Tecnologias

- **C# 9+**
- **HTML5**
- **CSS3** (com Flexbox e Grid)
- **JavaScript (ES6+)**
- **Google Fonts (Outfit)**

## 📄 Licença

Projeto educacional para fins de aprendizado em **Paradigmas de Linguagem Python**.

---

**Desenvolvido como parte dos estudos de paradigmas de programação.**

**Versão Atual**: v2.0 (26 de março de 2026)
