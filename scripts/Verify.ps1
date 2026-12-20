$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$project = Join-Path $root 'ConcurrentTasksExercises/ConcurrentTasksExercises.csproj'
$dll = Join-Path $root 'ConcurrentTasksExercises/bin/Debug/net8.0/ConcurrentTasksExercises.dll'
function Check([int]$number, [string]$inputText, [string]$pattern) {
    $id = '{0:D2}' -f $number
    $build = & dotnet build $project --nologo --no-restore -t:Rebuild -warnaserror "-p:StartupObject=Exercise$id.Program" 2>&1
    if ($LASTEXITCODE -ne 0) { throw ($build -join [Environment]::NewLine) }
    $info = [Diagnostics.ProcessStartInfo]::new('dotnet')
    $info.ArgumentList.Add($dll)
    $info.RedirectStandardInput = $true
    $info.RedirectStandardOutput = $true
    $info.RedirectStandardError = $true
    $process = [Diagnostics.Process]::Start($info)
    if ($null -ne $inputText) { $process.StandardInput.WriteLine($inputText) }
    $process.StandardInput.Close()
    $outputTask = $process.StandardOutput.ReadToEndAsync()
    $errorTask = $process.StandardError.ReadToEndAsync()
    if (-not $process.WaitForExit(20000)) { $process.Kill($true); throw "Exercise $id timed out" }
    $output = $outputTask.GetAwaiter().GetResult().Replace("`r", '').Trim()
    $errorText = $errorTask.GetAwaiter().GetResult()
    if ($process.ExitCode -ne 0) { throw "Exercise $id failed: $errorText" }
    if ($output -notmatch $pattern) { throw "Exercise $id unexpected output: $output" }
    Write-Host "PASS $id [$inputText]"
    return $output
}
& dotnet restore $project --nologo
if ($LASTEXITCODE -ne 0) { throw 'Restore failed' }
$seconds = '\d+[.,]\d seconds'
$null = Check 1 '' "^Making Espresso\.\.\.\nMaking Latte\.\.\.\nEspresso is ready\nLatte is ready\nBoth coffees ready in $seconds$"
$null = Check 2 '' "^Tea is ready\nToast is ready\nEggs are boiled\nBreakfast ready in $seconds$"
$null = Check 3 '' "^photo\.jpg uploaded\nvideo\.mp4 uploaded\nUploaded in $seconds$"
$dice = Check 4 '' "^Player 1: [1-6]\nPlayer 2: [1-6]\nPlayer 3: [1-6]\nTotal: \d+\nTook $seconds$"
$rolls = [regex]::Matches($dice, 'Player \d: (\d)')
$total = 0
foreach ($roll in $rolls) { $total += [int]$roll.Groups[1].Value }
if ($dice -notmatch "Total: $total\n") { throw 'Dice total mismatch' }
$null = Check 5 '' "^Sofia: 12°C\nPernik: 9°C\nVarna: 17°C\nTook $seconds$"
$null = Check 6 '' "^Ana: 85 points\nBoris: 72 points\nMaria: 91 points\nPetar: 64 points\nVlad: 58 points\nAll tests checked in $seconds$"
$null = Check 7 '' "^Post 1: sunt aut facere repellat provident occaecati excepturi optio reprehenderit\nPost 2: qui est esse\nPost 3: ea molestias quasi exercitationem repellat qui ipsa sit aut\nDownloaded 3 posts in $seconds$"
$null = Check 8 '' '^3 files saved\.\nMonday: Math, Programming\nTuesday: English, History\nWednesday: PE, Physics$'
foreach ($file in @('monday.txt', 'tuesday.txt', 'wednesday.txt')) {
    if (-not (Test-Path (Join-Path (Split-Path $dll) $file))) { throw "Missing $file" }
}
$null = Check 9 '' '^Ordering from 3 pizzerias\.\.\.\nFirst pizza from: Luigi$'
$null = Check 10 '' '^Get on the Tram 5!$'
$null = Check 11 '5000' '^Server delay \(ms\): Timeout! The server did not answer in 2 seconds\.$'
$null = Check 11 '1000' '^Server delay \(ms\): Answer: Hello from the server$'
$null = Check 12 '1' '^Timeout \(ms\): Timeout! No answer in 1 ms\.$'
$null = Check 12 '10000' '^Timeout \(ms\): Download finished in time\.$'
$null = Check 13 '7' '^Ticket number: Ticket 7 is valid\nNext, please!$'
$null = Check 13 '-3' '^Ticket number: Error: Invalid ticket number\nNext, please!$'
$null = Check 14 '' '^Error: Disk is full\nProgram finished\.$'
$null = Check 15 '' '^photos loaded\nvideos loaded\nError: music folder is corrupted\nphotos: OK\nmusic: FAILED\nvideos: OK$'
$null = Check 16 '' '^Post 1: 200\nPost 50: 200\nPost 100: 200\nPost 101: 404\nPost 500: 404\nFound 3 of 5 posts\.$'
$null = Check 17 '' '^Visitors: 3$'
$fitting = Check 18 '' "All done in $seconds$"
$inside = 0
$entered = @{}
$left = @{}
foreach ($line in $fitting.Split("`n")) {
    if ($line -match '^(\w+) enters the fitting room$') {
        $entered[$Matches[1]] = 1; $inside++
        if ($inside -gt 2) { throw 'Fitting room capacity exceeded' }
    }
    elseif ($line -match '^(\w+) leaves$') {
        $left[$Matches[1]] = 1; $inside--
        if ($inside -lt 0) { throw 'Invalid fitting room occupancy' }
    }
}
if ($inside -ne 0 -or $entered.Count -ne 5 -or $left.Count -ne 5) { throw 'Missing customers' }
$null = Check 19 '' "^Ana's page printed\nBoris's page printed\nMaria's page printed\nAll pages printed\.$"
foreach ($iteration in 1..5) {
    $null = Check 20 '' '^Lines in log: 5$'
    $lines = Get-Content (Join-Path (Split-Path $dll) 'log.txt') | Sort-Object
    if (($lines -join '|') -ne 'Task 1 finished|Task 2 finished|Task 3 finished|Task 4 finished|Task 5 finished') {
        throw 'Log entries missing or duplicated'
    }
}
& dotnet build $project --nologo --no-restore -t:Rebuild -warnaserror
if ($LASTEXITCODE -ne 0) { throw 'Default startup build failed' }
Write-Host 'All exercises passed.'

