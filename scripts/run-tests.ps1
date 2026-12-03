$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root

if (Test-Path TestResults) {
    Remove-Item TestResults -Recurse -Force
}

dotnet test server/FitnessCenter.slnx -c Release --collect:"XPlat Code Coverage" --results-directory TestResults --logger "trx;LogFileName=server.trx"
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

dotnet tool restore
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

dotnet reportgenerator "-reports:TestResults/**/coverage.cobertura.xml" "-targetdir:TestResults/coverage-html" "-reporttypes:Html"
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Push-Location client
npx ng test --watch=false --coverage --coverage-reporters=text-summary --coverage-reporters=html --coverage-reporters=cobertura --reporters=junit --reporters=default --output-file=../TestResults/client.junit.xml
$code = $LASTEXITCODE
Pop-Location
if ($code -ne 0) { exit $code }

Push-Location e2e
npx playwright test
$code = $LASTEXITCODE
Pop-Location
if ($code -ne 0) { exit $code }

Write-Output "API coverage: TestResults/coverage-html/index.html"
Write-Output "API results: TestResults/server.trx"
Write-Output "Client results: TestResults/client.junit.xml"
Write-Output "Client coverage: client/coverage/index.html"
Write-Output "User scenario: e2e/playwright-report/index.html"
