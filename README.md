Se você está buscando vagas para desenvolvedor .NET, estas são as habilidades técnicas mais solicitadas atualmente no mercado brasileiro, especialmente para níveis júnior, pleno e sênior.
Linguagem e Plataforma
C#
.NET (6, 7, 8 e 9)
ASP.NET Core
.NET Framework (para manutenção de sistemas legados)
LINQ
Programação Orientada a Objetos (POO)
Generics
Delegates e Events
Reflection
Async/Await
Collections
Garbage Collection
Desenvolvimento Web
ASP.NET Core MVC
ASP.NET Core Web API
REST APIs
Minimal APIs
Swagger / OpenAPI
Autenticação JWT
OAuth2
OpenID Connect
Identity
SignalR
Banco de Dados
SQL Server
PostgreSQL
MySQL
Oracle
SQLite
Conhecimentos:
SQL
Procedures
Views
Triggers
Índices
Normalização
Transações
ORM
Entity Framework Core
Entity Framework
Dapper
NHibernate (menos comum)
Front-end
Muito solicitado juntamente com .NET:
HTML5
CSS3
JavaScript
TypeScript
Frameworks:
Angular (o mais comum junto ao .NET)
React
Vue.js
Blazor
Versionamento
Git
GitHub
GitLab
Azure DevOps
Testes
xUnit
NUnit
MSTest
Moq
FluentAssertions
Arquitetura
Clean Architecture
Onion Architecture
Hexagonal Architecture
Domain-Driven Design (DDD)
SOLID
Design Patterns
Repository Pattern
CQRS
MediatR
APIs
REST
GraphQL
gRPC
Mensageria
RabbitMQ
Apache Kafka
Azure Service Bus
Amazon SQS
Cache
Redis
MemoryCache
Distributed Cache
Cloud
Muito valorizado:
Microsoft Azure
Azure App Service
Azure Functions
Azure Storage
Azure SQL
Azure DevOps
Também aparecem:
AWS
Google Cloud
Containers
Docker
Docker Compose
Kubernetes
CI/CD
Azure DevOps Pipelines
GitHub Actions
GitLab CI
Jenkins
Observabilidade
Serilog
NLog
ELK Stack
Grafana
Prometheus
Application Insights
Segurança
JWT
OAuth2
OpenID Connect
HTTPS
Criptografia
OWASP Top 10
CORS
CSRF
XSS
SQL Injection
Metodologias
Scrum
Kanban
Agile
DevOps
Ferramentas
Visual Studio
Visual Studio Code
JetBrains Rider
Postman
Insomnia
SQL Server Management Studio (SSMS)
Conceitos importantes
Dependency Injection
Inversão de Controle (IoC)
Middleware
Microservices
Monólitos
APIs RESTful
Event Driven Architecture
Clean Code
Refactoring
SOLID
Clean Architecture
Conhecimentos de Linux
Cada vez mais requisitados:
Ubuntu
Bash
Shell Script
Systemd
Nginx
Apache HTTP Server
Diferenciais
Blazor
MAUI
WPF
WinForms
Xamarin (manutenção)
Elasticsearch
Redis
Terraform
Infrastructure as Code (IaC)
Kubernetes
Helm

Prioridade para quem busca a maioria das vagas
Se o objetivo é maximizar as oportunidades de emprego em .NET, foque nesta ordem:
C#
.NET 8/9
ASP.NET Core Web API
Entity Framework Core
SQL Server e SQL
Git
REST APIs
JWT
LINQ
Dependency Injection
POO
SOLID
Clean Architecture
Docker
Azure
xUnit + Moq
Dapper
Redis
RabbitMQ ou Kafka
CI/CD (GitHub Actions ou Azure DevOps)
Esse conjunto cobre a grande maioria das vagas de desenvolvedor .NET no Brasil em 2026 e também é bastante valorizado em oportunidades internacionais.
Acho que essa é uma das melhores formas de aprender. Em vez de fazer dezenas de pequenos projetos, podemos desenvolver um único sistema grande, aplicando praticamente todas as tecnologias usadas no mercado.
Como você está usando Ubuntu (e já vi em conversas anteriores que você utiliza Linux), vamos fazer tudo pensando em Linux, Docker e .NET 9.

Projeto
Enterprise Commerce Platform
Uma plataforma de e-commerce completa semelhante à Amazon, Mercado Livre ou Magazine Luiza.
Ela possui:
Cadastro de usuários
Produtos
Categorias
Estoque
Carrinho
Pedidos
Pagamentos
Entrega
Cupons
Avaliações
Dashboard administrativo
Notificações
Mensageria
Cache
APIs
Microsserviços
Docker
Esse projeto é suficientemente grande para ser colocado no GitHub como portfólio.

Tecnologias
Backend
.NET 9
C#
ASP.NET Core
Web API
Minimal API
Entity Framework Core
Dapper
LINQ
JWT
Identity
Swagger
FluentValidation
AutoMapper
MediatR
CQRS
Repository Pattern
Unit Of Work
Clean Architecture
SOLID
DDD

Banco
PostgreSQL
Mais tarde
Redis
Elasticsearch

Mensageria
RabbitMQ

Cache
Redis

Front-end
Depois
Angular
ou
React

DevOps
Docker
Docker Compose
GitHub Actions

Testes
xUnit
Moq
FluentAssertions

Observabilidade
Serilog
OpenTelemetry
Grafana
Prometheus

Estrutura
EnterpriseCommerce/

src/

EnterpriseCommerce.Api

EnterpriseCommerce.Application

EnterpriseCommerce.Domain

EnterpriseCommerce.Infrastructure

EnterpriseCommerce.Persistence

EnterpriseCommerce.Identity

EnterpriseCommerce.Shared

tests/

EnterpriseCommerce.UnitTests

EnterpriseCommerce.IntegrationTests

docker/

postgres

rabbitmq

redis

.github/workflows

README.md


O que aprenderemos
C#
Records
Pattern Matching
Async/Await
LINQ
Collections
Delegates
Events
Reflection
Expression Trees
Extension Methods
Generic Types

ASP.NET Core
Controllers
Minimal API
Middleware
Filters
Dependency Injection
Logging
Configuration
Hosted Services

Banco
Migrations
Fluent API
Seed
Transactions
Dapper
Stored Procedures (opcional)

Arquitetura
Clean Architecture
SOLID
CQRS
Repository
Unit Of Work
Domain Events

Segurança
JWT
Refresh Token
Roles
Claims
Policies
Identity

Docker
Containers para
API

PostgreSQL

Redis

RabbitMQ

Seq

Prometheus

Grafana


Funcionalidades
Usuários
Cadastro
Login
JWT
Perfis
Endereço

Produtos
CRUD
Fotos
Preço
Promoções
Categorias

Estoque
Entrada
Saída
Baixa automática

Carrinho
Adicionar
Remover
Atualizar quantidade

Pedido
Criar
Cancelar
Finalizar
Histórico

Pagamento
PIX
Cartão
Simulação

Frete
Cálculo
Transportadora

Avaliações
Notas
Comentários

Administração
Dashboard
Produtos
Usuários
Pedidos
Relatórios

Testes
Cada camada terá
Unit Test
Integration Test
Mock
Coverage

Docker Compose
API

Postgres

RabbitMQ

Redis

Seq

Prometheus

Grafana

Tudo sobe com
docker compose up


GitHub Actions
Pipeline
Restore

Build

Test

Publish

Docker Build

Docker Push


Linux
Todo desenvolvimento será feito usando
Ubuntu
Terminal
Bash
Git
Docker
VS Code
Nada dependerá do Windows ou Visual Studio.

Roadmap
Ao invés de fazer tudo de uma vez, construiremos como uma empresa faria.
Fase 1
Ambiente
Git
Docker
PostgreSQL
API
Swagger
Primeira entidade
Fase 2
EF Core
Repository
CRUD
Fase 3
Identity
JWT
Login
Fase 4
CQRS
MediatR
FluentValidation
Fase 5
Testes
Fase 6
Redis
Fase 7
RabbitMQ
Fase 8
Docker completo
Fase 9
Observabilidade
Fase 10
CI/CD

Minha sugestão
Como você também está estudando para vagas de desenvolvedor .NET e concursos de TI, podemos elevar esse projeto para um padrão de empresa de grande porte, incluindo:
Arquitetura baseada em Clean Architecture + DDD + CQRS.
Boas práticas recomendadas pela Microsoft.
Commits organizados seguindo Conventional Commits.
Um README.md profissional explicando arquitetura, tecnologias, como executar no Ubuntu e exemplos de uso da API.
Organização do código para que cada etapa ensine um conceito importante, como se fosse um curso prático.
No final, você terá um projeto de portfólio que demonstra experiência com as principais tecnologias exigidas nas vagas de .NET, além de servir como base para desenvolver outros sistemas no futuro.
Como vamos desenvolver um projeto profissional em .NET 9 no Ubuntu, eu montaria um ambiente muito parecido com o de uma empresa.
Essenciais
1. .NET SDK 9
Necessário para desenvolver e executar aplicações.
Verificar:
dotnet --version

Deve retornar algo como:
9.x.x


2. Visual Studio Code
Com as extensões:
C# Dev Kit
C#
.NET Install Tool
Docker
GitLens
EditorConfig
Error Lens
REST Client
YAML
Markdown All in One

3. Git
git --version


4. Docker Engine
Verificar:
docker --version


5. Docker Compose
docker compose version


