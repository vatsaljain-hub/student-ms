FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Student-management-system.csproj", "."]
RUN dotnet restore "Student-management-system.csproj"
COPY . .
RUN dotnet build "Student-management-system.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Student-management-system.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Student-management-system.dll"]
