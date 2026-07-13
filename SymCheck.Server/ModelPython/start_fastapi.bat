@echo off
call C:\ProgramData\Anaconda3\Scripts\activate.bat base
cd /d D:\STUDII\DISERTATIE\SymCheck\SymCheck.Server\ModelPython
python -m uvicorn ml_final:app --host 127.0.0.1 --port 8001 --reload
pause
