@echo off
cd /d "%~dp0"
if not exist outputs mkdir outputs
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /out:outputs\YouTubeTool.exe Studio.cs
