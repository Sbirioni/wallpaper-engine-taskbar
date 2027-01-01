$fw = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
& "$fw\csc.exe" /nologo /codepage:65001 /target:winexe /optimize "/out:$PSScriptRoot\WallpaperEngineTaskbar.exe" "/lib:$fw,$fw\WPF" /r:PresentationFramework.dll /r:PresentationCore.dll /r:WindowsBase.dll /r:System.Xaml.dll /r:System.Drawing.dll /r:System.Web.Extensions.dll /r:Microsoft.VisualBasic.dll /r:System.Windows.Forms.dll "$PSScriptRoot\WallpaperEngineTaskbar.cs"
if ($LASTEXITCODE) { exit 1 }
$p = Start-Process "$PSScriptRoot\WallpaperEngineTaskbar.exe" '--check' -Wait -PassThru
"self-check exit code: $($p.ExitCode)"
exit $p.ExitCode
