# Enzo (solution) / Gabriel (project) - Controle de Pacientes e Consultas (Exercício 3)
Projeto criado seguindo o mesmo padrão (Minimal API .NET 8, EF Core + SQLite, DTOs, validação, migrations).

- Solução: Enzo.sln
- Projeto: src/Gabriel
- Banco (connection string): Enzo_Gabriel.db (SQLite)
- Migrations incluídas em Gabriel/Migrations (scaffolded)

Como usar:
1. Extraia o ZIP e abra Enzo.sln no Visual Studio ou VS Code (C# extension).
2. Abra terminal na pasta src/Gabriel.
3. dotnet restore
4. dotnet build
5. dotnet run (o app aplicará Database.Migrate() e criará Enzo_Gabriel.db automaticamente)
6. Use src/Gabriel/test.http para testar os endpoints no REST Client do VS Code.
