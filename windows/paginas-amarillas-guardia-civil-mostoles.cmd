@echo off
rem Lanzador Windows para 📒 Páginas Amarillas de la Guardia Civil de Móstoles (delega en el .ps1 de esta carpeta)
setlocal
powershell -ExecutionPolicy Bypass -File "%~dp0paginas-amarillas-guardia-civil-mostoles.ps1" %*
exit /b %ERRORLEVEL%