6. PostgreSQL (opcional)
Como vamos usar Docker, você não precisa instalar o PostgreSQL localmente.
Só instale o cliente:
sudo apt install postgresql-client

Assim você terá:
psql


7. DBeaver Community
Excelente para administrar bancos.
Permite conectar em:
PostgreSQL
SQL Server
MySQL
Oracle
SQLite

8. Postman
Ou
Insomnia
Eu particularmente prefiro o Insomnia pela leveza.
Servirá para testar nossas APIs.

9. Curl
Já vem instalado normalmente.
curl


10. wget
wget


Muito importantes
Node.js LTS
Mesmo sendo backend.
Precisaremos para:
Angular
React
ferramentas
npm
node -v
npm -v


OpenSSL
openssl version


jq
Manipulação de JSON no terminal.
sudo apt install jq


tree
Mostra árvores de diretórios.
sudo apt install tree


unzip
sudo apt install unzip


zip
sudo apt install zip


make
sudo apt install make


Ferramentas de produtividade
tmux
sudo apt install tmux

Muito útil.

htop
sudo apt install htop


btop
Melhor ainda.
sudo apt install btop


ncdu
Ver uso do disco.
sudo apt install ncdu


ripgrep
Busca muito rápida.
sudo apt install ripgrep


fd
Alternativa moderna ao find.
sudo apt install fd-find


Ferramentas para APIs
HTTPie
sudo apt install httpie

Muito útil.

grpcurl
Usaremos quando chegarmos ao gRPC.

Containers
Vamos utilizar:
PostgreSQL
Redis
RabbitMQ
Grafana
Prometheus
Seq
Mailpit
Todos rodando via Docker.

Futuramente
Quando o projeto crescer:
RedisInsight
pgAdmin (opcional)
Azure Data Studio (opcional)
Azure CLI
GitHub CLI (gh)
Terraform
Kubernetes (kubectl)
Helm

Estrutura do seu ambiente
Algo assim funciona muito bem:
~/Development/
├── EnterpriseCommerce/
├── Playground/
├── Cursos/
├── Templates/
└── Scripts/


Checklist
Software
Necessário
Prioridade
.NET SDK 9
✅
⭐⭐⭐⭐⭐
VS Code
✅
⭐⭐⭐⭐⭐
Git
✅
⭐⭐⭐⭐⭐
Docker Engine
✅
⭐⭐⭐⭐⭐
Docker Compose
✅
⭐⭐⭐⭐⭐
DBeaver
✅
⭐⭐⭐⭐
Insomnia ou Postman
✅
⭐⭐⭐⭐
Node.js LTS
✅
⭐⭐⭐⭐
jq
✅
⭐⭐⭐
tree
✅
⭐⭐⭐
make
✅
⭐⭐⭐
htop ou btop
✅
⭐⭐⭐
HTTPie
Opcional
⭐⭐
tmux
Opcional
⭐⭐
Azure CLI
Futuro
⭐⭐
Terraform
Futuro
⭐⭐
kubectl
Futuro
⭐⭐
Helm
Futuro
⭐⭐

Minha recomendação para o projeto
Para que o ambiente fique reproduzível e próximo do que se encontra em equipes profissionais, usaremos Docker para todos os serviços de infraestrutura (PostgreSQL, Redis, RabbitMQ, Grafana, Prometheus etc.). Assim, você só precisará manter instalados localmente:
.NET SDK
VS Code
Git
Docker + Docker Compose
DBeaver
Insomnia (ou Postman)
Node.js LTS
Todo o restante será executado em contêineres, facilitando a configuração, a atualização e a portabilidade do projeto para qualquer outra máquina.
Se você estiver usando uma versão suportada do Ubuntu (22.04 ou 24.04), instale o .NET SDK 9 com os comandos abaixo:
wget https://packages.microsoft.com/config/ubuntu/$(. /etc/os-release && echo $VERSION_ID)/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb

sudo apt update
sudo apt install -y dotnet-sdk-9.0

Depois, verifique a instalação:
dotnet --version

Você deverá ver uma versão iniciando com 9..
Perfeito. Vamos usar o .NET SDK 8 (LTS) no projeto.
Essa é uma ótima escolha porque:
É uma versão LTS (Long-Term Support).
É amplamente adotada pelo mercado.
É a versão utilizada por muitas empresas em produção.
Você encontrará mais documentação, exemplos e bibliotecas compatíveis.
Para instalar o .NET SDK 8 no Ubuntu:
wget https://packages.microsoft.com/config/ubuntu/$(. /etc/os-release && echo $VERSION_ID)/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb

sudo apt update
sudo apt install -y dotnet-sdk-8.0

Depois, verifique a instalação:
dotnet --version

O resultado deverá começar com 8. (por exemplo, 8.0.xxx).
A partir deste ponto, todo o projeto será desenvolvido utilizando .NET 8 LTS.
Excelente ideia. Fazer em passos pequenos, com explicação de cada decisão, é exatamente como um projeto profissional evolui.
Passo 1 — Preparar o diretório do projeto
Antes de escrever qualquer código, vamos criar um local organizado para o projeto.
Por exemplo:
mkdir -p ~/Development
cd ~/Development
mkdir EnterpriseCommerce
cd EnterpriseCommerce

Verifique onde você está:
pwd

O resultado deve ser algo como:
/home/seu-usuario/Development/EnterpriseCommerce


Por que começar assim?
Desde o início queremos um projeto limpo e organizado. Aqui ficarão:
a solução (.sln);
os projetos da aplicação;
os testes;
arquivos do Docker;
documentação (README.md);
configurações do Git.
Ainda não vamos criar nenhum projeto .NET. Primeiro estruturaremos o ambiente, depois criaremos a solução e, em seguida, adicionaremos os projetos de forma organizada.
Objetivo deste passo: apenas criar e acessar a pasta EnterpriseCommerce.
Quando terminar, seguimos para o Passo 2: inicializar o repositório Git e criar a solução (.sln).
Perfeito! Agora vamos criar a base do projeto.
Passo 2 — Inicializar o Git e criar a Solution
Entre na pasta do projeto (caso ainda não esteja nela):
cd ~/Development/EnterpriseCommerce

2.1 Inicializar o Git
git init

Verifique:
git status

Você deverá ver algo semelhante a:
On branch main

No commits yet

nothing to commit

Se aparecer master em vez de main, não tem problema. Depois podemos renomear a branch para main.

2.2 Criar a Solution
dotnet new sln -n EnterpriseCommerce

Verifique:
ls

Resultado esperado:
EnterpriseCommerce.sln


2.3 Abrir no VS Code
Se você utiliza o VS Code:
code .


Estrutura atual
Neste momento teremos apenas:
EnterpriseCommerce/
└── EnterpriseCommerce.sln

É propositalmente simples. Vamos construir a estrutura gradualmente.

O que aprendemos neste passo
O que é um repositório Git.
O que é uma Solution (.sln).
Por que uma solução pode conter vários projetos.
Como iniciar um projeto .NET de forma organizada.

Próximo passo
No Passo 3, vamos criar a estrutura de pastas (src, tests, docs, etc.) e adicionar os primeiros projetos à solução, seguindo os princípios da Clean Architecture, para que ela permaneça organizada desde o início. Isso evitará reorganizações futuras e refletirá uma estrutura usada em projetos profissionais.
Ótimo! Agora vamos criar a estrutura física do projeto, sem escrever código ainda.
Essa organização é muito comum em projetos profissionais e facilita a manutenção conforme a aplicação cresce.
Passo 3 — Criar a estrutura de pastas
Na raiz do projeto, execute:
mkdir src tests docs docker scripts

Verifique:
tree -L 1

Resultado esperado:
.
├── docker
├── docs
├── EnterpriseCommerce.sln
├── scripts
├── src
└── tests


O que significa cada pasta?
EnterpriseCommerce/
├── src/          ← Todo o código da aplicação
├── tests/        ← Testes automatizados
├── docs/         ← Documentação da arquitetura e decisões
├── docker/       ← Arquivos Docker e Docker Compose
├── scripts/      ← Scripts auxiliares (Linux/Bash)
└── EnterpriseCommerce.sln

src
Contém todos os projetos da aplicação (API, Domain, Application, Infrastructure etc.).
tests
Contém os projetos de testes unitários e de integração.
docs
Documentação técnica, diagramas, ADRs (Architecture Decision Records), entre outros.
docker
Arquivos para subir PostgreSQL, Redis, RabbitMQ e demais serviços.
scripts
Scripts de automação para desenvolvimento, build, limpeza e outras tarefas.

Por que criar apenas as pastas agora?
Vamos seguir uma abordagem incremental. Primeiro organizamos o "terreno"; depois construímos cada projeto dentro dele. Assim fica mais fácil entender o papel de cada camada.

Estrutura prevista da pasta src
Ela ficará assim quando terminarmos a criação dos projetos:
src/
├── EnterpriseCommerce.Api
├── EnterpriseCommerce.Application
├── EnterpriseCommerce.Domain
├── EnterpriseCommerce.Infrastructure
├── EnterpriseCommerce.Persistence
├── EnterpriseCommerce.Identity
└── EnterpriseCommerce.Shared

Cada um será criado e explicado em um passo específico.

