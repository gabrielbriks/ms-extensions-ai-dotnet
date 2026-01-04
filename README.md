# MsExtensionAi (exemplo)

Projeto de estudo para experimentar `Microsoft.Extensions.AI` com um cliente local (Ollama) ou OpenAI.

Objetivo: servir como exemplo mínimo para entender como montar endpoints que chamam um modelo de chat.
Endpoints disponíveis:
  - `GET /` — health check (retorna "API is running").
  - `POST /` — envia o prompt simples como texto: `{ "prompt": "..." }`.
  - `POST /v2` — envia mensagens com roles (System + User) sem cache.
  - `POST /v3` — idem `/v2`, mas usando um cliente com cache em memória (apenas demonstração).

Como executar:

1. Atualize a constante `openAiKey` em `Program.cs` ou ajuste para ler de variáveis/secret manager.
2. Rode:

```bash
dotnet run
```

3. Faça requisições para `http://localhost:5132` (veja `MsExtentionAi.http` para exemplos).

Este repositório é apenas um projeto de aprendizado.