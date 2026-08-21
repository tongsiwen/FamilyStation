@echo off
echo ========================================
echo  Family Station 家庭智慧餐厅系统
echo  启动脚本
echo ========================================
echo.

cd /d "%~dp0"

echo [1/3] 启动后端服务...
start cmd /k "cd Backend && dotnet run"

timeout /t 5 /nobreak > nul

echo [2/3] 启动前端服务...
start cmd /k "cd Frontend && npm run dev"

echo.
echo ========================================
echo  服务启动完成！
echo ========================================
echo.
echo 后端地址: http://localhost:5000
echo Swagger:  http://localhost:5000/swagger
echo.
echo 前端地址: http://localhost:3000
echo.
echo 测试账号:
echo   管理员: admin / admin123
echo   用户:   user1 / user123
echo.
echo 按任意键关闭此窗口...
pause > nul
