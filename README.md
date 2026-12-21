# fcg-notifications-function

Notificacoes da plataforma **FIAP Cloud Games (FCG) - Fase 3**, como **funcao serverless**: Azure Functions em container, acionada diretamente pelas mensagens do RabbitMQ e escalada pelo **KEDA** de 0 a 3 Pods. Sem mensagens na fila, nenhum Pod fica rodando.

Substitui o microsservico [`fcg-notifications-api`](https://github.com/sampaiobrenner/fcg-notifications-api) da Fase 2. Os contratos (eventos e filas) vem do [`fcg-contracts`](https://github.com/sampaiobrenner/fcg-contracts) e o ambiente completo sobe pelo [`fcg-orchestration`](https://github.com/sampaiobrenner/fcg-orchestration).

## Funcoes

| Funcao | Evento | Fila | O que faz |
|---|---|---|---|
| `WelcomeUserFunction` | `UserCreatedEvent` | `notifications.user-created` | Grava ou atualiza o usuario em `known_users` e envia o e-mail de boas-vindas |
| `NotifyPaymentFunction` | `PaymentProcessedEvent` | `notifications.payment-processed` | `Approved`: envia a confirmacao de compra. `Rejected`: apenas registra no log |

O envio e simulado, com log no console:

```
E-mail enviado para ada@fcg.dev | Assunto: Bem-vindo(a) a FIAP Cloud Games! | Ola Ada, sua conta foi criada com sucesso. Aproveite o catalogo de jogos!
```

## Como funciona

```
UsersAPI / PaymentsAPI -> RabbitMQ (exchange -> fila) -> KEDA ve a fila e sobe um Pod -> funcao -> MongoDB + log
```

- **Mensagem:** as APIs publicam com MassTransit, que embrulha o evento em um envelope JSON. A funcao le o campo `message` (`MassTransitEnvelope`) e nao depende do MassTransit para consumir.
- **Filas:** o trigger nao cria as filas. Elas e seus bindings precisam existir antes da funcao subir.
- **Falha:** o trigger entrega a mensagem de novo imediatamente, ate 5 tentativas, e depois a descarta. Isso cobre o caso do pagamento chegar pouco antes do cadastro. Nao ha fila de erro.
- **Evento repetido:** um `EventId` ja registrado em `email_log` nao gera outro e-mail.
- **Escala:** o KEDA consulta as filas a cada 5s. O Pod sai 60s depois da ultima atividade.

## MongoDB (`fcg_notifications`)

| Colecao | Campos |
|---|---|
| `known_users` | `_id` (id do usuario), `name`, `email`, `updatedAt` |
| `email_log` | `_id`, `eventId`, `kind` (`Welcome` ou `PurchaseConfirmed`), `toEmail`, `subject`, `sentAt` |

`PaymentProcessedEvent` nao traz nome nem e-mail. Por isso a funcao guarda os usuarios em `known_users`, sem chamar a UsersAPI. Sao documentos simples, lidos por chave e sem relacionamentos, o que combina com um banco de documentos.

## Configuracao

| Variavel | Exemplo |
|---|---|
| `RabbitMqConnection` | `amqp://fcg:fcg@rabbitmq:5672` |
| `ConnectionStrings__Mongo` | `mongodb://mongo:27017/fcg_notifications` |
| `Messaging__Queues__NotificationsUserCreated` | `notifications.user-created` |
| `Messaging__Queues__NotificationsPaymentProcessed` | `notifications.payment-processed` |

## Estrutura

```
src/
  Fcg.Notifications.Domain/          Regras de negocio
  Fcg.Notifications.Application/     Casos de uso (MediatR): WelcomeUser e NotifyPayment
  Fcg.Notifications.Infrastructure/  MongoDB e envio de e-mail (log)
  Fcg.Notifications.Function/        Funcoes (triggers do RabbitMQ) e host.json
test/
  Fcg.Notifications.UnitTests/
  Fcg.Notifications.IntegrationTests/  MongoDB real via Testcontainers (requer Docker)
k8s/
  configmap.yaml, secret.yaml, deployment.yaml
  keda/scaledobject.yaml             Regra de escala de 0 a 3 Pods
```

## Executando

Container, com RabbitMQ (e as filas criadas) e MongoDB na maquina:

```bash
docker build -t fcg-notifications-function .
docker run --rm --network host \
  -e RabbitMqConnection=amqp://fcg:fcg@localhost:5672 \
  -e ConnectionStrings__Mongo=mongodb://localhost:27017/fcg_notifications \
  -e Messaging__Queues__NotificationsUserCreated=notifications.user-created \
  -e Messaging__Queues__NotificationsPaymentProcessed=notifications.payment-processed \
  fcg-notifications-function
```

Kubernetes, com RabbitMQ e MongoDB ja no namespace:

```bash
kubectl apply --server-side -f https://github.com/kedacore/keda/releases/download/v2.21.2/keda-2.21.2-core.yaml
kubectl apply -f k8s/ -f k8s/keda/
kubectl get pods -l app=notifications-function -w
```

Cadastre um usuario na UsersAPI: um Pod sobe, registra o e-mail no log e some depois de cerca de um minuto.

## Testes

```bash
dotnet test
```

## CI/CD

Todo PR compila, testa e constroi a imagem. Push na `main` e tags `v*` publicam `ghcr.io/sampaiobrenner/fcg-notifications-function` pelo workflow reutilizavel do `fcg-orchestration`.
