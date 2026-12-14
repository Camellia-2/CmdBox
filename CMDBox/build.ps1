# 编译 CMDBox，用系统自带的 csc，不需要装 Visual Studio
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) {
    $csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
}
if (-not (Test-Path $csc)) { throw '找不到 .NET Framework 4.x 的 csc.exe' }

$src = Join-Path $root 'src'
$out = Join-Path $root 'CMDBox.exe'
& $csc /nologo /target:winexe /platform:anycpu /optimize+ /codepage:65001 `
    "/out:$out" `
    "/win32icon:$src\app.ico" `
    "/win32manifest:$src\app.manifest" `
    "/resource:$src\data.txt,data.txt" `
    "/resource:$src\about_logo.png,about_logo.png" `
    /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll `
    "$src\AssemblyInfo.cs" "$src\Program.cs" "$src\AboutForm.cs" "$src\MainForm.cs"

if ($LASTEXITCODE -ne 0) { throw "编译失败，退出码 $LASTEXITCODE" }
Write-Host "编译完成: $out"
