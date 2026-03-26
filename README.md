# 🧮 Calculadora

Uma calculadora funcional implementada em **C#** e **HTML/CSS/JavaScript**. Realiza operações básicas de soma, subtração, multiplicação e divisão com interface moderna estilo Windows 11.

## 📁 Arquivos

- **Calculator.cs** — Lógica backend em C# com a classe `Calculator`
- **index.html** — Interface frontend com HTML, CSS e JavaScript

## 🎯 Funcionalidades

### Operações suportadas:
- ➕ Adição
- ➖ Subtração
- ✖️ Multiplicação
- ➗ Divisão (com proteção contra divisão por zero)
- ➗ Cálculo de porcentagens
- ➕/➖ Inversão de sinal
- 🔄 Cálculos encadeados

### Recursos adicionais:
- **Interface responsiva** — Estilo visual moderno inspirado no Windows 11
- **Suporte a teclado** — Números, operadores, Enter, Backspace, Esc
- **Display duplo** — Mostra expressão + número atual
- **Tratamento de erros** — Mensagem clara para operações inválidas
- **Formatação inteligente** — Limita casas decimais automaticamente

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

// Teste com divisão por zero
try {
    double resultado = calc.Calcular(10, 0, "/");
}
catch (DivideByZeroException ex) {
    Console.WriteLine(ex.Message); // "Erro: Não é possível dividir por zero!"
}
```

## 📚 Paradigmas

- **Programação Orientada a Objetos (POO)** — Uso de classes em C#
- **Programação Funcional** — Funções puras em JavaScript
- **Tratamento de Exceções** — Validação de entrada

## 🛠️ Tecnologias

- **C# 9+**
- **HTML5**
- **CSS3** (com Flexbox e Grid)
- **JavaScript (ES6+)**
- **Google Fonts (Outfit)**

## 📝 Exemplos

### Cálculos simples:
- 5 + 3 = 8
- 10 - 4 = 6
- 7 × 8 = 56
- 24 ÷ 3 = 8

### Cálculos encadeados:
- 5 + 3 × 2 = (5 + 3 = 8) × 2 = 16

### Porcentagens:
- 200 + 10% = 220

## 📄 Licença

Projeto educacional para fins de aprendizado em **Paradigmas de Linguagem Python**.

---

**Desenvolvido como parte dos estudos de paradigmas de programação.**
