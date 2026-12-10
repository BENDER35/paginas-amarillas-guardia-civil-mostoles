@echo off
REM Ejecuta el buscador en Windows. Sin argumentos: modo interactivo.
REM Ejemplos:  ejecutar-windows.bat --buscar becquer
REM            ejecutar-windows.bat --listar --tipo persona
setlocal
cd /d "%~dp0"
if not exist publish\BuscadorGuardiaCivilMostoles.exe (
  call compilar-windows.bat
)
publish\BuscadorGuardiaCivilMostoles.exe --datos "%~dp0..\datos\contactos.csv" %*
endlocal
