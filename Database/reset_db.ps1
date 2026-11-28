<#
.SYNOPSIS
    Khoi tao lai toan bo CSDL QuanLyKyTucXa (Clean-Room): Schema 3NF 14 bang + Seed Data >= 120 ban ghi.
.EXAMPLE
    .\Database\reset_db.ps1
    .\Database\reset_db.ps1 -ServerInstance "localhost\SQLEXPRESS"
#>
param(
    [string]$ServerInstance = "localhost\SQLEXPRESS"
)

$ErrorActionPreference = "Stop"

# 1. Tim sqlcmd (ho tro ca PATH va ODBC 18 mac dinh tren Windows)
$sqlcmd = (Get-Command sqlcmd -ErrorAction SilentlyContinue).Source
if (-not $sqlcmd) {
    $sqlcmd = Get-ChildItem "C:\Program Files\Microsoft SQL Server" -Recurse -Filter sqlcmd.exe -ErrorAction SilentlyContinue |
        Sort-Object FullName -Descending |
        Select-Object -First 1 -ExpandProperty FullName
}

if (-not $sqlcmd) {
    Write-Error "Khong tim thay sqlcmd.exe. Vui long cai dat SQL Server Command Line Utilities hoac SQL Server Express."
    exit 1
}

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$schemaFile = Join-Path $scriptDir "01_schema_3nf.sql"
$seedFile   = Join-Path $scriptDir "02_seed_data_120plus.sql"

if (-not (Test-Path $schemaFile) -or -not (Test-Path $seedFile)) {
    Write-Error "Thieu file 01_schema_3nf.sql hoac 02_seed_data_120plus.sql trong thu muc Database/."
    exit 1
}

Write-Host "=== [1/3] Dang tao lai Schema 3NF tren $ServerInstance ===" -ForegroundColor Cyan
& $sqlcmd -S $ServerInstance -E -C -b -f 65001 -i $schemaFile
if ($LASTEXITCODE -ne 0) {
    Write-Error "Loi khi chay 01_schema_3nf.sql (ExitCode=$LASTEXITCODE)."
    exit $LASTEXITCODE
}

Write-Host "=== [2/3] Dang nap Seed Data (>= 120 ban ghi) ===" -ForegroundColor Cyan
& $sqlcmd -S $ServerInstance -E -C -b -f 65001 -i $seedFile
if ($LASTEXITCODE -ne 0) {
    Write-Error "Loi khi chay 02_seed_data_120plus.sql (ExitCode=$LASTEXITCODE)."
    exit $LASTEXITCODE
}

Write-Host "=== [3/3] Kiem chung so ban ghi tren 14 bang ===" -ForegroundColor Green
$verifyQuery = @"
SELECT
    t.name AS TableName,
    SUM(p.rows) AS RowCounts
FROM sys.tables t
INNER JOIN sys.partitions p ON t.object_id = p.object_id
WHERE p.index_id IN (0, 1)
GROUP BY t.name
ORDER BY t.name;

SELECT SUM(p.rows) AS TotalRecords
FROM sys.tables t
INNER JOIN sys.partitions p ON t.object_id = p.object_id
WHERE p.index_id IN (0, 1);
"@

& $sqlcmd -S $ServerInstance -E -C -d "QuanLyKyTucXa" -Q $verifyQuery
if ($LASTEXITCODE -ne 0) {
    Write-Error "Loi khi kiem chung so luong ban ghi."
    exit $LASTEXITCODE
}

Write-Host "=== CLEAN-ROOM RESET THANH CONG! ===" -ForegroundColor Green
