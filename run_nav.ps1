$ErrorActionPreference = "Continue"
$mavisExe = "mavis"
$url = "http://localhost:5050/articles"
$json = "{`"url`":`"$url`"}"
Write-Host "JSON: $json"
& $mavisExe browser tool navigate $json
