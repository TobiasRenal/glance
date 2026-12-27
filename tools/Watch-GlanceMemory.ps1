param(
    [Parameter(Mandatory)][int]$ProcessId,
    [ValidateRange(1,1440)][int]$Minutes = 120
)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$process = Get-Process -Id $ProcessId
if ($process.ProcessName -notin 'Glance','BatteryWidget' -or !$process.Path.StartsWith("$root\bin\",[StringComparison]::OrdinalIgnoreCase)) {
    throw 'Expected a Glance instance from this workspace.'
}
$log = Join-Path $root "bin\Memory-$ProcessId.csv"
if (Test-Path $log) { $log = Join-Path $root ("bin\Memory-{0}-{1}.csv" -f $ProcessId,[DateTime]::UtcNow.Ticks) }
$started = [DateTime]::UtcNow
function Write-GlanceSample([string]$stage) {
    $process.Refresh()
    [pscustomobject]@{
        utc = [DateTime]::UtcNow.ToString('o')
        elapsedSeconds = [int]([DateTime]::UtcNow - $started).TotalSeconds
        stage = $stage
        workingKiB = [long]($process.WorkingSet64 / 1KB)
        privateKiB = [long]($process.PrivateMemorySize64 / 1KB)
        handles = $process.HandleCount
        cpuMs = [long]$process.TotalProcessorTime.TotalMilliseconds
    } | Export-Csv -Path $log -NoTypeInformation -Append
}
Write-GlanceSample 'start'
for ($minute = 1; $minute -le $Minutes; $minute++) {
    if ($process.WaitForExit(60000)) { break }
    if ($minute -eq $Minutes) { Write-GlanceSample 'done' }
    else { Write-GlanceSample 'sample' }
}
$samples = @(Import-Csv $log)
$last = $samples[-1]
# Compare like-sized windows instead of two individual peaks. Skip the first ten minutes.
$steady = @($samples | Where-Object { [int]$_.elapsedSeconds -ge 600 })
$summary = [ordered]@{
    complete = $last.stage -eq 'done'
    elapsedSeconds = [int]$last.elapsedSeconds
    samples = $samples.Count
    peakWorkingMiB = [Math]::Round(($samples | Measure-Object workingKiB -Maximum).Maximum / 1024,2)
    peakPrivateMiB = [Math]::Round(($samples | Measure-Object privateKiB -Maximum).Maximum / 1024,2)
}
if ($steady.Count -ge 20) {
    foreach ($metric in 'privateKiB','workingKiB','handles') {
        $firstMean = ($steady | Select-Object -First 10 | Measure-Object $metric -Average).Average
        $lastMean = ($steady | Select-Object -Last 10 | Measure-Object $metric -Average).Average
        $summary["delta_$metric"] = [Math]::Round($lastMean - $firstMean,1)
    }
}
$summary | ConvertTo-Json | Set-Content -Encoding UTF8 ([IO.Path]::ChangeExtension($log,'json'))
