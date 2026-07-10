# EstacionamentoBaratao 🚗

Sistema web para controle de estacionamento com registro de entrada e saída de veículos, cálculo automático de valores e tabela de preços parametrizável por vigência.

## 🛠️ Tecnologias Utilizadas

- **Linguagem:** C# 12
- **Framework:** ASP.NET Core MVC (.NET 8)
- **ORM:** Entity Framework Core
- **Banco de Dados:** SQLite
- **Consultas:** LINQ
- **Padrões de Projeto:** Repository Pattern, MVC, Service Layer

## 📋 Funcionalidades

- Registro de entrada e saída de veículos por placa
- Tabela de preços com controle de vigência (data início e fim)
- Cálculo automático do valor a pagar:
  - Até 30 minutos: metade do valor da hora inicial
  - Hora adicional com tolerância de 10 minutos por hora
- Busca de veículo por placa

## 🚀 Como Instalar e Usar

### Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Instalação

1. Clone o repositório:
```bash
git clone https://github.com/SEU_USUARIO/EstacionamentoBaratao.git
cd EstacionamentoBaratao
```

2. Restaure os pacotes:
```bash
dotnet restore
```

3. Crie o banco de dados:
```bash
dotnet ef database update
```

4. Execute o projeto:
```bash
dotnet run
```

5. Acesse no navegador:
```
http://localhost:5096
```

## 📁 Estrutura do Projeto

```
EstacionamentoCarro/
├── Controllers/        # Lógica de requisições (MVC)
├── Models/             # Entidades do domínio
├── Data/               # Contexto do banco de dados
├── Repositories/       # Repository Pattern
├── Services/           # Regras de negócio
├── Views/              # Telas HTML
└── Program.cs
```

---

> This is a challenge by [Coodesh](https://coodesh.com/)
