# Preparação da implantação — JotaStore

## Estado verificado

Preparação executada em 28/11/2026 (America/Maceio), a partir do commit `6a98ca2`, na branch local
`implantacao-senai`. O projeto usa ASP.NET Core `net10.0`, Entity Framework Core
`10.0.11` e o provedor **SQL Server**, compatível com Azure SQL Database.

Foram concluídos a restauração das dependências, a compilação Release, a geração
da migração inicial, do script SQL idempotente, da pasta de publicação e do bundle
de migrações para Linux x64. Após a correção de dependência descrita abaixo, a
compilação e a publicação terminaram com **zero avisos e zero erros**. A auditoria
NuGet não apontou pacotes vulneráveis nas fontes consultadas nessa execução.

**O banco de dados ainda não foi criado nem recebeu a migração; a publicação no
Azure não ocorreu.** Não foram executados testes de integração com SQL Server nem
testes funcionais completos. Compilar e gerar os artefatos não comprova que o
sistema já esteja acessível no cliente.

## Reproduzir a preparação

Pré-requisitos: SDK .NET 10, Git e acesso ao NuGet. Foi utilizado o SDK `10.0.404`
com runtime `10.0.15`, instalado em diretório isolado. O manifesto
`dotnet-tools.json` fixa a ferramenta `dotnet-ef` em `10.0.11`.

Execute na raiz do repositório:

```bash
dotnet tool restore
dotnet restore Ecommerce.API.csproj --runtime linux-x64
dotnet build Ecommerce.API.csproj --configuration Release --no-restore --verbosity normal
dotnet list Ecommerce.API.csproj package --vulnerable --include-transitive
dotnet publish Ecommerce.API.csproj --configuration Release --no-restore --output artifacts/publish --verbosity normal
dotnet ef migrations script --idempotent --context ApplicationDbContext --configuration Release --output Deployment/001_CriacaoInicial.sql
dotnet ef migrations bundle --self-contained --target-runtime linux-x64 --context ApplicationDbContext --configuration Release --output artifacts/migrationsbundle --force
```

A migração `20261129015409_CriacaoInicial` já está versionada. Ela foi criada com
`dotnet ef migrations add CriacaoInicial --context ApplicationDbContext
--output-dir Migrations --configuration Release`; não repita esse comando para
reproduzir os artefatos existentes.

`artifacts/publish` contém o aplicativo e os arquivos estáticos. Essa publicação
depende do runtime ASP.NET Core 10 no servidor. `artifacts/migrationsbundle` é um
executável Linux x64 autossuficiente para aplicar as migrações, sem precisar do
SDK no destino. Os binários ficam fora do Git. `Directory.Build.props` também
exclui `artifacts/` das entradas de compilações posteriores.

## Configuração de produção e aplicação da migração

O código lê `GetConnectionString("DefaultConnection")`. Configure, de forma
segura, **`ConnectionStrings__DefaultConnection`** no ambiente de produção com a
conexão real do SQL Server/Azure SQL. No App Service, também é possível usar a
seção de cadeias de conexão com o nome **`DefaultConnection`** e o tipo SQLAzure.
Defina `ASPNETCORE_ENVIRONMENT=Production`. A conexão local de desenvolvimento
não deve ser utilizada no servidor.

O banco e a conectividade precisam existir, e a identidade usada para a migração
precisa ter permissão para alterar o esquema. Não grave senhas no repositório,
nos logs, nos comandos capturados em prints ou no manual entregue.

Depois de configurar o ambiente e revisar a migração, copie o bundle para junto
de `appsettings.json` na pasta publicada. Na raiz do repositório, a preparação
dessa pasta pode ser feita com:

```bash
cp artifacts/migrationsbundle artifacts/publish/migrationsbundle
```

No destino Linux, dentro da pasta publicada e com a conexão já fornecida pelo
ambiente, os comandos serão:

```bash
export ASPNETCORE_ENVIRONMENT=Production
chmod +x migrationsbundle
./migrationsbundle
dotnet Ecommerce.API.dll
```

No App Service, o serviço gerencia a inicialização do aplicativo; a última linha
acima é o comando de execução manual para um servidor Linux. A aplicação da
migração deve ocorrer uma vez por implantação, em local com acesso ao banco.

Como alternativa ao bundle, um responsável pelo banco pode revisar e executar
`Deployment/001_CriacaoInicial.sql`. O script verifica o histórico de migrações
do EF para evitar reaplicar uma migração já registrada. Isso não resolve
automaticamente conflitos com tabelas preexistentes criadas fora desse
histórico; avalie esse caso antes da execução. Não é necessário executar os dois
métodos para a mesma implantação.

## Dados fictícios e verificação funcional pendente

A migração cria oito tabelas de negócio e o histórico do EF; ela não insere dados
iniciais. Antes de demonstrar o fluxo de compras, cadastre pelo menos um
**funcionário fictício**, além dos clientes e produtos de teste. A tela de
compras carrega os funcionários em `GET /api/funcionario`. O cadastro pode ser
feito pela API `POST /api/funcionario`, com JSON fictício como:

```json
{
  "fucNome": "Funcionário de demonstração",
  "fucSalario": 2000.0,
  "fucCargo": "Atendente de teste",
  "fucDataContratacao": "2026-11-29T00:00:00"
}
```

Esse cadastro ainda não foi executado. Após o envio, consulte a listagem e
confirme a persistência no banco. Em seguida, valide os cadastros, as consultas e
o registro de compra com dados fictícios, guardando prints reais da publicação
e dos resultados. Este preparo não altera as regras de negócio do projeto.

## Correção mínima da dependência e evidências

A compilação original concluiu com dois avisos NuGet: `NU1902` e `NU1903` para
`System.Security.Cryptography.Pkcs 9.0.11`, trazido pela cadeia
`Microsoft.EntityFrameworkCore.SqlServer → Microsoft.Data.SqlClient → Pkcs`.
Foi acrescentada uma referência explícita a **`System.Security.Cryptography.Pkcs
9.0.21`**, versão corrigida da mesma linha. As dependências foram restauradas,
auditadas, e o aplicativo e o bundle foram gerados novamente. A ausência de
avisos nessa auditoria não substitui os testes funcionais ou uma revisão de
segurança da aplicação.

Avisos oficiais que fundamentam a atualização:

- <https://github.com/advisories/GHSA-2fmv-rv2c-59x7>
- <https://github.com/advisories/GHSA-846f-f764-76mx>

Os logs integrais desta execução foram preservados fora do repositório, em
`/workspace/scratch/64bafad282c5/jotastore-evidence/logs/`, incluindo
`02-restore-original.log`, `03-build-original.log`,
`12-restore-after-patch.log`, `13-audit-after-patch.log`,
`14-build-after-patch.log`, `15-publish-after-patch.log` e
`16-bundle-after-patch.log`. Os logs de build e publish após o ajuste contêm a
saída completa de `--verbosity normal`, sem substituir os registros originais.

## Referências de publicação

- [Implantar ASP.NET Core e Azure SQL no App Service](https://learn.microsoft.com/pt-br/azure/app-service/tutorial-dotnetcore-sqldb-app)
- [Publicar um aplicativo Web ASP.NET pelo Visual Studio no Windows](https://learn.microsoft.com/pt-br/visualstudio/deployment/quickstart-deploy-aspnet-web-app)
- [Aplicar migrações do Entity Framework Core](https://learn.microsoft.com/pt-br/ef/core/managing-schemas/migrations/applying)
- [Configurar aplicativos no App Service](https://learn.microsoft.com/pt-br/azure/app-service/configure-common)