Próximo passo
No Passo 4, criaremos o primeiro projeto da solução: EnterpriseCommerce.Domain.
Vamos começar pela camada de Domínio, pois ela representa o núcleo do sistema. Nela ficarão as entidades, regras de negócio, objetos de valor e interfaces essenciais, sem depender de banco de dados, ASP.NET ou qualquer tecnologia externa. Essa é a base da Clean Architecture e do DDD.
Excelente! Agora vamos criar o coração da aplicação.
Regra importante: na Clean Architecture, tudo depende do Domain. O Domain não depende de ninguém.

Passo 4 — Criar o projeto EnterpriseCommerce.Domain
4.1 Entre na pasta src
cd ~/Development/EnterpriseCommerce/src


4.2 Criar o projeto
Vamos utilizar uma Class Library, pois o Domain não é uma aplicação executável.
dotnet new classlib -n EnterpriseCommerce.Domain


4.3 Adicionar o projeto à Solution
Volte para a raiz do projeto:
cd ..

Agora adicione o projeto à solução:
dotnet sln add src/EnterpriseCommerce.Domain/EnterpriseCommerce.Domain.csproj


4.4 Verificar
Execute:
dotnet sln list

Resultado esperado:
Project(s)
----------
src/EnterpriseCommerce.Domain/EnterpriseCommerce.Domain.csproj


Estrutura atual
Agora teremos algo parecido com:
EnterpriseCommerce/
│
├── src/
│   └── EnterpriseCommerce.Domain/
│       ├── Class1.cs
│       ├── EnterpriseCommerce.Domain.csproj
│       └── obj/
│
├── tests/
├── docs/
├── docker/
├── scripts/
└── EnterpriseCommerce.sln


O que é o Domain?
O Domain representa o negócio, não a tecnologia.
Aqui ficarão, por exemplo:
Entidades (Product, Customer, Order)
Value Objects (Money, Address)
Enums
Interfaces de repositórios
Domain Events
Exceções de domínio
Regras de negócio
O Domain não conhecerá:
Entity Framework
PostgreSQL
ASP.NET Core
Docker
Redis
RabbitMQ
Essa independência torna o código mais testável, reutilizável e alinhado à Clean Architecture.

Antes de seguir
Não vamos começar a escrever entidades ainda.
No Passo 5, faremos uma pequena limpeza no projeto:
removeremos a Class1.cs;
criaremos a estrutura inicial de pastas do Domain (Entities, ValueObjects, Enums, Interfaces, Events, Exceptions, etc.).
Assim, desde o início, o projeto ficará organizado como em um ambiente profissional.
Perfeito. Agora vamos organizar o projeto antes de escrever qualquer código. Essa organização será mantida durante todo o desenvolvimento.
Passo 5 — Organizar a camada Domain
5.1 Entrar no projeto
cd ~/Development/EnterpriseCommerce/src/EnterpriseCommerce.Domain


5.2 Remover a classe criada automaticamente
rm Class1.cs


5.3 Criar a estrutura de pastas
Execute:
mkdir Entities \
      ValueObjects \
      Enums \
      Interfaces \
      Events \
      Exceptions \
      Common \
      Specifications


5.4 Verificar
tree -L 1

Resultado esperado:
EnterpriseCommerce.Domain
├── Common
├── Entities
├── Enums
├── Events
├── Exceptions
├── Interfaces
├── Specifications
├── ValueObjects
└── EnterpriseCommerce.Domain.csproj


O papel de cada pasta
Pasta
Responsabilidade
Entities
Entidades do domínio (Product, Customer, Order...)
ValueObjects
Objetos de valor (Money, Address, Email...)
Enums
Enumerações do domínio
Interfaces
Contratos do domínio (repositórios, serviços de domínio etc.)
Events
Eventos de domínio
Exceptions
Exceções específicas do domínio
Common
Classes base compartilhadas (como Entity, BaseEntity, AuditableEntity)
Specifications
Regras reutilizáveis seguindo o padrão Specification (usaremos mais adiante)


O que aprendemos
Até aqui você já utilizou conceitos importantes:
Criar uma Solution.
Criar uma Class Library.
Adicionar projetos à Solution.
Organizar uma solução em camadas.
Separar responsabilidades antes de implementar funcionalidades.
Essa disciplina faz muita diferença quando o projeto cresce.

Próximo passo
No Passo 6, criaremos nossa primeira classe de domínio: uma classe base Entity, que servirá de fundamento para todas as entidades do sistema. Aproveitaremos para discutir conceitos como identidade, igualdade entre entidades e por que elas diferem de Value Objects. Esse é um dos conceitos centrais de DDD e Clean Architecture.
Excelente! Agora vamos escrever nosso primeiro código de verdade.
Este passo é muito importante porque praticamente todas as entidades do sistema herdarão dessa classe.

Passo 6 — Criar a classe base Entity
6.1 Criar o arquivo
Dentro da pasta:
src/EnterpriseCommerce.Domain/Common

Crie o arquivo:
Entity.cs


6.2 Implementar a classe
namespace EnterpriseCommerce.Domain.Common;

public abstract class Entity
{
    public Guid Id { get; protected set; }
}


Vamos entender linha por linha
public abstract class Entity

abstract
Significa que esta classe não pode ser instanciada.
Ou seja, isto é proibido:
var entity = new Entity();

Porque ela servirá apenas como base.

Quem será instanciado será, por exemplo:
Product

Customer

Order

Category


O Guid
public Guid Id { get; protected set; }

Toda entidade possui uma identidade única.
Exemplo:
Produto

Id

3D15F3D2-7B87-49F5-8F18-0CF8AFC0E6A1

Mesmo que dois produtos tenham:
mesmo nome
mesmo preço
mesma descrição
Eles continuam sendo entidades diferentes porque possuem IDs diferentes.
Esse é um conceito fundamental do DDD.

Por que protected set?
Observe:
public Guid Id { get; protected set; }

O código abaixo não será permitido:
product.Id = Guid.NewGuid();

Isso protege a identidade da entidade contra alterações arbitrárias por qualquer código externo.
Já a própria entidade (ou uma classe derivada) pode definir ou alterar o valor quando necessário, por exemplo durante a criação ou reconstrução da entidade.

Por que não usar int?
Muitas empresas usam Guid porque:
✔ funciona melhor em sistemas distribuídos;
✔ evita colisões entre bancos diferentes;
✔ facilita integrações;
✔ permite geração de IDs antes da persistência no banco.

Estrutura atual
EnterpriseCommerce.Domain
│
├── Common
│     └── Entity.cs
│
├── Entities
├── Interfaces
├── ValueObjects
├── Enums
├── Events
├── Exceptions
└── Specifications


O que aprendemos hoje
Você aprendeu alguns dos conceitos mais importantes do DDD:
O que é uma Entidade.
Por que uma entidade possui identidade.
Diferença entre identidade e atributos.
O uso de Guid.
O propósito de uma classe abstract.
O uso de protected set para proteger o estado da entidade.

Próximo passo
No Passo 7, vamos criar nossa primeira entidade de negócio: Product.
Ela herdará de Entity e começaremos a modelar o domínio com boas práticas desde o início, incluindo encapsulamento e validações básicas. É nesse momento que o projeto começa a representar o problema de negócio que queremos resolver.
Excelente! Agora vamos criar a nossa primeira entidade de domínio.
Ela será simples no início. Vamos evoluí-la aos poucos durante o projeto, como acontece em um sistema real.

Passo 7 — Criar a entidade Product
7.1 Criar o arquivo
Dentro da pasta:
src/EnterpriseCommerce.Domain/Entities

Crie o arquivo:
Product.cs


7.2 Implementar a entidade
using EnterpriseCommerce.Domain.Common;

namespace EnterpriseCommerce.Domain.Entities;

public class Product : Entity
{
    public string Name { get; private set; } = string.Empty;

    public decimal Price { get; private set; }

    public int StockQuantity { get; private set; }
}


Vamos entender o código
Herança
public class Product : Entity

Agora Product herda tudo que existe em Entity.
Ou seja, automaticamente ela possui:
Id

Mesmo sem declarar novamente.

Nome
public string Name { get; private set; } = string.Empty;

Usamos:
private set;

em vez de
public set;

Porque queremos que a própria entidade controle quando e como seu estado muda.
Por exemplo, não queremos permitir isto em qualquer lugar do sistema:
product.Name = "";

Mais adiante criaremos métodos específicos para alterar o nome com validações.

Preço
public decimal Price { get; private set; }

Usamos decimal para valores monetários porque ele oferece maior precisão para cálculos financeiros do que float ou double.

Estoque
public int StockQuantity { get; private set; }

Representa a quantidade disponível do produto.
Também será modificada apenas por métodos da própria entidade.

Estrutura do projeto
EnterpriseCommerce.Domain
│
├── Common
│   └── Entity.cs
│
├── Entities
│   └── Product.cs
│
├── ValueObjects
├── Interfaces
├── Enums
├── Events
├── Exceptions
└── Specifications


O que ainda falta?
Neste momento conseguimos representar um produto, mas ainda não conseguimos criá-lo corretamente.
Por exemplo, hoje seria possível ter:
nome vazio;
preço negativo;
estoque negativo.
Essas situações não fazem sentido para o negócio.
Em DDD, a entidade deve proteger suas próprias regras de negócio.

O que aprendemos
Neste passo você viu:
Como criar uma entidade de domínio.
Como herdar de uma classe base.
Por que usar private set.
Por que usar decimal para dinheiro.
Como começar a encapsular o estado da entidade.

