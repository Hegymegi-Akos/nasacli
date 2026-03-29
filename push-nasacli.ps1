param(
  [string]$RepoUrl = "https://github.com/Hegymegi-Akos/nasacli.git",
  [string]$CommitMessage = "Initial commit - NASACLI"
)

Write-Host "push-nasacli script: kezdõ lépések"

function Ensure-Git {
    if (Get-Command git -ErrorAction SilentlyContinue) { return $true }
    Write-Host "Git nincs telepítve. Megpróbálom telepíteni winget-tel..."
    if (Get-Command winget -ErrorAction SilentlyContinue) {
        winget install --id Git.Git -e --source winget --accept-package-agreements --accept-source-agreements
        Start-Sleep -Seconds 2
        # new shell may be required; try to locate git
        if (Get-Command git -ErrorAction SilentlyContinue) { return $true }
    }
    Write-Host "Git telepítése sikertelen. Kérlek telepítsd manuálisan: https://git-scm.com/download/win"
    return $false
}

if (-not (Ensure-Git)) { exit 1 }

Write-Host "Git verzió: $(git --version)"

# Ensure git user config
if (-not (git config --global user.name)) {
    Write-Host "Nincs globális user.name. Állíts be egyet (Enter hagyás esetén 'Your Name')"
    $name = Read-Host "Git user.name (globális)"
    if ([string]::IsNullOrWhiteSpace($name)) { $name = "Your Name" }
    git config --global user.name "$name"
}
if (-not (git config --global user.email)) {
    Write-Host "Nincs globális user.email. Állíts be egyet"
    $email = Read-Host "Git user.email (globális)"
    if ([string]::IsNullOrWhiteSpace($email)) { $email = "you@example.com" }
    git config --global user.email "$email"
}

# init repo if needed
if (-not (Test-Path .git)) { git init }

# add and commit
git add .
$commitOutput = git commit -m "$CommitMessage" 2>&1
if ($LASTEXITCODE -ne 0) {
    Write-Host "Commit sikertelen vagy nincs változás: $commitOutput"
} else { Write-Host "Committed: $CommitMessage" }

# set remote
git remote remove origin 2>$null
git remote add origin $RepoUrl

# ensure main branch
git branch -M main

Write-Host "Megpróbálok push-olni a távoli repóba: $RepoUrl"
Write-Host "Ha HTTPS-t használsz, a push kéri a GitHub felhasználónév + PAT (token) párost. SSH esetén gyõzõdj meg, hogy az SSH kulcs be van állítva."

git push -u origin main

if ($LASTEXITCODE -ne 0) {
    Write-Host "Push sikertelen. Ellenõrizd a hitelesítést (HTTPS: PAT vagy SSH kulcs)."
    Write-Host "Ha szeretnéd, segítek PAT vagy SSH beállításában."
} else {
    Write-Host "Push sikeres."
}
