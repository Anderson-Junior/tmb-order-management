# OrderManagement – Sistema de Gerenciamento de Pedidos

## Descrição

Este sistema foi desenvolvido para gerenciar o cadastro e processamento de pedidos. A aplicação utiliza uma arquitetura limpa (**Clean Architecture**) para garantir organização, separação de responsabilidades e facilidade de manutenção. O sistema persiste dados em um banco PostgreSQL, acessível via container Docker, e utiliza Azure Service Bus para processamento assíncrono de pedidos através de um worker em .NET.

O fluxo do sistema é: quando um pedido é cadastrado, ele é salvo no banco local e enviado para uma fila no Azure Service Bus. Um serviço worker escuta a fila, processa o pedido alterando seu status e grava o histórico de status na base local.

---

## Funcionalidades

- **Cadastro de Pedidos**
  - Endpoint para criar pedidos com validações de dados.
- **Consulta de Pedido por Id**
  - Consulta específica de um pedido pelo identificador.
- **Listagem de Todos os Pedidos**
  - Endpoint para listar todos os pedidos cadastrados.
- **Processamento Assíncrono de Pedidos**
  - Worker escutando mensagens na fila do Azure Service Bus, atualizando status para `Processing` e depois para `Finished`.
- **Histórico de Status**
  - Registro detalhado das mudanças de status de cada pedido.
- **Tratamento robusto de erros**
  - Validação, logging e tentativas para falhas no banco e na fila.

---

## Tecnologias Utilizadas

- [.NET 8](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- PostgreSQL (Rodando em Docker)
- Docker / Docker Compose
- Entity Framework Core
- Azure Service Bus
- Swagger (OpenAPI)
- React com Vite e Tailwind CSS (front-end)
- Clean Architecture
- Repository Pattern

---

## Estrutura do Projeto (Clean Architecture)

| Projeto                           | Descrição                                                       |
|-----------------------------------|-----------------------------------------------------------------|
| OrderManagementAPI.Api            | Endpoints da API, interface com o cliente, configuração geral.  |
| OrderManagementAPI.Application    | Serviços de aplicação, lógica de negócio, interfaces.           |
| OrderManagementAPI.Domain         | Entidades de domínio, regras de negócio e modelagem.            |
| OrderManagementAPI.Infrastructure | Persistência, repositórios, serviços externos e infraestrutura. |
| OrderManagementAPI.Worker         | Serviço Worker .NET que processa mensagens da fila.             |
| OrderManagementAPI.React          | Front-end React para cadastro e visualização de pedidos.        |

---

## Como Executar o Projeto

### 1. Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) instalado.
- Docker e Docker Compose instalados e em execução.
- Node.js e npm instalados para rodar o front-end React.

### 2. Subir Banco de Dados e pgAdmin com Docker

- Abra um terminal na pasta raiz do projeto onde está o arquivo `docker-compose.yml`.
- Execute o comando:
  *docker-compose up -d*
  
- Isso irá levantar:
- Container PostgreSQL na porta 5432
- Container pgAdmin na porta 8080 para gerenciamento visual do banco

### 3. Configurando a Connection String

- No arquivo `appsettings.json`, utilize a seguinte connection string (ou ajuste conforme necessário):

`"Host=localhost;Port=5432;Database=tmbOrderManagement;Username=postgres;Password=Password123!;"`

### Configuração do Azure Service Bus

Para que o processamento assíncrono de pedidos funcione corretamente, é necessário configurar o Azure Service Bus:

1. Crie uma instância do Azure Service Bus na sua conta Azure. Consulte a documentação oficial para auxiliar nesse processo:  
   [Criar namespace do Azure Service Bus](https://learn.microsoft.com/pt-br/azure/service-bus-messaging/service-bus-create-namespace-portal).

2. Após criar o namespace, gere uma **Connection String** com permissões para envio e recebimento de mensagens (por exemplo, usando a policy `RootManageSharedAccessKey`).

3. Crie uma fila chamada `orders` dentro do namespace do Service Bus:
   - No portal Azure, acesse o namespace criado.
   - Navegue até **Filas** (Queues) no menu lateral.
   - Clique em **+ Adicionar fila** (Add queue).
   - Defina o nome da fila como `orders`.
   - Configure opções conforme necessário e clique em **Criar** (Create).

4. No arquivo `appsettings.json` da aplicação, preencha a chave `"AzureServiceBus"` com a sua connection string, por exemplo:

`"AzureServiceBus": "Endpoint=sb://<seu-namespace>.servicebus.windows.net/;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=<sua-chave>"`;

### 4. Executando o Projeto

- No terminal, execute:
  *dotnet run --project OrderManagementAPI.Api*

- Em outro terminal, execute:
  *dotnet run --project OrderManagementAPI.Worker*
  
- Ou, se preferir, você pode abrir o projeto no **Visual Studio 2022** e executar diretamente pela interface gráfica clicando no botão de **Play** (Iniciar Depuração) na barra superior.
- Necessário configurar a inicialização com multiplos projetos, para que o visual estudio inicie a API e WORKER.

- Na primeira inicialização:
  - O banco de dados será criado automaticamente (via migrations EF Core).

### 5. Acessando a API

- Acesse a documentação Swagger em: 
  - [http://localhost:7102/swagger/index.html](http://localhost:7102/swagger/index.html) (ajuste a porta se necessário)

### 6. Executar Front-end React

- Navegue até a pasta do front-end React.
- Execute:
  *npm install* e *npm run dev*

- A aplicação web estará disponível no endereço exibido pelo comando Vite (ex: http://localhost:3000).

---

## Observações

- O `CorrelationId` das mensagens enviadas para o Azure Service Bus é configurado igual ao `OrderId`.
- O fluxo de status do pedido segue as transições válidas: `Pending` → `Processing` → `Finished`.
- Logs detalhados são registrados para facilitar a identificação de erros, incluindo falhas na comunicação com a fila.
- O banco é automaticamente criado e migrado sem necessidade de intervenção manual.

---

## Contato

- Desenvolvedor: Anderson
- [Send email](mailto:ander.lemos.jr@gmail.com) 