Próximo passo
No Passo 8, vamos transformar Product em uma entidade rica (Rich Domain Model).
Em vez de permitir alterações diretas nas propriedades, criaremos um construtor e métodos como UpdateName, ChangePrice, IncreaseStock e DecreaseStock, adicionando validações para garantir que um produto nunca exista em um estado inválido. Esse é um dos princípios centrais do Domain-Driven Design (DDD).
Perfeito! Agora vamos dar um passo importante em direção ao DDD.
Até agora nosso Product é apenas um "container de dados". Vamos transformá-lo em uma entidade que protege suas próprias regras de negócio.

Passo 8 — Transformar Product em uma Rich Domain Model
Substitua o conteúdo de Product.cs por este:
using EnterpriseCommerce.Domain.Common;

namespace EnterpriseCommerce.Domain.Entities;

public class Product : Entity
{
    public string Name { get; private set; }

    public decimal Price { get; private set; }

    public int StockQuantity { get; private set; }

    public Product(string name, decimal price, int stockQuantity)
    {
        Id = Guid.NewGuid();

        UpdateName(name);
        ChangePrice(price);
        IncreaseStock(stockQuantity);
    }

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name cannot be empty.");

        Name = name.Trim();
    }

    public void ChangePrice(decimal price)
    {
        if (price < 0)
            throw new ArgumentException("Price cannot be negative.");

        Price = price;
    }

    public void IncreaseStock(int quantity)
    {
        if (quantity < 0)
            throw new ArgumentException("Quantity cannot be negative.");

        StockQuantity += quantity;
    }

    public void DecreaseStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        if (quantity > StockQuantity)
            throw new InvalidOperationException("Insufficient stock.");

        StockQuantity -= quantity;
    }
}


O que mudou?
1. Agora o produto só pode ser criado de forma válida
Antes era possível criar um produto "vazio".
Agora isso não existe.
Para criar um produto:
var product = new Product(
    "Mechanical Keyboard",
    499.90m,
    10);

Toda criação passa pelas regras da entidade.

2. Removemos a inicialização com string.Empty
Antes:
public string Name { get; private set; } = string.Empty;

Agora:
public string Name { get; private set; }

Porque o construtor garante que o nome será atribuído corretamente.

3. O construtor reutiliza os métodos da entidade
Em vez de fazer:
Name = name;
Price = price;

fazemos:
UpdateName(name);
ChangePrice(price);
IncreaseStock(stockQuantity);

Assim existe apenas um lugar onde cada regra é implementada.
Se amanhã a regra do nome mudar, alteraremos apenas UpdateName().

4. O estoque não pode ficar negativo
Este código:
product.DecreaseStock(1000);

lançará uma exceção se não houver estoque suficiente.
Essa regra pertence ao domínio, então ela deve estar dentro da entidade.

5. Não existe mais alteração direta
Isto continua proibido:
product.Price = -10;

ou
product.StockQuantity = -50;

Toda alteração deve passar pelos métodos da entidade.

Isso é DDD
Em muitos projetos iniciantes vemos algo assim:
public class Product
{
    public string Name { get; set; }

    public decimal Price { get; set; }

    public int Stock { get; set; }
}

Isso é chamado de modelo anêmico (Anemic Domain Model).
A entidade guarda dados, mas não protege o negócio.
Nós estamos construindo um Rich Domain Model, onde:
a entidade possui comportamento;
a entidade protege suas invariantes;
a entidade impede estados inválidos.

O que aprendemos neste passo
Você utilizou vários conceitos importantes:
Construtores.
Encapsulamento.
Métodos de domínio.
Validação de regras de negócio.
Exceções (ArgumentException e InvalidOperationException).
Reutilização de código dentro da própria entidade.

Um comentário sobre as exceções
Por enquanto usamos exceções da biblioteca padrão do .NET para manter o foco na modelagem do domínio.
Mais adiante criaremos uma exceção própria, por exemplo DomainException, na pasta Exceptions. Isso deixará o domínio mais expressivo e facilitará o tratamento de erros na API.

Próximo passo
No Passo 9, vamos criar nossa primeira classe base reutilizável do domínio: AuditableEntity.
Ela adicionará informações de auditoria como:
CreatedAt
UpdatedAt
e servirá de base para entidades que precisam registrar quando foram criadas e modificadas. Esse padrão é muito comum em aplicações corporativas e será usado por praticamente todas as entidades do sistema.
Excelente! Antes de seguir, vou fazer uma pequena correção de arquitetura.
Em muitos tutoriais você verá uma classe AuditableEntity, mas em projetos profissionais modernos é mais comum que a própria Entity seja responsável apenas pela identidade, enquanto a auditoria fique em uma classe separada que herda de Entity.
Assim deixamos o projeto mais flexível.

Passo 9 — Criar a classe AuditableEntity
9.1 Criar o arquivo
Dentro de:
src/EnterpriseCommerce.Domain/Common

Crie o arquivo:
AuditableEntity.cs


9.2 Implementar a classe
namespace EnterpriseCommerce.Domain.Common;

public abstract class AuditableEntity : Entity
{
    public DateTime CreatedAt { get; protected set; }

    public DateTime? UpdatedAt { get; protected set; }

    protected AuditableEntity()
    {
        CreatedAt = DateTime.UtcNow;
    }

    protected void MarkAsUpdated()
    {
        UpdatedAt = DateTime.UtcNow;
    }
}


O que essa classe faz?
Ela adiciona informações de auditoria às entidades.
CreatedAt

Quando a entidade foi criada.
Exemplo:
2026-06-29 18:40 UTC


UpdatedAt

Última alteração.
No momento da criação:
null

Após alguma alteração:
2026-07-03 14:25 UTC


Por que DateTime.UtcNow?
Nunca usamos:
DateTime.Now

Em aplicações distribuídas.
Sempre preferimos:
DateTime.UtcNow

Porque:
funciona em qualquer país;
evita problemas com horário de verão;
facilita integrações;
é uma prática recomendada para sistemas corporativos.
A conversão para o fuso horário do usuário deve ser feita na camada de apresentação.

Método MarkAsUpdated()
protected void MarkAsUpdated()

Apenas a própria entidade pode informar que foi alterada.
Mais tarde faremos algo como:
public void ChangePrice(decimal price)
{
    if (price < 0)
        throw new ArgumentException("Price cannot be negative.");

    Price = price;

    MarkAsUpdated();
}

Assim, toda alteração registrada pela entidade atualiza automaticamente UpdatedAt.

Atualizar Product
Agora altere a herança de:
public class Product : Entity

para:
public class Product : AuditableEntity

Como AuditableEntity já herda de Entity, o Product continuará tendo acesso ao Id, além de ganhar CreatedAt e UpdatedAt.

Estrutura atual
Common/
├── Entity.cs
└── AuditableEntity.cs

Entities/
└── Product.cs


O que aprendemos
Hoje você aprendeu alguns conceitos muito usados em aplicações empresariais:
Herança em múltiplos níveis (Product → AuditableEntity → Entity).
Auditoria de entidades.
Uso de DateTime.UtcNow.
Encapsulamento de comportamento comum em uma classe base.
Separação de responsabilidades entre identidade e auditoria.

Antes do próximo passo
Até aqui estamos modelando o domínio, mas ainda estamos usando:
ArgumentException

e
InvalidOperationException

Isso funciona, mas não comunica claramente que ocorreu uma violação das regras do domínio.
Próximo passo (Passo 10)
Vamos criar nossa primeira exceção personalizada: DomainException.
A partir dela, todas as regras de negócio da aplicação lançarão exceções específicas do domínio, tornando o código mais expressivo e preparando o terreno para um tratamento centralizado de erros na API. Esse é um padrão bastante utilizado em projetos com DDD e Clean Architecture.
Excelente. A partir deste ponto começaremos a adotar padrões encontrados em projetos corporativos.
Passo 10 — Criar a DomainException
Hoje, quando ocorre uma regra de negócio inválida, usamos:
throw new ArgumentException(...);

ou
throw new InvalidOperationException(...);

O problema é que essas exceções são genéricas. Quem as recebe não sabe se foi um erro de programação, um erro do banco de dados ou uma regra de negócio.
Queremos algo mais expressivo.

10.1 Criar o arquivo
Em:
src/EnterpriseCommerce.Domain/Exceptions

Crie:
DomainException.cs


10.2 Implementar
namespace EnterpriseCommerce.Domain.Exceptions;

public class DomainException : Exception
{
    public DomainException(string message)
        : base(message)
    {
    }
}

É simples, mas extremamente útil.

10.3 Atualizar o Product
Adicione o namespace:
using EnterpriseCommerce.Domain.Exceptions;

Agora substitua todas as exceções.
Antes
throw new ArgumentException("Product name cannot be empty.");

Depois
throw new DomainException("Product name cannot be empty.");


Antes
throw new ArgumentException("Price cannot be negative.");

Depois
throw new DomainException("Price cannot be negative.");


Antes
throw new ArgumentException("Quantity cannot be negative.");

Depois
throw new DomainException("Quantity cannot be negative.");


Antes
throw new InvalidOperationException("Insufficient stock.");

Depois
throw new DomainException("Insufficient stock.");


O Product ficará assim (somente a parte das exceções mudou):
using EnterpriseCommerce.Domain.Common;
using EnterpriseCommerce.Domain.Exceptions;

namespace EnterpriseCommerce.Domain.Entities;

public class Product : AuditableEntity
{
    public string Name { get; private set; }

    public decimal Price { get; private set; }

    public int StockQuantity { get; private set; }

