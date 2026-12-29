

# generate-tree.ps1

function Get-ProjectType($csprojPath) {
    if (-not (Test-Path $csprojPath)) { return "" } 
    try {
        # Build the pattern in a variable to avoid parsing issues with the '>' character
        $pattern = '<Project Sdk="([^"]+)"' + '>'
        # Use -LiteralPath to avoid issues with paths containing special characters
        $sdkLine = Select-String -LiteralPath $csprojPath -Pattern $pattern>
        if ($sdkLine) {
            $sdk = $sdkLine.Matches[0].Groups[1].Value
            if ($sdk -eq "Microsoft.NET.Sdk.Web") { return "(Proyecto ASP.NET Core Web API)" }
            if ($sdk -eq "Microsoft.NET.Sdk") { return "(Librería de Clases)" }
        }
    } catch {}
    return ""
}

function Print-Tree($path, $prefix, $projectRootPath) {
    $exclude = @('bin', 'obj', 'Properties', '.vs', '.git', '.github')
    try {
        $items = Get-ChildItem -LiteralPath $path -ErrorAction Stop | Where-Object { $_.Name -notin $exclude }
    }
    catch { return }
    
    if($path -eq $projectRootPath) {
        $items = $items | Where-Object { $_.PSIsContainer -or $_.Name -in @('Program.cs', 'DependencyInjection.cs')}
    }

    $itemCount = $items.Count
    for ($i = 0; $i -lt $itemCount; $i++) {
        $item = $items[$i]
        $isLast = ($i -eq ($itemCount - 1))
        if ($isLast) {
            $marker = "\-- "
            $newPrefix = $prefix + "    "
        } else {
            $marker = "+-- "
            $newPrefix = $prefix + "|   "
        }

        if ($item.PSIsContainer) {
            Write-Host "$prefix$marker" -NoNewline
            # Using a simple folder indicator instead of emoji
            Write-Host "[DIR] $($item.Name)"
            Print-Tree -Path $item.FullName -prefix $newPrefix -projectRootPath $projectRootPath
        } else {
            Write-Host "$prefix$marker$($item.Name)"
        }
    }
}

# Set output encoding to UTF8 to handle special characters if any were present
$PSDefaultParameterValues['Out-File:Encoding'] = 'utf8'

$slnFile = Get-ChildItem -Path . -Filter *.sln | Select-Object -First 1
if (-not $slnFile) {
    Write-Host "No .sln file found."
    exit
}

Write-Host "Solution '$($slnFile.Name)'"

# Reading file content as UTF8
$slnContent = Get-Content -LiteralPath $slnFile.FullName -Encoding utf8
# Corrected and simplified regex
$projectLines = $slnContent | Select-String -Pattern 'Project\("{[^}]+\}"\) = "([^\"]+)", "([^\"]+)"'

$projects = @()
foreach ($line in $projectLines) {
    $projectPath = $line.Matches[0].Groups[2].Value.Replace('\', '/') # Normalize path separators

    # Filter out non-project entries like solution folders
    if (-not $projectPath.EndsWith(".csproj")) {
        continue
    }

    $projects += [pscustomobject]@{
        Name = $line.Matches[0].Groups[1].Value
        Path = $projectPath
    }}

for ($i = 0; $i -lt $projects.Count; $i++) {
    $project = $projects[$i]
    $isLastProject = ($i -eq ($projects.Count - 1))
    $projectMarker = if ($isLastProject) { "\-- " } else { "+-- " }
    
    $projectFullPath = Join-Path -Path $slnFile.DirectoryName -ChildPath $project.Path
    $projectDir = Split-Path -Path $projectFullPath -Parent
    $projectType = Get-ProjectType -csprojPath $projectFullPath

    Write-Host "$projectMarker" -NoNewline
    Write-Host "[PROJ] $($project.Name) $projectType"
    
    $treePrefix = if ($isLastProject) { "    " } else { "|   " }
    if (Test-Path $projectDir) {
        Print-Tree -Path $projectDir -prefix $treePrefix -projectRootPath $projectDir
    }
}
