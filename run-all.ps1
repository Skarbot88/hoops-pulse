dotnet build

Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd src/HoopsPulse.GameWatcher; dotnet run --no-build"
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd src/HoopsPulse.MomentDetector; dotnet run --no-build"
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd src/HoopsPulse.NotifierService; dotnet run --no-build"