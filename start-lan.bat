@echo off
chcp 65001 >nul
cd /d "%~dp0"

echo ============================================
echo   Family Station - 发布启动（局域网 + 公网 IPv6）
echo ============================================
echo.

rem 前端有改动时需要重新构建（构建产物在 Frontend\dist，由后端直接托管）
if not exist "Frontend\dist\index.html" (
    echo 未找到前端构建产物，正在构建前端...
    cd Frontend
    call npm install
    call npm run build
    cd ..
)

for /f "tokens=2 delims=:" %%a in ('ipconfig ^| findstr /C:"IPv4"') do (
    set IP=%%a
    goto :found
)
:found
set IP=%IP: =%

echo.
echo  本机访问:     http://localhost:5000
echo  局域网访问:   http://%IP%:5000
echo  公网 IPv6 访问: http://[你的公网IPv6地址]:5000
echo    （公网 IPv6 地址在 ipconfig 中以 2 或 3 开头；
echo      需要路由器 IPv6 设为原生模式并在路由器防火墙放行 TCP 5000）
echo.
echo  若其他设备无法访问，请以管理员身份运行：
echo  netsh advfirewall firewall add rule name="FamilyStation 5000" dir=in action=allow protocol=TCP localport=5000
echo.
echo 按 Ctrl+C 停止服务
echo ============================================

dotnet run --project Backend\FamilyStation.Api --configuration Release --urls "http://[::]:5000"
pause
