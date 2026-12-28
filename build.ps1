param([string]$Mode='app')
$ErrorActionPreference='Stop'
Set-Location -LiteralPath $PSScriptRoot
$framework=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$csc=Join-Path $framework 'csc.exe'
$refs=@('/nologo','/codepage:65001','/optimize+','/platform:anycpu',"/lib:$framework\WPF",'/r:WindowsBase.dll','/r:PresentationCore.dll','/r:PresentationFramework.dll','/r:System.Xaml.dll','/r:System.dll','/r:System.Core.dll','/r:System.Xml.dll','/r:System.Drawing.dll','/r:System.Windows.Forms.dll','/res:moods.png,moods.png','/res:steps.png,steps.png','/res:extras.png,extras.png','/res:hajimi.jpg,hajimi.jpg','/res:catnap.png,catnap.png','/res:claude.jpg,claude.jpg','/res:book.jpg,book.jpg','/res:cup.jpg,cup.jpg','/res:claudenap.png,claudenap.png')
if($Mode -eq 'test'){& $csc @refs '/out:sample.exe' Motion.cs Rig.cs ClaudeAssets.cs ClaudeFace.cs ClaudeGait.cs ClaudePuppet.cs ClaudeProps.cs Petrify.cs CatAssets.cs CatFace.cs CatGait.cs CatPuppet.cs CatProps.cs Puppet.cs RiceBowl.cs Face.cs Gait.cs Repose.cs Stage.cs State.cs Sample.cs }
elseif($Mode -eq 'preview'){& $csc @refs '/out:preview.exe' Motion.cs Rig.cs ClaudeAssets.cs ClaudeFace.cs ClaudeGait.cs ClaudePuppet.cs ClaudeProps.cs Petrify.cs CatAssets.cs CatFace.cs CatGait.cs CatPuppet.cs CatProps.cs Puppet.cs RiceBowl.cs Face.cs Gait.cs Repose.cs Stage.cs State.cs Capture.cs Preview.cs }
elseif($Mode -eq 'app'){& $csc @refs '/target:winexe' '/win32icon:blue.ico' '/win32manifest:blue.manifest' '/out:大肥鱼桌宠.exe' Motion.cs Rig.cs ClaudeAssets.cs ClaudeFace.cs ClaudeGait.cs ClaudePuppet.cs ClaudeProps.cs Petrify.cs CatAssets.cs CatFace.cs CatGait.cs CatPuppet.cs CatProps.cs Puppet.cs RiceBowl.cs Face.cs Gait.cs Repose.cs Stage.cs State.cs Idle.cs App.cs Menu.cs }
elseif($Mode -eq 'check'){& $csc @refs '/target:exe' '/win32icon:blue.ico' '/win32manifest:blue.manifest' '/out:check.exe' Motion.cs Rig.cs ClaudeAssets.cs ClaudeFace.cs ClaudeGait.cs ClaudePuppet.cs ClaudeProps.cs Petrify.cs CatAssets.cs CatFace.cs CatGait.cs CatPuppet.cs CatProps.cs Puppet.cs RiceBowl.cs Face.cs Gait.cs Repose.cs Stage.cs State.cs '/define:TEST' Idle.cs App.cs Menu.cs Check.cs StandbyTests.cs }
else {throw "Unknown build type $Mode"}
if($LASTEXITCODE -ne 0){throw "Compilation failed"}
