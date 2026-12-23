$ErrorActionPreference = 'Stop'

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$rootDir = Split-Path -Parent $scriptDir
$icoPath = Join-Path $scriptDir 'kisaan-sathi.ico'
$outExe = Join-Path $rootDir 'Kisaan-Sathi.exe'
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'

if (-not (Test-Path $csc)) { throw "C# compiler not found at $csc" }
if (-not (Test-Path $icoPath)) { throw "Icon file not found at $icoPath" }

$images = @(
  'kisaan-sathi-icon.jpeg',
  'drPushpendra Tyagi.jpeg',
  'Kaushal Dubey.jpeg',
  'Dilshaj Ashrafi.jpeg',
  'Abhishek Kumar Singh.jpeg',
  'Gaurrav Raj.jpeg'
)

$resArgs = @()
foreach ($img in $images) {
  $full = Join-Path $rootDir $img
  if (Test-Path $full) {
    $resArgs += "/resource:$full,$img"
  } else {
    Write-Warning "Image not found: $full"
  }
}

$sources = @(
  (Join-Path $scriptDir 'DataModels.cs'),
  (Join-Path $scriptDir 'KisaanData.cs'),
  (Join-Path $scriptDir 'NativeServices.cs'),
  (Join-Path $scriptDir 'MainForm.cs'),
  (Join-Path $scriptDir 'Program.cs')
)

& $csc `
  /nologo `
  /target:winexe `
  /optimize+ `
  /platform:anycpu `
  "/out:$outExe" `
  "/win32icon:$icoPath" `
  @resArgs `
  /reference:System.dll `
  /reference:System.Core.dll `
  /reference:System.Drawing.dll `
  /reference:System.Security.dll `
  /reference:System.Windows.Forms.dll `
  /reference:System.Web.Extensions.dll `
  /reference:System.Xml.dll `
  @sources

if ($LASTEXITCODE -ne 0) { throw "csc.exe failed with exit code $LASTEXITCODE" }

$sizeKb = [math]::Round((Get-Item $outExe).Length / 1KB, 1)
Write-Output "Built NATIVE $outExe ($sizeKb KB)"
