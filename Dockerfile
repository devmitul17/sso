FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /usr/src/app
EXPOSE 80
EXPOSE 443

FROM base AS final
WORKDIR /usr/src/app
COPY /publish .
ENTRYPOINT ["dotnet", "AuthApp.Api.dll"]
