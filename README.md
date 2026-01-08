# Listae ✅

**Listae** é uma API REST para gerenciamento de tarefas (to‑do). Foi construída com ASP.NET Core e Entity Framework Core.

---

## 🔧 Resumo

- **Tecnologias:** .NET 10, ASP.NET Core, Entity Framework Core
- **Banco de dados:** configurável via `appsettings.json` (provider configurado no `AppDbContext`)
- **Objetivo:** CRUD de tarefas e autenticação seguindo princípios SOLID

---

## ▶️ Como rodar localmente

Pré-requisitos:
- .NET 10 SDK (instalável em https://dotnet.microsoft.com)
- (Opcional) `dotnet-ef` para gerenciar migrações

Passos:

1. Preencher as configurações do banco de dados e chave jwt em `appsettings.json`. Considerar variável de ambiente ao realizar deploy.

2. Restaurar e compilar:

```bash
dotnet restore
```

```bash
dotnet build
```

3. Atualizar / configurar a string de conexão em `appsettings.json` (ex.: SQL Server, SQLite ou outro provider suportado).

4. Aplicar migrações (se necessário):

```bash
dotnet ef database update
```

5. Rodar a aplicação:

```bash
dotnet run
```

A API estará disponível por padrão em `https://localhost:5050` ou conforme a configuração de `launchSettings.json`.

---

## 📁 Estrutura principal

- `Controllers/` - controladores da API (`AuthController`, `TarefaController`)
- `Data/AppDbContext.cs` - contexto do EF Core
- `DTOs/` - objetos de transferência
- `Models/` - entidades (ex.: `Tarefa`, `Usuario`)
- `Services/` - regras de negócio e abstrações
- `Migrations/` - migrações do EF Core

---

## 🚀 Endpoints principais

- `POST /auth/register` - registrar usuário
- `POST /auth/login` - autenticar e obter token
- `GET /tarefa` - listar tarefas
- `GET /tarefa/{id}` - obter tarefa por id
- `POST /tarefa` - criar tarefa
- `PUT /tarefa/{id}` - atualizar tarefa
- `DELETE /tarefa/{id}` - excluir tarefa

(Consulte os DTOs em `DTOs/` para os formatos de requisição/resposta.)

---