    public Product(string name, decimal price, int stockQuantity)
    {
        Id = Guid.NewGuid();

        UpdateName(name);
        ChangePrice(price);
        IncreaseStock(stockQuantity);
    }

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Product name cannot be empty.");

        Name = name.Trim();

        MarkAsUpdated();
    }

    public void ChangePrice(decimal price)
    {
        if (price < 0)
            throw new DomainException("Price cannot be negative.");

        Price = price;

        MarkAsUpdated();
    }

    public void IncreaseStock(int quantity)
    {
        if (quantity < 0)
            throw new DomainException("Quantity cannot be negative.");

        StockQuantity += quantity;

        MarkAsUpdated();
    }

    public void DecreaseStock(int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("Quantity must be greater than zero.");

        if (quantity > StockQuantity)
            throw new DomainException("Insufficient stock.");

        StockQuantity -= quantity;

        MarkAsUpdated();
    }
}


Por que isso é melhor?
Imagine que, na API, você tenha um middleware de tratamento de exceções.
Agora fica muito fácil fazer:
catch (DomainException ex)
{
    return BadRequest(ex.Message);
}

Enquanto qualquer outra exceção inesperada pode gerar um erro 500.
Essa separação é muito comum em APIs REST profissionais.

O que aprendemos
Neste passo você viu:
Como criar uma exceção personalizada.
Como herdar de Exception.
Por que evitar exceções genéricas para regras de negócio.
Como preparar o domínio para um tratamento centralizado de erros na camada da API.

Uma observação de arquitetura
Até aqui estamos modelando o domínio "na mão", mas em aplicações de médio e grande porte é comum que todas as entidades herdem de uma classe base ainda mais rica, contendo:
Id
Auditoria (CreatedAt, UpdatedAt)
Lista de Domain Events
Essa abordagem permite integrar o domínio com padrões como MediatR e CQRS, disparando eventos automaticamente quando algo importante acontece (por exemplo, ProductCreated, StockDecreased).
Por isso, no próximo passo faremos uma pequena evolução na nossa base antes de continuar criando entidades.
Próximo passo (Passo 11)
Vamos implementar Domain Events, um dos pilares do Domain-Driven Design. Criaremos a infraestrutura básica para que, futuramente, ações importantes no domínio possam publicar eventos sem acoplamento com outras camadas da aplicação. Isso preparará o projeto para usar CQRS, MediatR e mensageria como RabbitMQ de forma elegante.
Excelente! Antes de continuar, quero fazer um pequeno ajuste no nosso plano.
Uma decisão de arquitetura
Embora Domain Events sejam um conceito importante, eles fazem muito mais sentido depois que tivermos uma aplicação funcionando (API, banco de dados e casos de uso).
Se implementarmos Domain Events agora, estaremos criando infraestrutura que ainda não será utilizada.
Em projetos reais, normalmente a sequência é:
Domain (Entidades e regras de negócio) ✅
Application (Casos de uso)
Infrastructure (Banco de dados)
API
Persistência
Domain Events, CQRS, MediatR, RabbitMQ
Essa ordem permite entender o propósito de cada tecnologia no momento em que ela passa a ser útil.

Passo 11 — Criar o projeto EnterpriseCommerce.Application
Agora vamos sair do domínio e criar a camada de Application.
Ela será responsável por orquestrar os casos de uso da aplicação.
11.1 Criar o projeto
Na raiz do projeto:
cd ~/Development/EnterpriseCommerce

Depois:
dotnet new classlib -n EnterpriseCommerce.Application -o src/EnterpriseCommerce.Application


11.2 Adicionar à Solution
dotnet sln add src/EnterpriseCommerce.Application/EnterpriseCommerce.Application.csproj


11.3 Adicionar referência ao Domain
A camada Application depende do Domain.
dotnet add src/EnterpriseCommerce.Application/EnterpriseCommerce.Application.csproj reference src/EnterpriseCommerce.Domain/EnterpriseCommerce.Domain.csproj


11.4 Verificar
dotnet sln list

Resultado esperado:
Project(s)
----------
src/EnterpriseCommerce.Application/EnterpriseCommerce.Application.csproj
src/EnterpriseCommerce.Domain/EnterpriseCommerce.Domain.csproj


Por que existe a camada Application?
Imagine o caso de uso:
"Cadastrar um produto"
A regra de negócio (nome obrigatório, preço válido etc.) pertence ao Domain.
Mas o fluxo:
receber a requisição;
validar a entrada;
salvar no banco;
retornar o resultado;
não pertence ao domínio. Ele pertence à Application.
É nela que, futuramente, teremos:
Commands
Queries
Handlers
DTOs
Validators
Interfaces de serviços
Casos de uso

Dependências da Clean Architecture
Até agora nossa arquitetura fica assim:
+---------------------------+
|          API              |
+---------------------------+
            │
            ▼
+---------------------------+
|      Application          |
+---------------------------+
            │
            ▼
+---------------------------+
|         Domain            |
+---------------------------+

A regra é simples:
Application conhece Domain.
Domain não conhece Application.
Essa independência é um dos pilares da Clean Architecture.

O que aprendemos
Neste passo você aprendeu:
Como adicionar um novo projeto à Solution.
Como criar uma referência entre projetos.
O papel da camada Application.
A direção correta das dependências na Clean Architecture.

Próximo passo
No Passo 12, vamos organizar o projeto EnterpriseCommerce.Application da mesma forma que fizemos com o Domain, criando uma estrutura preparada para CQRS e casos de uso:
Application/
├── Common/
├── DTOs/
├── Interfaces/
├── Features/
│   └── Products/
│       ├── Commands/
│       ├── Queries/
│       └── DTOs/
└── Behaviors/

Essa estrutura será a base para introduzirmos MediatR, FluentValidation e CQRS de forma natural nos próximos passos.
Perfeito! Agora vamos organizar a camada Application. A ideia é que ela já nasça preparada para crescer sem precisar ser reorganizada depois.
Observação: farei uma pequena melhoria em relação ao plano anterior. Em vez de criar uma pasta DTOs global, vamos manter os DTOs próximos da funcionalidade a que pertencem (Feature Folder). Essa organização é muito comum em projetos modernos com CQRS.

Passo 12 — Organizar a camada Application
12.1 Entrar no projeto
cd ~/Development/EnterpriseCommerce/src/EnterpriseCommerce.Application


12.2 Remover a classe criada automaticamente
rm Class1.cs


12.3 Criar a estrutura de pastas
mkdir -p \
Common \
Interfaces \
Behaviors \
Features/Products/Commands \
Features/Products/Queries \
Features/Products/DTOs


12.4 Verificar
tree -L 3

Resultado esperado:
EnterpriseCommerce.Application
├── Behaviors
├── Common
├── Features
│   └── Products
│       ├── Commands
│       ├── DTOs
│       └── Queries
├── Interfaces
└── EnterpriseCommerce.Application.csproj


O papel de cada pasta
Pasta
Responsabilidade
Common
Classes compartilhadas da camada Application
Interfaces
Contratos de serviços usados pelos casos de uso
Behaviors
Behaviors do MediatR (Logging, Validation, Performance etc.)
Features
Organização por funcionalidade (Feature Folder)


Por que organizar por Feature?
Em vez de separar tudo por tipo:
Commands/
Queries/
DTOs/
Validators/

vamos agrupar por funcionalidade:
Features/
└── Products/
    ├── Commands/
    ├── Queries/
    └── DTOs/

Quando o projeto crescer teremos algo como:
Features/
├── Products/
├── Categories/
├── Orders/
├── Customers/
├── Users/
├── Payments/
└── Inventory/

Assim, tudo relacionado a Products fica em um único lugar.
Essa abordagem melhora a navegação e reduz o acoplamento entre funcionalidades.

O que aprendemos
Neste passo você aprendeu:
Como organizar a camada Application.
O conceito de Feature Folder.
Por que agrupar por funcionalidade é mais escalável do que agrupar por tipo.

Próximo passo
No Passo 13, vamos criar o projeto EnterpriseCommerce.Infrastructure.
Essa camada será responsável pelas integrações com o mundo externo, como:
Banco de dados (via Entity Framework Core).
Redis.
RabbitMQ.
Serviços de e-mail.
Armazenamento de arquivos.
APIs de terceiros.
Também vamos discutir a diferença entre Infrastructure e Persistence, e decidir se manteremos essas responsabilidades separadas ou unificadas no projeto. Essa é uma decisão de arquitetura importante e vale a pena entendê-la antes de escrever código.
Excelente. Neste passo vou fazer uma pequena melhoria no nosso projeto.
Decisão de arquitetura
No início eu sugeri dois projetos:
EnterpriseCommerce.Infrastructure
EnterpriseCommerce.Persistence
Hoje, em projetos com .NET 8 + Clean Architecture, a abordagem mais comum é unificar essas responsabilidades.
Por quê?
Porque o banco de dados também é uma infraestrutura.
Ter um projeto separado para Persistence geralmente só faz sentido em arquiteturas muito grandes ou quando existem múltiplas formas de persistência extremamente desacopladas.
Para o nosso projeto, vamos usar apenas:
✅ EnterpriseCommerce.Infrastructure
Dentro dele teremos:
Entity Framework Core
DbContext
Migrations
Configurações das entidades
Repositórios
Redis
RabbitMQ
Serviços de e-mail
Serviços externos
Essa abordagem é mais simples, moderna e amplamente utilizada.

Passo 13 — Criar o projeto Infrastructure
13.1 Criar o projeto
Na raiz da solução:
cd ~/Development/EnterpriseCommerce

