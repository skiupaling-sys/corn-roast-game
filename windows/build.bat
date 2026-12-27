@echo off
rem 烧玉米小游戏 · 电脑版编译脚本（开源版）
rem 依赖：Windows 系统自带 .NET Framework 4.x 的 csc.exe
rem 准备：将站酷小薇字体子集保存为 zcool-game.ttf（见 README.md「字体」）
set "CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
"%CSC%" /nologo /target:winexe /codepage:65001 ^
  /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll ^
  "/resource:zcool-game.ttf,CornFont.ttf" ^
  /out:烧玉米小游戏.exe Game.cs
echo BUILD_OK
