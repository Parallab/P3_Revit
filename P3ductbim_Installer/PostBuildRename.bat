@echo on
echo PostBuildRename
rem mappo a 1 2 3 per non dover scriver ein giro 1 2 3 e non capirci niente
rem sono gli argomenti che chiamo poi in p3ductbim_installer (progetto)
rem %~1 → removes any surrounding quotes automatically.
set "TargetDir=%~1"
set "TargetName=%~2"
set "Config=%~3"


echo TargetDir=%TargetDir%
echo TargetName=%TargetName%
echo Configuration=%Config%
echo file da rinominare = %TargetDir%%TargetName%.msi
echo Configuration=%Config%

if "%Config%"=="Rel_19_20" (
	if exist "%TargetDir%%TargetName%_2019-20.msi" del "%TargetDir%%TargetName%_2019-20.msi"
	ren "%TargetDir%%TargetName%.msi" "%TargetName%_2019-20.msi"
) else if "%Config%"=="Rel_21_24" (
	if exist "%TargetDir%%TargetName%_2021-24.msi" del "%TargetDir%%TargetName%_2021-24.msi"
	ren "%TargetDir%%TargetName%.msi" "%TargetName%_2021-24.msi"
) else if "%Config%"=="Rel_25_26" (
	if exist "%TargetDir%%TargetName%_2025-26.msi" del "%TargetDir%%TargetName%_2025-26.msi"
	ren "%TargetDir%%TargetName%.msi" "%TargetName%_2025-26.msi"
)
