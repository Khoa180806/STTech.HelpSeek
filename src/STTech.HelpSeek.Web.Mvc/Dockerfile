FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

RUN dotnet tool install -g Microsoft.Web.LibraryManager.Cli
RUN ln -s ~/.dotnet/tools/libman /usr/local/bin/libman

WORKDIR /src
COPY ["src/STTech.HelpSeek.Web.Mvc/STTech.HelpSeek.Web.Mvc.csproj", "src/STTech.HelpSeek.Web.Mvc/"]
COPY ["src/STTech.HelpSeek.Web.Core/STTech.HelpSeek.Web.Core.csproj", "src/STTech.HelpSeek.Web.Core/"]
COPY ["src/STTech.HelpSeek.Application/STTech.HelpSeek.Application.csproj", "src/STTech.HelpSeek.Application/"]
COPY ["src/STTech.HelpSeek.Core/STTech.HelpSeek.Core.csproj", "src/STTech.HelpSeek.Core/"]
COPY ["src/STTech.HelpSeek.EntityFrameworkCore/STTech.HelpSeek.EntityFrameworkCore.csproj", "src/STTech.HelpSeek.EntityFrameworkCore/"]
WORKDIR "/src/src/STTech.HelpSeek.Web.Mvc"
RUN dotnet restore 

WORKDIR /src
COPY ["src/STTech.HelpSeek.Web.Mvc", "src/STTech.HelpSeek.Web.Mvc"]
COPY ["src/STTech.HelpSeek.Web.Core", "src/STTech.HelpSeek.Web.Core"]
COPY ["src/STTech.HelpSeek.Application", "src/STTech.HelpSeek.Application"]
COPY ["src/STTech.HelpSeek.Core", "src/STTech.HelpSeek.Core"]
COPY ["src/STTech.HelpSeek.EntityFrameworkCore", "src/STTech.HelpSeek.EntityFrameworkCore"]
WORKDIR "/src/src/STTech.HelpSeek.Web.Mvc"
RUN libman restore
RUN dotnet publish -c Release -o /publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
EXPOSE 80
WORKDIR /app
COPY --from=build /publish .
ENTRYPOINT ["dotnet", "STTech.HelpSeek.Web.Mvc.dll"]