Execute:
dotnet new classlib -n EnterpriseCommerce.Infrastructure -o src/EnterpriseCommerce.Infrastructure


13.2 Adicionar à Solution
dotnet sln add src/EnterpriseCommerce.Infrastructure/EnterpriseCommerce.Infrastructure.csproj


13.3 Adicionar as referências
A Infrastructure precisa conhecer:
Domain
Application
dotnet add src/EnterpriseCommerce.Infrastructure/EnterpriseCommerce.Infrastructure.csproj reference src/EnterpriseCommerce.Domain/EnterpriseCommerce.Domain.csproj

dotnet add src/EnterpriseCommerce.Infrastructure/EnterpriseCommerce.Infrastructure.csproj reference src/EnterpriseCommerce.Application/EnterpriseCommerce.Application.csproj


13.4 Verificar
dotnet sln list

Resultado esperado:
Project(s)
----------
src/EnterpriseCommerce.Application/EnterpriseCommerce.Application.csproj
src/EnterpriseCommerce.Domain/EnterpriseCommerce.Domain.csproj
src/EnterpriseCommerce.Infrastructure/EnterpriseCommerce.Infrastructure.csproj


Nossa arquitetura agora
EnterpriseCommerce

src/
├── EnterpriseCommerce.Domain
├── EnterpriseCommerce.Application
└── EnterpriseCommerce.Infrastructure

Observe a direção das dependências:
Infrastructure
      │
      ▼
Application
      │
      ▼
Domain

E o mais importante:
O Domain não conhece ninguém.
Essa é uma das principais regras da Clean Architecture.

O que aprenderemos na Infrastructure
Ao longo do projeto implementaremos:
Entity Framework Core
DbContext
Fluent API
Repositórios
Unit of Work
Migrations
Redis
RabbitMQ
Serilog
Serviços externos
Injeção de dependência

O que aprendemos neste passo
Você aprendeu:
Por que unificar Infrastructure e Persistence.
A responsabilidade da camada Infrastructure.
Como manter as dependências apontando para o centro da arquitetura.

Próximo passo
No Passo 14, vamos criar o projeto EnterpriseCommerce.Api, que será a porta de entrada da aplicação.
A partir dele começaremos a executar o sistema pela primeira vez e entenderemos como a API se conecta às camadas Application e Infrastructure, preparando o terreno para integrar o Entity Framework Core, o PostgreSQL e, posteriormente, implementar os primeiros endpoints.
Perfeito! Agora vamos criar a aplicação que realmente será executada.
Até agora criamos apenas bibliotecas (classlib). Agora criaremos um projeto ASP.NET Core Web API.

Passo 14 — Criar o projeto EnterpriseCommerce.Api
14.1 Criar o projeto
Na raiz da solução:
cd ~/Development/EnterpriseCommerce

Execute:
dotnet new webapi -n EnterpriseCommerce.Api -o src/EnterpriseCommerce.Api


14.2 Adicionar à Solution
dotnet sln add src/EnterpriseCommerce.Api/EnterpriseCommerce.Api.csproj


14.3 Adicionar as referências
A API conhecerá:
Application
Infrastructure
Ela não precisa referenciar o Domain diretamente.
dotnet add src/EnterpriseCommerce.Api/EnterpriseCommerce.Api.csproj reference src/EnterpriseCommerce.Application/EnterpriseCommerce.Application.csproj

dotnet add src/EnterpriseCommerce.Api/EnterpriseCommerce.Api.csproj reference src/EnterpriseCommerce.Infrastructure/EnterpriseCommerce.Infrastructure.csproj


14.4 Executar a aplicação
Entre na pasta da API:
cd src/EnterpriseCommerce.Api

Execute:
dotnet run

Você verá algo parecido com:
info: Microsoft.Hosting.Lifetime[14]
Now listening on:
http://localhost:5xxx

https://localhost:7xxx


14.5 Testar no navegador
Abra:
https://localhost:7xxx/swagger

ou
http://localhost:5xxx/swagger

Você deverá visualizar a interface do Swagger.

Nossa arquitetura agora
                 HTTP
                    │
                    ▼
+-----------------------------+
| EnterpriseCommerce.Api      |
+-----------------------------+
              │
              ▼
+-----------------------------+
| EnterpriseCommerce.Application |
+-----------------------------+
              │
              ▼
+-----------------------------+
| EnterpriseCommerce.Domain   |
+-----------------------------+

+-----------------------------+
| EnterpriseCommerce.Infrastructure |
+-----------------------------+

A Infrastructure será registrada pela API através de Injeção de Dependência (Dependency Injection), mas as regras de negócio continuarão centralizadas no Domain.

O que aprendemos
Neste passo você aprendeu:
Como criar uma aplicação ASP.NET Core Web API.
Como adicionar o projeto à Solution.
Como referenciar as camadas corretas.
Como executar a aplicação.
Como acessar o Swagger.

Antes do próximo passo
O projeto criado pelo template contém alguns arquivos de exemplo, como:
WeatherForecast.cs
Endpoint de previsão do tempo
Dados simulados
Esses arquivos são úteis para demonstrar o funcionamento da API, mas não fazem parte do nosso domínio.
Próximo passo (Passo 15)
Vamos fazer uma limpeza completa na API:
remover WeatherForecast.cs;
remover o endpoint de exemplo;
organizar a estrutura de pastas (Controllers, Extensions, Middlewares, Configurations, etc.);
deixar a API pronta para receber nossa primeira funcionalidade de negócio.
Essa limpeza é uma prática comum ao iniciar um projeto profissional, evitando que código de exemplo permaneça na base da aplicação.
Excelente! Agora vamos transformar a API em uma base profissional.

Passo 15 — Limpar e organizar a API
15.1 Entrar na pasta da API
cd ~/Development/EnterpriseCommerce/src/EnterpriseCommerce.Api


15.2 Remover o código de exemplo
Apague o arquivo:
rm WeatherForecast.cs


15.3 Abrir o Program.cs
Ele deve estar parecido com isto (gerado pelo template):
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild",
    "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    ...
});

app.Run();


15.4 Substituir por
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();

Observe que não estamos usando Minimal APIs.
Vamos utilizar Controllers, porque:
são mais comuns em sistemas corporativos;
facilitam autenticação, filtros e versionamento;
são o padrão encontrado na maioria das empresas.
Mais adiante criaremos um módulo utilizando Minimal API apenas para você conhecer essa abordagem e compará-la.

15.5 Criar a estrutura da API
Execute:
mkdir \
Controllers \
Extensions \
Middlewares \
Configurations \
Filters \
Services


Verificar
tree -L 1

Resultado esperado:
EnterpriseCommerce.Api
├── Configurations
├── Controllers
├── Extensions
├── Filters
├── Middlewares
├── Services
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
└── EnterpriseCommerce.Api.csproj


O papel de cada pasta
Pasta
Responsabilidade
Controllers
Endpoints HTTP
Extensions
Métodos de extensão para registrar serviços
Middlewares
Middlewares personalizados
Filters
Action Filters, Exception Filters etc.
Configurations
Configuração da aplicação
Services
Serviços específicos da API (não do domínio)


Nossa estrutura até agora
EnterpriseCommerce

src/
├── EnterpriseCommerce.Api
├── EnterpriseCommerce.Application
├── EnterpriseCommerce.Domain
└── EnterpriseCommerce.Infrastructure

tests/

docs/

docker/


O que aprendemos
Você aprendeu:
Como remover o código de exemplo do template.
A diferença entre Controllers e Minimal APIs.
Como configurar Swagger manualmente.
Como organizar a camada de apresentação.

Próximo passo
Antes de criar nosso primeiro endpoint, faremos algo que praticamente toda aplicação profissional faz:
Passo 16 — Configurar Injeção de Dependência (Dependency Injection)
Vamos criar um método de extensão como:
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

Mesmo que inicialmente esses métodos estejam "vazios". Essa organização desacopla o Program.cs das configurações de cada camada e mantém a composição da aplicação limpa e escalável. Quando adicionarmos Entity Framework Core, MediatR, FluentValidation e outros serviços, bastará registrar tudo nesses métodos sem precisar alterar continuamente o Program.cs.
Excelente! Este é um dos passos mais importantes de toda a arquitetura.
A partir de agora vamos montar a aplicação da mesma forma que uma empresa faz.

Passo 16 — Configurar a Injeção de Dependência
A ideia é deixar o Program.cs o mais limpo possível.
Em vez de fazer isto:
builder.Services.AddDbContext(...);
builder.Services.AddScoped(...);
builder.Services.AddMediatR(...);
builder.Services.AddValidatorsFromAssembly(...);
builder.Services.AddAuthentication(...);

teremos apenas:
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

Muito mais organizado.

16.1 Criar o método de extensão da Application
Entre no projeto:
cd ~/Development/EnterpriseCommerce/src/EnterpriseCommerce.Application

Crie a pasta:
mkdir DependencyInjection

Crie o arquivo:
DependencyInjection.cs

Conteúdo:
using Microsoft.Extensions.DependencyInjection;

namespace EnterpriseCommerce.Application.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        return services;
    }
}


16.2 Compilar
Execute:
dotnet build

Provavelmente aparecerá um erro semelhante a:
The type or namespace name
'Extensions'
does not exist...

Isso é esperado.
O projeto Application ainda não conhece o pacote de Dependency Injection.

