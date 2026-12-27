param([string]$CertificateThumbprint, [switch]$UnsignedLocal)
$ErrorActionPreference = 'Stop'
if ((!$CertificateThumbprint) -eq (!$UnsignedLocal)) { throw 'Choose either -CertificateThumbprint or -UnsignedLocal.' }
$root = Split-Path $PSScriptRoot
Push-Location $root
try {
    $version = ([xml](Get-Content Glance.csproj -Raw)).Project.PropertyGroup.Version
    $cli = Join-Path $root 'bin\packaging\vpk.exe'
    if (!(Test-Path $cli)) {
        dotnet tool install vpk --tool-path bin\packaging --version 1.2.161 --allow-roll-forward
        if ($LASTEXITCODE) { throw 'Velopack CLI installation failed' }
    }
    $sign = @()
    if ($CertificateThumbprint) {
        if ($CertificateThumbprint -notmatch '^[0-9a-fA-F]{40}$') { throw 'Invalid certificate thumbprint' }
        $cert = Get-ChildItem Cert:\CurrentUser\My -CodeSigningCert | Where-Object Thumbprint -eq $CertificateThumbprint
        if (!$cert.HasPrivateKey -or !$cert.Verify()) { throw 'A valid, trusted signing certificate with a private key is required' }
        $sign = @('--signParams',"/sha1 $CertificateThumbprint /fd SHA256 /tr http://timestamp.digicert.com /td SHA256")
    }
    $kind = if ($UnsignedLocal) { 'local' } else { 'signed' }
    $dir = Join-Path $root ("bin\dist\$version-$kind-" + (Get-Date -Format yyyyMMdd-HHmmss))
    $publish = Join-Path $dir 'app'
    $packages = Join-Path $dir 'packages'
    dotnet publish Glance.csproj -c Release -r win-x64 --self-contained true -p:DebugType=None -p:DebugSymbols=false -o $publish
    if ($LASTEXITCODE) { throw 'Standalone publish failed' }
    Copy-Item LICENSE,THIRD-PARTY.md,CHANGELOG.md -Destination $publish
    $nugetRoot = (Get-Content obj\project.assets.json -Raw | ConvertFrom-Json).packageFolders.PSObject.Properties.Name | Select-Object -First 1
    $frameworks = (Get-Content "$publish\Glance.runtimeconfig.json" -Raw | ConvertFrom-Json).runtimeOptions.includedFrameworks
    foreach ($framework in $frameworks) {
        $runtime = Join-Path $nugetRoot "$($framework.name).Runtime.win-x64\$($framework.version)"
        $notices = Get-ChildItem $runtime -File | Where-Object Name -Match '^(LICENSE(\.TXT)?|THIRD-PARTY-NOTICES.TXT)$'
        if (!$notices) { throw "Missing license for $($framework.name)" }
        foreach ($notice in $notices) {
            Copy-Item -LiteralPath $notice.FullName -Destination "$publish\$($framework.name)-$($notice.Name)"
        }
    }
    & $cli pack --packId TobiasRenal.Glance --packVersion $version --packAuthors TobiasRenal --packTitle Glance --mainExe Glance.exe --icon Glance.ico --runtime win-x64 --packDir $publish --outputDir $packages --shortcuts StartMenuRoot @sign
    if ($LASTEXITCODE) { throw 'Packaging failed' }
    $setup = Get-ChildItem $packages -Filter '*Setup.exe'
    if (!$setup -or !(Test-Path "$packages\releases.win.json")) { throw 'Installer or update feed missing' }
    $asset = (Get-Content "$packages\releases.win.json" -Raw | ConvertFrom-Json).Assets | Where-Object Type -eq Full
    if ($asset.Version -ne $version -or $asset.SHA256 -ne (Get-FileHash "$packages\$($asset.FileName)" -Algorithm SHA256).Hash) {
        throw 'Update package version or checksum mismatch'
    }
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    foreach ($archive in Get-ChildItem $packages -File | Where-Object Extension -in '.zip','.nupkg') {
        $zip = [IO.Compression.ZipFile]::OpenRead($archive.FullName)
        try {
            $prefix = if ($archive.Extension -eq '.zip') { 'current/' } else { 'lib/app/' }
            foreach ($item in 'Glance.exe','Glance.dll','coreclr.dll','PresentationFramework.dll','Velopack.dll','sq.version','Fonts/LICENSE.txt','LICENSE') {
                if (!$zip.GetEntry($prefix+$item)) { throw "Missing $item in $archive" }
            }
        } finally { $zip.Dispose() }
    }
    if (!$UnsignedLocal -and (Get-AuthenticodeSignature $setup.FullName).Status -ne 'Valid') { throw 'Installer signature is not valid' }
    Get-ChildItem $packages -File | Get-FileHash -Algorithm SHA256 |
        ForEach-Object { "$($_.Hash)  $(Split-Path $_.Path -Leaf)" } |
        Set-Content "$dir\SHA256SUMS.txt" -Encoding ascii
    Write-Output $dir
} finally { Pop-Location }
