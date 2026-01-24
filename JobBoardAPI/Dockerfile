# stage 1:Build the application
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

#copy project  files
COPY ["JobBoardAPI.csproj", "./"]

#Restore the dependencies
RUN dotnet restore "JobBoardAPI.csproj"

#copy all sourse  code
COPY . .

#Build the application
RUN  dotnet  build  "JobBoardAPI.csproj" -c Release -o /app/build

#publish the application
RUN dotnet publish "JobBoardAPI.csproj" -c Release -o /app/publish

#stagwe 2 : create the runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

#copy the published files from build stage
COPY --from=build /app/publish .

#Exposing the port
EXPOSE 5000
EXPOSE 5001

#Set the entry point for the application
ENTRYPOINT ["dotnet", "JobBoardAPI.dll"]