@echo off
REM Cambia 5138 por tu puerto real si es otro
curl -X POST http://localhost:5138/api/comments ^
     -H "Content-Type: application/json" ^
     -d "{\"productId\":1,\"userId\":42,\"commentText\":\"Me encanta este producto\"}"
echo.
pause
