https://dotnet.microsoft.com/pt-br/download/dotnet/8.0


dotnet --version
dotnet new console -n EngDadosScraper
cd EngDadosScraper

dotnet run


dotnet add package Microsoft.Extensions.Configuration
dotnet add package Microsoft.Extensions.Configuration.Json
dotnet add package Microsoft.Extensions.DependencyInjection


dotnet add package Newtonsoft.Json
dotnet add package System.Net.Http

dotnet restore comand o que faz?

Baixa e instala os pacotes NuGet definidos no seu projeto (.csproj).

Garante que todas as dependências externas (como Newtonsoft.Json) estejam disponíveis para compilação.

Cria o arquivo project.assets.json dentro da pasta obj/, que mapeia todos os pacotes e versões usados.
