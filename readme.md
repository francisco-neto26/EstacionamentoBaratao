# EstacionamentoBaratao

Sistema web para controle de estacionamento com registro de entrada e saída de veículos, cálculo automático de valores e tabela de preços parametrizável por vigência.

## Tecnologias Utilizadas

- **Linguagem:** C# 12
- **Framework:** ASP.NET Core MVC (.NET 8)
- **ORM:** Entity Framework Core
- **Banco de Dados:** SQLite
- **Consultas:** LINQ
- **Padrões de Projeto:** Repository Pattern, MVC, Service Layer, ViewModels

## Funcionalidades

- Registro de entrada e saída de veículos por placa (suporta formatos AAA-1111 e AAA-1A11)
- Tabela de preços com controle de vigência (data início e fim)
- Histórico de alterações e auditoria de tabelas de preço
- Bloqueio de segurança que impede a exclusão de tabelas de preços com veículos vinculados
- Cálculo automático do valor a pagar:
  - Até 30 minutos: metade do valor da hora inicial
  - Hora adicional com tolerância de 10 minutos para cada hora
- Painel de dashboard com estatísticas do dia (veículos ativos, faturamento, total de atendimentos)
- Busca de veículo por placa no histórico

## Como Instalar e Usar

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

## 📸 Telas do Sistema

Veja abaixo as capturas de tela da aplicação em funcionamento:

### Dashboard (Painel Principal)
![Dashboard](telas/dashboard.png)

### Registrar Entrada
![Registrar Entrada](telas/registrar_entrada.png)

### Registrar Saída (Resumo de Permanência e Cobrança)
![Registrar Saída](telas/registrar_saida.png)

### Tabela de Preços (Parametrização)
![Tabela de Preços](telas/tabela_preco.png)

### Histórico de Alterações de Preço (Auditoria)
![Histórico da Tabela](telas/hist_tabela.png)

### Histórico Geral (Busca por Placa)
![Histórico Geral](telas/historico.png)

## Estrutura do Projeto

```
EstacionamentoBaratao/
├── Controllers/   # Controladores MVC (EstacionamentoController, TabelaPrecoController)
├── Models/        # Entidades do domínio (RegistroVeiculo, TabelaPreco, HistoricoTabelaPreco)
├── Data/          # Contexto de persistência do EF Core (EstacionamentoContext)
├── Repositories/  # Camada de persistência (RegistroVeiculoRepository, TabelaPrecoRepository)
├── Service/       # Camada de lógica de negócio (CalculadoraDePreco)
├── ViewModels/    # Modelos para agregação de dados nas Views
├── Views/         # Interfaces em HTML/Razor
├── wwwroot/       # Recursos estáticos (site.css, scripts, bibliotecas)
├── telas/         # Imagens das telas do sistema documentadas no README
└── Program.cs     # Configuração e inicialização da aplicação
```

---

> This is a challenge by [Coodesh](https://coodesh.com/)