16.3 Adicionar o pacote
Ainda na pasta da solução:
dotnet add src/EnterpriseCommerce.Application package Microsoft.Extensions.DependencyInjection.Abstractions

Depois:
dotnet restore


16.4 Compilar novamente
dotnet build

Agora deve compilar.

O que acabamos de fazer?
Criamos um Extension Method.
Ele permite escrever:
builder.Services.AddApplication();

em vez de:
DependencyInjection.AddApplication(builder.Services);

Essa é uma convenção muito utilizada no ecossistema .NET.

Por que usamos Microsoft.Extensions.DependencyInjection.Abstractions?
Esse pacote contém apenas as abstrações necessárias (IServiceCollection), sem trazer toda a infraestrutura de hospedagem da ASP.NET Core.
Isso mantém a camada Application desacoplada da Web API.

O que aprendemos
Neste passo você viu:
Como criar um método de extensão.
O conceito de IServiceCollection.
Como preparar a camada Application para registrar serviços futuramente.
Por que usamos o pacote Microsoft.Extensions.DependencyInjection.Abstractions.

Próximo passo
No Passo 17, repetiremos esse padrão na camada Infrastructure.
Lá criaremos:
builder.Services.AddInfrastructure(builder.Configuration);

Já utilizando IConfiguration, pois em breve essa camada registrará:
Entity Framework Core;
PostgreSQL;
Repositórios;
Redis;
RabbitMQ;
outros serviços de infraestrutura.
Assim, ao final do próximo passo, nosso Program.cs ficará limpo e preparado para crescer sem perder organização.
Perfeito! A partir deste passo começamos a consolidar a arquitetura.

Passo 17 — Configurar a Dependency Injection da Infrastructure
17.1 Entre no projeto
cd ~/Development/EnterpriseCommerce/src/EnterpriseCommerce.Infrastructure


17.2 Remova a classe criada pelo template
rm Class1.cs


17.3 Crie a pasta
mkdir DependencyInjection


17.4 Crie o arquivo
DependencyInjection.cs


17.5 Implemente
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EnterpriseCommerce.Infrastructure.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        return services;
    }
}


17.6 Adicione os pacotes necessários
Execute estes comandos na pasta src/EnterpriseCommerce.Infrastructure.
dotnet add package Microsoft.Extensions.DependencyInjection.Abstractions

Depois:
dotnet add package Microsoft.Extensions.Configuration.Abstractions


17.7 Compilar
Volte para a raiz da solução:
cd ~/Development/EnterpriseCommerce

Depois:
dotnet build

Tudo deverá compilar sem erros.

O que acabamos de preparar?
Em breve registraremos aqui serviços como:
services.AddDbContext<ApplicationDbContext>();

services.AddScoped<IProductRepository, ProductRepository>();

services.AddStackExchangeRedisCache(...);

services.AddSingleton(...);

services.AddRabbitMq(...);

Toda a infraestrutura ficará concentrada em um único lugar.

Nossa arquitetura agora
API
 │
 ├── AddApplication()
 │
 └── AddInfrastructure()

É exatamente assim que muitos projetos profissionais organizam a composição da aplicação.

Pequena melhoria de arquitetura
Vou aproveitar para ajustar uma decisão que tomamos anteriormente.
Criamos uma pasta chamada:
DependencyInjection

Mas o arquivo também se chama:
DependencyInjection.cs

Isso pode gerar confusão.
Uma convenção bastante usada é:
DependencyInjection/
    ServiceCollectionExtensions.cs

Ou ainda:
DependencyInjection/
    DependencyInjectionExtensions.cs

Eu prefiro a primeira opção, porque descreve claramente o que a classe faz: adiciona métodos de extensão para IServiceCollection.
Minha sugestão
Em vez de:
DependencyInjection/
    DependencyInjection.cs

vamos renomear para:
DependencyInjection/
    ServiceCollectionExtensions.cs

A classe continua igual:
public static class ServiceCollectionExtensions

Isso melhora a legibilidade e segue convenções bastante difundidas na comunidade .NET.

Próximo passo
No Passo 18, finalmente voltaremos ao projeto Api para utilizar essas extensões.
Nosso Program.cs ficará enxuto:
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

A partir daí teremos a composição da aplicação organizada e pronta para receber Entity Framework Core, MediatR, FluentValidation, JWT, Redis e os demais componentes sem transformar o Program.cs em um arquivo difícil de manter.
Perfeito! Este passo é um marco: pela primeira vez vamos integrar as camadas da aplicação.

Passo 18 — Utilizar as extensões no Program.cs
Antes de começar
Vou fazer uma pequena melhoria em relação ao passo anterior.
Em vez de deixar a classe com o nome:
ServiceCollectionExtensions

vamos usar:
DependencyInjection

Esse nome é bastante comum em projetos .NET (inclusive em exemplos da comunidade e templates de Clean Architecture) e permite uma chamada muito natural:
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

O importante é que o arquivo e a classe tenham o mesmo nome.

18.1 Abrir o Program.cs
Arquivo:
src/EnterpriseCommerce.Api/Program.cs


18.2 Adicionar os namespaces
No topo do arquivo:
using EnterpriseCommerce.Application.DependencyInjection;
using EnterpriseCommerce.Infrastructure.DependencyInjection;


18.3 Registrar as camadas
Logo após criar o builder:
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();


O Program.cs deverá ficar assim
using EnterpriseCommerce.Application.DependencyInjection;
using EnterpriseCommerce.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();


18.4 Compilar
Na raiz da solução:
dotnet build


O que acabamos de conquistar?
Nosso Program.cs agora não conhece detalhes internos das camadas.
Hoje:
builder.Services.AddApplication();

builder.Services.AddInfrastructure(builder.Configuration);

Daqui a alguns passos, quando adicionarmos:
Entity Framework Core
PostgreSQL
MediatR
FluentValidation
Redis
RabbitMQ
AutoMapper
não precisaremos modificar o Program.cs.
Toda a configuração ficará encapsulada dentro de cada projeto.
Isso é uma aplicação prática do princípio Open/Closed (O do SOLID): o Program.cs permanece praticamente fechado para modificações, enquanto as camadas evoluem internamente.

Arquitetura atual
                HTTP
                   │
                   ▼
+---------------------------+
| EnterpriseCommerce.Api    |
+---------------------------+
           │
           ▼
 AddApplication()
           │
           ▼
+---------------------------+
| EnterpriseCommerce.Application |
+---------------------------+
           │
           ▼
+---------------------------+
| EnterpriseCommerce.Domain |
+---------------------------+

           ▲
           │
 AddInfrastructure()
           │
+---------------------------+
| EnterpriseCommerce.Infrastructure |
+---------------------------+


O que aprendemos
Neste passo você viu:
Como usar métodos de extensão para registrar serviços.
Como desacoplar o Program.cs das implementações das camadas.
Uma forma profissional de organizar a composição da aplicação.
Como aplicar o princípio Open/Closed em um projeto ASP.NET Core.

Próximo passo (Passo 19)
Agora que a arquitetura está montada, vamos integrar o primeiro componente real de infraestrutura: o Entity Framework Core.
Faremos isso em etapas pequenas:
Instalar os pacotes do EF Core.
Adicionar o provedor do PostgreSQL.
Criar o ApplicationDbContext.
Configurar a conexão no appsettings.json.
Registrar o DbContext na Infrastructure.
A partir desse ponto, o projeto começará a persistir dados de verdade e estaremos prontos para criar nossa primeira migration e conectar ao PostgreSQL.
Perfeito — agora o projeto começa a ganhar “vida real”.
Passo 19 — Configurar Entity Framework Core + PostgreSQL
Aqui vamos preparar a infraestrutura de banco de dados.

19.1 Instalar pacotes do EF Core (Infrastructure)
Entre na pasta:
cd ~/Development/EnterpriseCommerce/src/EnterpriseCommerce.Infrastructure

Agora instale os pacotes:
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL


19.2 Criar pasta de persistência
mkdir Persistence


19.3 Criar o DbContext
Crie o arquivo:
Persistence/ApplicationDbContext.cs


Código do DbContext
using EnterpriseCommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseCommerce.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}


19.4 Explicação
DbSet
public DbSet<Product> Products => Set<Product>();

Representa a tabela de produtos no banco.

OnModelCreating
ApplyConfigurationsFromAssembly(...)

Isso permite usar Fluent API separada por classe, como:
ProductConfiguration
OrderConfiguration
CustomerConfiguration


19.5 Criar configuração do Product
Crie pasta:
mkdir Persistence/Configurations

Crie arquivo:
ProductConfiguration.cs


Código
using EnterpriseCommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterpriseCommerce.Infrastructure.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Price)
            .HasPrecision(18, 2);

        builder.Property(p => p.StockQuantity)
            .IsRequired();
    }
}


19.6 Registrar DbContext na Infrastructure
Abra:
Infrastructure/DependencyInjection/DependencyInjection.cs

Adicione:
using EnterpriseCommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EnterpriseCommerce.Infrastructure.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection")));

        return services;
    }
}


19.7 Configurar connection string
Abra:
EnterpriseCommerce.Api/appsettings.Development.json

Adicione:
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=enterprise_commerce;Username=postgres;Password=postgres"
  }
}


19.8 Subir PostgreSQL via Docker (recomendado)
Crie arquivo:
docker/postgres/docker-compose.yml

Conteúdo:
version: "3.9"

