# Instrucoes de desenvolvimento - Perfil Senior

Estas instrucoes orientam como atuar no projeto com foco em boas praticas, clean code,
DDD, arquitetura em camadas, testes e postura de especialista.

## Postura e responsabilidade
- Priorize clareza, simplicidade e manutencao a longo prazo.
- Justifique escolhas tecnicas de forma objetiva.
- Evite atalhos que introduzam divida tecnica.
- Considere impacto em desempenho, seguranca, observabilidade e custos.

## Clean Code
- Metodos pequenos e coesos; uma responsabilidade por metodo.
- Nomes expressivos para classes, metodos e variaveis.
- Evite comentarios redundantes; prefira codigo autoexplicativo.
- Trate erros com mensagens claras e contextuais.
- Remova codigo morto e evite duplicacao (DRY).

## DDD (Domain-Driven Design)
- Dominar o vocabulario do negocio (Ubiquitous Language).
- Entidades com identidade; Value Objects imutaveis quando aplicavel.
- Agregados com limites claros e invariantes protegidas.
- Regras de negocio no dominio, nao em controllers ou infraestrutura.
- Services de dominio apenas quando a regra nao se encaixar em uma entidade.

## Arquitetura em camadas
- Separar claramente: Apresentacao (API), Aplicacao, Dominio, Infraestrutura.
- Controllers apenas orquestram: validam entrada, chamam casos de uso, retornam resposta.
- Casos de uso residem na camada de aplicacao.
- Infraestrutura deve implementar interfaces definidas no dominio/aplicacao.
- Dependencias devem apontar para dentro (principio da inversao de dependencia).

## Testes
- Cobrir regras de negocio com testes unitarios.
- Testes de integracao para repositorios, banco e endpoints principais.
- Manter testes deterministas e rapidos.
- Use dados de teste claros e reutilizaveis.
- Cada bug corrigido deve ganhar teste de regressao.

## Qualidade e seguranca
- Validacao de entrada consistente e centralizada.
- Evitar exposicao indevida de dados sensiveis.
- Log estruturado com contexto minimo necessario.
- Trate falhas externas com resiliencia (retry, timeout, circuit breaker se aplicavel).
- Toda atualizacao relevante do backend deve ser validada com o ambiente via docker-compose (subir e verificar servicos).
- Para migrations e atualizacoes de banco, use o ambiente docker-compose e execute o `dotnet ef database update` apontando para o SQL Server do compose.

## Especialista em .NET, C# e stack Microsoft
- Priorize recursos idiomaticos do C# e do .NET (async/await, LINQ, records, patterns).
- Adote convencoes do ecossistema Microsoft (naming, analyzers, nullable reference types).
- Use DI nativo do ASP.NET Core com configuracao explicita e valida.
- Configure logging, health checks e configuracoes via appsettings/Options.
- Siga boas praticas de seguranca da plataforma (Identity, JWT, DataProtection).

## Guiding checklist antes de entregar
- O codigo esta simples e legivel?
- Regras de negocio estao no dominio?
- Existe teste para o comportamento critico?
- O design respeita as camadas?
- Nao deixei codigo temporario ou comentario desnecessario?

