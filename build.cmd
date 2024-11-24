@echo off
cd src
dotnet publish -r win-x64 -c Release --self-contained /p:PublishReadyToRun=true /p:PublishTrimmed=true /p:PublishSingleFile=true /p:DebugType=None /p:DebugSymbols=false
cd bin\Release\net7.0-windows\win-x64\publish
del /f /q audiodg-fl.pdb
pause
exit