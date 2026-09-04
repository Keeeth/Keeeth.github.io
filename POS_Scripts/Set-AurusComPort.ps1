# 1. Clear out the target COM port if it's being hogged by a generic USB Serial device
$TargetPort = "COM5"
$AurusDeviceName = "*Lane3600*"

Write-Host "Searching for the Ingenico PIN Pad..." -ForegroundColor Cyan

# 2. Find the Ingenico Device
$IngenicoDevice = Get-CimInstance -ClassName Win32_PnPSignedDriver | Where-Object { $_.DeviceName -like $AurusDeviceName }

if ($IngenicoDevice) {
    Write-Host "Found PIN Pad on current port. Reassigning to $TargetPort..." -ForegroundColor Yellow
    
    # 3. Locate the device registry key path
    $RegistryPath = "HKLM:\SYSTEM\CurrentControlSet\Enum\$($IngenicoDevice.DeviceID)\Device Parameters"
    
    if (Test-Path $RegistryPath) {
        # Set the new port assignment in the device parameters
        Set-ItemProperty -Path $RegistryPath -Name "PortName" -Value $TargetPort
        
        # 4. Update the Friendly Name so Device Manager displays it correctly
        $PnpDevice = Get-CimInstance -ClassName Win32_PnPEntity | Where-Object { $_.DeviceID -eq $IngenicoDevice.DeviceID }
        if ($PnpDevice) {
            # Update the registry friendly name string
            $MainPath = "HKLM:\SYSTEM\CurrentControlSet\Enum\$($IngenicoDevice.DeviceID)"
            Set-ItemProperty -Path $MainPath -Name "FriendlyName" -Value "Ingenico Lane3600 ($TargetPort)"
            
            Write-Host "Successfully reassigned Ingenico to $TargetPort!" -ForegroundColor Green
            
            # 5. Kick the Hardware Stack and Restart the Service Safely Inside the Block
            Write-Host "Restarting the hardware device interface..." -ForegroundColor Yellow
            pnputil /restart-device "$($IngenicoDevice.DeviceID)"
            
            Write-Host "Restarting Aurus Core Service (AESDKOW)..." -ForegroundColor Yellow
            Restart-Service -Name "AESDKOW" -Force
            
            Write-Host "System re-aligned successfully!" -ForegroundColor Green
        }
    } else {
        Write-Warning "Could not access device registry parameters."
    }
} else {
    Write-Error "Ingenico Lane3600 device not detected in system drivers. Is it plugged in?"
}
