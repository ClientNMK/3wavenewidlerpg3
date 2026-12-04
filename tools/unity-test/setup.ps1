# 원본을 건드리지 않고 시험할 복사본을 만든다. 처음에는 Unity가 Library를 새로 만들어 몇 분 걸린다.
$root = Resolve-Path "$PSScriptRoot\..\..\projectP"; $copy = "$env:TEMP\ppcopy"
foreach ($d in 'Assets','Packages','ProjectSettings') { robocopy "$root\$d" "$copy\$d" /MIR /NFL /NDL /NJH /NJS /NP | Out-Null }
New-Item -ItemType Directory -Force "$copy\Assets\Editor" | Out-Null
Copy-Item "$PSScriptRoot\Temp.cs" "$copy\Assets\Editor\Temp.cs" -Force
"복사본: $copy"; exit 0