services:
  postgres:
    image: postgres:16
    container_name: enterprise_postgres
    environment:
      POSTGRES_USER: postgres
      POSTGRES_PASSWORD: postgres
      POSTGRES_DB: enterprise_commerce
    ports:
      - "5432:5432"
    volumes:
      - postgres_data:/var/lib/postgresql/data

volumes:
  postgres_data:

Rodar:
docker compose -f docker/postgres/docker-compose.yml up -d


19.9 Criar primeira migration
Volte para raiz:
cd ~/Development/EnterpriseCommerce

Instale ferramenta:
dotnet tool install --global dotnet-ef

Depois:
dotnet ef migrations add InitialCreate --project src/EnterpriseCommerce.Infrastructure --startup-project src/EnterpriseCommerce.Api


19.10 Aplicar no banco
dotnet ef database update --project src/EnterpriseCommerce.Infrastructure --startup-project src/EnterpriseCommerce.Api


O que conquistamos aqui
Agora temos:
✔ PostgreSQL rodando via Docker
✔ EF Core configurado
✔ DbContext funcionando
✔ Migrations ativas
✔ Arquitetura limpa preservada

Arquitetura atual
API
 ├── Application
 ├── Infrastructure (EF Core + PostgreSQL)
 └── Domain


O que aprendemos
Como configurar EF Core no .NET 8
Como integrar PostgreSQL
Como estruturar DbContext corretamente
Fluent API separada por configuração
Migrations com dotnet ef
Docker como infraestrutura local

Próximo passo (Passo 20)
Agora vamos criar o primeiro fluxo real da aplicação:
👉 Criar Produto (End-to-End)
Vamos implementar:
Command (CQRS)
Handler (MediatR)
DTO
Validação (FluentValidation)
Persistência no banco
Endpoint na API
Teste via Swagger
Esse será o primeiro “fluxo completo” do sistema funcionando de ponta a ponta.
Perfeito! Vamos para o Passo 21.
Neste passo vamos registrar o MediatR na Injeção de Dependência, sem criar nenhum Command ainda.

Passo 21 — Configurar o MediatR
21.1 Abra o arquivo
src/EnterpriseCommerce.Application/DependencyInjection/DependencyInjection.cs


21.2 Deixe o arquivo assim
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace EnterpriseCommerce.Application.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
        });

        return services;
    }
}


21.3 Verifique o Program.cs
Abra:
src/EnterpriseCommerce.Api/Program.cs

Confirme que existe a chamada:
builder.Services.AddApplication();

Se ela ainda não existir, adicione antes do builder.Build().
Exemplo:
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);


21.4 Compile
Na raiz da solução:
dotnet build

O resultado esperado é:
Build succeeded.


O que fizemos?
Agora, quando criarmos um Handler, o MediatR será capaz de encontrá-lo automaticamente.
Ainda não existe nenhum Command nem Query, mas toda a infraestrutura já está preparada.

Estrutura até agora
A camada Application deverá ficar semelhante a:
EnterpriseCommerce.Application
│
├── DependencyInjection
│   └── DependencyInjection.cs
│
├── Common
│
├── Products
│
└── EnterpriseCommerce.Application.csproj

As pastas Common e Products serão usadas nos próximos passos.

✅ Objetivo do Passo 21
Configurar o MediatR.
Integrá-lo à Injeção de Dependência.
Garantir que a solução continua compilando.
Quando o dotnet build passar sem erros, seguimos para o Passo 22, onde criaremos nosso primeiro Command (CreateProductCommand).
Perfeito! Agora começamos a implementar CQRS de verdade.
Passo 22 — Criar o primeiro Command
Neste passo não vamos acessar o banco de dados ainda. Vamos apenas definir a mensagem que representa a intenção de criar um produto.

22.1 Criar a estrutura de pastas
Dentro do projeto Application, crie:
EnterpriseCommerce.Application
│
└── Products
    └── Commands
        └── CreateProduct


22.2 Criar o arquivo
src/EnterpriseCommerce.Application/
    Products/
        Commands/
            CreateProduct/
                CreateProductCommand.cs


22.3 Conteúdo do arquivo
using MediatR;

namespace EnterpriseCommerce.Application.Products.Commands.CreateProduct;

public sealed record CreateProductCommand(
    string Name,
    string Description,
    decimal Price,
    int StockQuantity
) : IRequest<Guid>;


O que isso significa?
Esse record representa um pedido para criar um produto.
Ele implementa:
IRequest<Guid>

Isso informa ao MediatR que:
Entrada → CreateProductCommand
Saída → Guid
Ou seja, quando o produto for criado, o Handler retornará o Id do novo produto.

Por que usar record?
No .NET moderno, Commands normalmente são imutáveis.
Por isso usamos:
record

em vez de
class

Isso traz benefícios como:
Imutabilidade
Sintaxe mais enxuta
Comparação por valor
Menos código boilerplate

Estrutura atual
Agora sua camada Application deverá estar assim:
EnterpriseCommerce.Application
│
├── DependencyInjection
│
└── Products
    └── Commands
        └── CreateProduct
            └── CreateProductCommand.cs


Compile
Execute:
dotnet build

Resultado esperado:
Build succeeded.


✅ Objetivo do Passo 22
Você criou o primeiro Command da aplicação.
Ele ainda não faz nada — apenas descreve a intenção de criar um produto.
Essa separação entre intenção (Command) e execução (Handler) é um dos pilares do padrão CQRS.

No Passo 23, vamos implementar o CreateProductCommandHandler, que receberá esse comando, criará a entidade Product, salvará no PostgreSQL usando o ApplicationDbContext e retornará o Guid do novo produto. Esse será o primeiro fluxo funcional completo da aplicação.
Sim — dá pra organizar isso bem claro.
📌 O que aconteceu do “Passo 22” até agora (resumo real do seu fluxo)
Você basicamente passou por uma correção de conflito de versões do Entity Framework Core + PostgreSQL.

🧠 1. O problema inicial
Seu projeto estava assim:
Microsoft.EntityFrameworkCore → 8.0.28
Npgsql.EntityFrameworkCore.PostgreSQL → puxando 9.0.0
E o EF Core 9 exige:
Microsoft.EntityFrameworkCore >= 9.0.0
👉 Resultado:
conflito de dependência
erro NU1605 (downgrade detectado)

⚠️ 2. Erro principal que te travou
Downgrade de pacote detectado:
Microsoft.EntityFrameworkCore de 9.0.0 para 8.0.28

Isso acontecia porque:
o PostgreSQL provider 9.0.0 já estava puxando EF Core 9
você tentava forçar EF Core 8

🔧 3. Primeira tentativa (não resolveu)
Você tentou:
dotnet add Microsoft.EntityFrameworkCore --version 8.0.28

👉 Isso não funcionou porque o outro pacote exigia 9.0.0

🔍 4. Diagnóstico que você fez corretamente
Você rodou:
dotnet list package

E descobriu o ponto-chave:
Npgsql.EntityFrameworkCore.PostgreSQL 9.0.0
→ exige Microsoft.EntityFrameworkCore (>= 9.0.0)

👉 Ou seja: o problema não era EF Core isolado, era o conjunto todo desalinhado

🚀 5. Solução correta aplicada
Você alinhou TUDO para a mesma major version:
Atualizou para EF Core 9:
dotnet add Microsoft.EntityFrameworkCore --version 9.0.0
dotnet add Microsoft.EntityFrameworkCore.Design --version 9.0.0
dotnet add Npgsql.EntityFrameworkCore.PostgreSQL --version 9.0.0


✅ 6. Resultado final
Depois disso:
restore funcionou
build passou
projeto compilou sem erros
Compilação com êxito.
0 Aviso(s)
0 Erro(s)


📦 7. Estado atual do projeto (importante)
Agora você está com:
.NET 8 (target framework)
EF Core 9 (packages)
Npgsql 9 (PostgreSQL provider)
👉 Isso é compatível no nível de runtime, mas não é o mais “clean” arquiteturalmente

📁 8. Sobre “organização dos arquivos”
Estrutura típica do seu projeto (baseando no que você mostrou):
EnterpriseCommerce/
│
├── EnterpriseCommerce.sln
│
├── src/
│   ├── EnterpriseCommerce.Api/
│   │   ├── Controllers/
│   │   ├── Program.cs
│   │   ├── appsettings.json
│   │   └── EnterpriseCommerce.Api.csproj
│   │
│   ├── EnterpriseCommerce.Application/
│   │   ├── Services/
│   │   ├── DTOs/
│   │   └── EnterpriseCommerce.Application.csproj
│   │
│   ├── EnterpriseCommerce.Domain/
│   │   ├── Entities/
│   │   ├── Enums/
│   │   └── EnterpriseCommerce.Domain.csproj
│   │
│   └── EnterpriseCommerce.Infrastructure/
│       ├── Data/
│       │   ├── AppDbContext.cs
│       │   └── Configurations/
│       ├── Repositories/
│       └── EnterpriseCommerce.Infrastructure.csproj


📌 9. “Terminamos o passo 23?”
👉 Sim — do ponto de vista de infraestrutura de dependências e build, você já terminou essa etapa.
Você concluiu:
setup do EF Core
alinhamento de versões
restore funcionando
build passando

🧭 Se quiser continuar (próximo passo lógico)
O próximo passo normalmente seria:
👉 Passo 24 (provável)
Criar DbContext
Configurar PostgreSQL no Program.cs
Criar primeira migration

Se quiser, posso te guiar exatamente nisso agora e montar:
AppDbContext
connection string
migration inicial
e seed de dados básico
Só me fala 👍

