# Script to push code to GitHub
# Run this script in PowerShell to upload your project

Write-Host "--- Khoi tao Git ---" -ForegroundColor Cyan
git init
git config user.email "trinh@example.com"
git config user.name "Trinh"

Write-Host "--- Them remote origin ---" -ForegroundColor Cyan
# Xoa remote cu neu co de tranh loi
git remote remove origin 2>$null
git remote add origin https://github.com/nguyenthimytrinh1808-creator/BCKL.git

Write-Host "--- Them file va Commit ---" -ForegroundColor Cyan
git add .
git commit -m "Initial commit from script"

Write-Host "--- Dat ten nhanh la main ---" -ForegroundColor Cyan
git branch -M main

Write-Host "--- Day code len GitHub ---" -ForegroundColor Cyan
git push -u origin main --force

Write-Host "`nHoan thanh! Kiem tra GitHub cua ban tai: https://github.com/nguyenthimytrinh1808-creator/BCKL" -ForegroundColor Green
Pause
