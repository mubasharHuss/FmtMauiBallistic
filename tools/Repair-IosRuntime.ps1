# Close Visual Studio first. Run from the MAUI project directory or pass -ProjectDirectory.
[CmdletBinding(SupportsShouldProcess)]
param([string]$ProjectDirectory = (Get-Location).Path)

$ErrorActionPreference = 'Stop'
$project = Join-Path $ProjectDirectory 'FmtMauiBallistic.csproj'
if (!(Test-Path -LiteralPath $project -PathType Leaf)) {
    throw "Cannot find $project. Specify the MAUI project directory."
}
$file = "$project.user"
if (!(Test-Path -LiteralPath $file)) {
    Write-Output 'No local project user file. No changes made.'
    return
}
$file = (Resolve-Path -LiteralPath $file).ProviderPath
$doc = New-Object System.Xml.XmlDocument
$doc.PreserveWhitespace = $true
$doc.XmlResolver = $null
$doc.Load($file)
$changed = $false
foreach ($group in $doc.SelectNodes("/*[local-name()='Project']/*[local-name()='PropertyGroup']")) {
    $condition = $group.GetAttribute('Condition') -replace '\s', ''
    if ($condition -ne "'`$(TargetPlatformIdentifier)'=='iOS'") { continue }
    $rid = $group.SelectSingleNode("*[local-name()='RuntimeIdentifier' and not(@Condition)]")
    if (!$rid -or $rid.InnerText.Trim() -ne 'ios-arm64') { continue }
    [void]$group.RemoveChild($rid)
    $platform = $group.SelectSingleNode("*[local-name()='PlatformTarget' and not(@Condition)]")
    if ($platform -and $platform.InnerText.Trim() -eq 'arm64') {
        [void]$group.RemoveChild($platform)
    }
    $changed = $true
}
if (!$changed) {
    Write-Output 'No matching iOS runtime override. No changes made.'
    return
}
if ($PSCmdlet.ShouldProcess($file, 'Back up user settings and remove the late iOS device override')) {
    $backup = Join-Path ([System.IO.Path]::GetTempPath()) ("FmtMauiBallistic-" + [guid]::NewGuid() + ".user.bak")
    Copy-Item -LiteralPath $file -Destination $backup
    Write-Output "Backup saved to $backup"
    $doc.Save($file)
    Write-Output 'Removed the iOS device override. Select the intended target in Visual Studio.'
}
