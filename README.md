# Clínica Vida Plena

Sistema de gerenciamento de consultas desenvolvido durante o curso de Análise e Desenvolvimento de Sistemas da UNIASSELVI.

O projeto surgiu a partir de um estudo de caso de uma clínica com quatro unidades que precisava melhorar a organização dos atendimentos, evitar conflitos de horários e centralizar as informações dos pacientes.

## Funcionalidades

- Login e controle de acesso por perfil de usuário.
- Cadastro de pacientes, profissionais e unidades.
- Gerenciamento de usuários.
- Configuração dos horários de atendimento.
- Agendamento, reagendamento e cancelamento de consultas.
- Controle de conflitos de horários.
- Acompanhamento da situação das consultas.
- Dashboard com indicadores de atendimento.
- Registro de auditoria das operações.

## Tecnologias

### Back-end

- C# e .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- JWT
- Swagger

### Front-end

- React
- JavaScript
- Vite
- CSS

## Estrutura do projeto

O back-end foi dividido em quatro projetos para facilitar a organização e a manutenção do código.

- `ClinicaVidaPlena.Api` — Controllers e endpoints da API.
- `ClinicaVidaPlena.Application` — Camada de aplicação.
- `ClinicaVidaPlena.Domain` — Entidades e enums.
- `ClinicaVidaPlena.Infrastructure` — Persistência e migrations.
- `vida-plena-web` — Interface web desenvolvida em React.

## Executando localmente

Para executar o projeto, é necessário ter o .NET 10 SDK, Node.js e PostgreSQL instalados.

As configurações do banco de dados e da autenticação devem ser realizadas localmente, pois as credenciais não fazem parte do repositório.

Com o ambiente configurado, execute o back-end na raiz do projeto:

```bash
dotnet run --project ClinicaVidaPlena.Api
```

Para iniciar o front-end, abra outro terminal:

```bash
cd vida-plena-web
npm install
npm run dev
```

## Considerações

O projeto foi desenvolvido com foco no aprendizado e na aplicação prática dos conhecimentos de desenvolvimento full-stack, desde a modelagem do banco de dados até a integração entre a API e a interface.

A aplicação representa uma primeira versão funcional, com espaço para melhorias e novas funcionalidades.

## Autor

Gustavo Dalla Costa Bombassaro

Análise e Desenvolvimento de Sistemas — UNIASSELVI

Imersão Profissional: Implementação de uma Aplicação — 2026
