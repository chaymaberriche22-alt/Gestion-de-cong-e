@echo off
echo Installation des dependances...
cd /d "%~dp0"
npm install
echo.
echo Demarrage du serveur de developpement...
npm start
