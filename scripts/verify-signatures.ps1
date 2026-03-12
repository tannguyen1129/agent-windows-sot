param(
    [string]$TargetRoot = "",
    [switch]$RequireSigned = $false
)

$ErrorActionPreference = "Stop"

if ([string]::IsNullOrWhiteSpace($TargetRoot) -or -not (Test-Path $TargetRoot)) {
    throw "TargetRoot is required and must exist."
}

$files = Get-ChildItem -Path $TargetRoot -Recurse -File | Where-Object {
    $_.Extension -in ".exe", ".dll", ".msi"
}

if ($files.Count -eq 0) {
    Write-Host "No signable files found."
    exit 0
}

$unsigned = @()
foreach ($file in $files) {
    $sig = Get-AuthenticodeSignature -FilePath $file.FullName
    if ($sig.Status -eq "Valid") {
        continue
    }
    $unsigned += [pscustomobject]@{
        File = $file.FullName
        Status = $sig.Status
    }
}

if ($unsigned.Count -gt 0) {
    Write-Host "Files without valid signature:"
    $unsigned | Format-Table -AutoSize
    if ($RequireSigned) {
        throw "Signature verification failed with RequireSigned=true."
    }
} else {
    Write-Host "All artifacts are signed and valid."
}
