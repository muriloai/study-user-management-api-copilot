# User Management API | API de gerenciamento de usuários

API de estudo em ASP.NET Core com .NET 8 para gerenciamento de usuários com operações CRUD, validação de dados e pipeline de middleware (tratamento de erros, autenticação por token e log de requisições).

**Repositório:** [github.com/muriloai/study-user-management-api-copilot](https://github.com/muriloai/study-user-management-api-copilot)

## O que o projeto demonstra

- **Endpoints CRUD em `/api/users`**  
  `GET`, `GET /{id}`, `POST`, `PUT /{id}`, `DELETE /{id}` com lista em memória e busca opcional por `?search=`.

- **Validação de entrada**  
  `DataAnnotations` no modelo `User` (`[Required]`, `[StringLength]`, `[EmailAddress]`) e verificação de e-mail duplicado (`409 Conflict`).

- **Pipeline de middleware**
  1. `ErrorHandlingMiddleware`  
     Captura exceções não tratadas e retorna JSON `500`.

  2. `TokenAuthenticationMiddleware`  
     Valida `Authorization: Bearer <token>` nas rotas `/api/*`.

  3. `RequestResponseLoggingMiddleware`  
     Registra método, rota, status code e duração em ms.

## Como executar

Requisitos: .NET SDK 8.0 ou superior.

```bash
git clone https://github.com/muriloai/study-user-management-api-copilot.git
cd study-user-management-api-copilot
dotnet restore UserManagementApi.slnx
dotnet run --project src/UserManagementApi/UserManagementApi.csproj
```

Para rodar os testes:

```bash
dotnet test UserManagementApi.slnx
```

Token padrão configurado em `appsettings.json` para testes locais:

```text
Authorization: Bearer dev-secret-token-2025
```

Você também pode testar pelo arquivo [UserManagementApi.http](src/UserManagementApi/UserManagementApi.http) ou pelo Swagger (`/swagger`).

## Como o Copilot apoiou este desenvolvimento

Durante o projeto, o Microsoft Copilot foi utilizado como ferramenta de apoio ao desenvolvimento, mantendo as decisões de arquitetura, regras de negócio e revisão final sob minha responsabilidade:

- **Estruturação e validação**  
  Sugeriu a base inicial do modelo `User` com `DataAnnotations` e o esqueleto dos endpoints CRUD no `UsersController`, que foram ajustados ao fluxo e às respostas esperadas pela API.

- **Depuração**  
  Auxiliou na revisão dos fluxos de erro e casos de borda, como retorno `404` para IDs inexistentes, `400` para dados inválidos e `409` para e-mails duplicados.

- **Middleware**  
  Apoiou a escrita e a organização da ordem do pipeline (`ErrorHandlingMiddleware` -> `TokenAuthenticationMiddleware` -> `RequestResponseLoggingMiddleware`), validando o comportamento esperado em cada camada.
