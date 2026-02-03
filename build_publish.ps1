# =========================
# build_publish.ps1
# =========================

$projectPath = "D:\API2\Market"
$publishPath = "$projectPath\publish"
$zipPath = "$projectPath\market.zip"

# 1. حذف الملفات القديمة
if (Test-Path $publishPath) {
    Remove-Item -Recurse -Force $publishPath
    Write-Host "🗑 تم حذف مجلد publish القديم"
}

if (Test-Path $zipPath) {
    Remove-Item -Force $zipPath
    Write-Host "🗑 تم حذف ملف zip القديم"
}

# 2. تشغيل أمر النشر
dotnet publish "$projectPath\Market.csproj" -c Release -r win-x86 --self-contained true -o $publishPath

# 3. ضغط الملفات إلى zip
Compress-Archive -Path "$publishPath\*" -DestinationPath $zipPath

Write-Host "✅ تم إنشاء الملف المضغوط بنجاح: $zipPath"