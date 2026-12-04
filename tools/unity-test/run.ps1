# 예: run.ps1 wall        tests\wall.txt 시험을 실행한다.
#     run.ps1 -Method X   Temp.cs의 씬·프리팹 수정 메서드 X만 실행한다.
param($Test, $Method)
$copy = "$env:TEMP\ppcopy"; $env:SHOT_DIR = "$PSScriptRoot\shots"; New-Item -ItemType Directory -Force $env:SHOT_DIR | Out-Null
$unity = 'C:\Program Files\Unity\Hub\Editor\2022.3.62f3-x86_64\Editor\Unity.exe'
function Invoke-Unity($options, $log, $limit) {
  $p = Start-Process $unity -ArgumentList "-batchmode $options -projectPath `"$copy`" -logFile `"$PSScriptRoot\$log`"" -PassThru; $h = $p.Handle
  if (-not $p.WaitForExit($limit)) { 'TIMEOUT'; $p.Kill() }
  Select-String "$PSScriptRoot\$log" -Pattern 'error CS|^\w*Exception|^\[TEMP\]' -Encoding UTF8 | ForEach-Object Line | Select-Object -Unique
  "종료 코드 $($p.ExitCode)"
}
if ($Method) { Invoke-Unity "-quit -executeMethod Temp.$Method" 'apply.log' 900000; exit }
node "$PSScriptRoot\tick.js" "$copy\Assets\Editor\Temp.cs" "$PSScriptRoot\tests\$Test.txt"
Invoke-Unity '-executeMethod Temp.Play' 'play.log' 900000
