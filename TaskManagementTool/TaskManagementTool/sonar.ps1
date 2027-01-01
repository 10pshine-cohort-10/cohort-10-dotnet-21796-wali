# Usage: ./sonar.ps1 -Token <your SonarQube token>   (SonarQube running at http://localhost:9000)
param([Parameter(Mandatory)][string]$Token)
Push-Location backend
dotnet sonarscanner begin /k:"task-management-api" /d:sonar.host.url="http://localhost:9000" /d:sonar.token="$Token"
dotnet build TaskManagement.sln
dotnet sonarscanner end /d:sonar.token="$Token"
Pop-Location
Push-Location frontend
npx @sonar/scan "-Dsonar.host.url=http://localhost:9000" "-Dsonar.token=$Token"
Pop-Location
