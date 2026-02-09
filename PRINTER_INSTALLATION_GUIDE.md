# TVS RP 3230 Thermal Printer - Installation Guide

Complete step-by-step instructions to install the TVS RP 3230 thermal printer on any Windows laptop.

---

## **Table of Contents**
1. [Hardware Connection](#hardware-connection)
2. [Driver Installation](#driver-installation)
3. [Windows Printer Setup](#windows-printer-setup)
4. [Port Configuration](#port-configuration)
5. [Testing the Printer](#testing-the-printer)
6. [Troubleshooting](#troubleshooting)

---

## **Hardware Connection**

### **Requirements**
- TVS RP 3230 thermal printer
- USB cable (Type A to Type B or appropriate connector)
- Windows 7 / 8 / 10 / 11 laptop
- Administrator access
- Internet connection (for driver download)

### **Connection Steps**

1. **Power Off Everything**
   - Turn off the laptop
   - Turn off the thermal printer
   - Wait 10 seconds

2. **Connect USB Cable**
   - Connect the USB cable to the printer's USB port (back of device)
   - Connect the other end to the laptop's USB port
   - Use a USB 2.0 port if available (front or back)

3. **Power On**
   - Power on the printer first
   - Wait for the printer to initialize (LED should stop blinking)
   - Power on the laptop

4. **Verify USB Connection**
   - Open Device Manager (Press `Win + X`, select Device Manager)
   - Look for "TVS" or "Thermal Printer" in the device list
   - Check if there are any yellow warning icons (❌ missing drivers)

---

## **Driver Installation**

### **Method 1: Automatic Windows Detection (Recommended)**

1. **Wait for Auto-Install**
   - Windows may automatically detect and install drivers
   - Check Device Manager for the printer
   - Wait 2-3 minutes for automatic installation

2. **If Auto-Install Fails, Download Drivers**
   - Log in to TVS support website: https://www.tvsrp.com/support/
   - Search for "RP 3230" or "RP 3200 Series"
   - Download the latest Windows driver (look for `.exe` file)
   - Note common driver names:
     - `TVS-E_POS_Printer_Windows_Driver_v2.7.2.0.exe`
     - `TVS-E_Printer_Driver_Setup.exe`

### **Method 2: Manual Driver Installation**

1. **Locate the Driver File**
   - Check if you have a driver CD with the printer
   - Or download from TVS website

2. **Run the Driver Installer**
   - Double-click the driver `.exe` file
   - Click "Next" through the installation wizard
   - Accept the license agreement
   - Choose installation path (default is fine)
   - Click "Install"
   - Wait for completion (2-5 minutes)
   - Restart the laptop when prompted

3. **Verify Installation**
   - Restart the laptop
   - Open Device Manager (`Win + X` → Device Manager)
   - Expand "Printers" section
   - You should see "TVS-E RP 3230" or similar

---

## **Windows Printer Setup**

### **Add Printer to Windows**

1. **Open Devices and Printers**
   - Press `Win + I` (Settings)
   - Go to "Devices" → "Printers & scanners"
   - OR: Right-click Start → "Devices and Printers"

2. **Add Printer**
   - Click "Add a printer or scanner"
   - Wait 30 seconds for Windows to detect the printer
   - Select "TVS-E RP 3230" or "TVS RP 3230 ABW"
   - Click "Add device"

3. **Wait for Installation**
   - Windows will install printer software
   - This may take 2-3 minutes
   - Do NOT disconnect the printer

4. **Verify Installation**
   - The printer should appear in the "Printers & scanners" list
   - Status should show "Ready" (not "Offline")

### **If Printer Not Detected**

1. Open Device Manager again
2. Right-click on the printer name
3. Select "Update driver"
4. Choose "Search automatically for updated driver software"
5. Wait for update to complete

---

## **Port Configuration**

### **Critical Step: Set Correct Port**

The printer MUST be set to use the **USB001 port** instead of "Cloud TCP/IP" (which won't work for local printing).

### **Configure Port in Windows**

1. **Open Devices and Printers**
   - Press `Win + I` (Settings)
   - Go to "Devices" → "Printers & scanners"

2. **Access Printer Properties**
   - Right-click on "TVS-E RP 3230"
   - Select "Printer properties" (at bottom)
   - Click "Ports" tab

3. **Change Port to USB001**
   - Look for "Cloud TCP/IP Port" (❌ WRONG - will not print locally)
   - Select "USB001" instead
   - Click "Apply"
   - Click "OK"

4. **Verify Port Setting**
   - Right-click printer again → Properties
   - Verify "PortName" shows "USB001" (not Cloud)

### **PowerShell Method (Advanced Users)**

Open PowerShell as Administrator and run:
```powershell
Get-Printer -Name "TVS-E RP 3230" | Set-Printer -PortName "USB001"
```

---

## **Testing the Printer**

### **Test 1: Windows Test Page**

1. **Print Test Page**
   - Open "Devices and Printers"
   - Right-click on "TVS-E RP 3230"
   - Select "Printer properties"
   - Click "Print Test Page"

2. **Check Output**
   - The printer should print a test page
   - Paper should feed automatically
   - Text should be clear and readable

### **Test 2: Notepad Print**

1. **Create Test Document**
   - Open Notepad
   - Type: "PRINTER TEST - TVS RP 3230"
   - Press `Ctrl + P` (Print)

2. **Print Settings**
   - Printer: "TVS-E RP 3230"
   - Pages: All
   - Click "Print"

3. **Verify Output**
   - Check if receipt prints
   - Should feed automatically
   - Should cut properly

### **Test 3: C# Application Test**

Using your TvsRp3230PrinterTest application:

```bash
# Run the POS application
cd c:\TVSRp32330TestProject
dotnet run -- 3
```

Expected output:
```
✅ Opened printer: TVS-E RP 3230
✅ Started print job
✅ Wrote 1073 bytes to printer
✅ Completed print job
```

---

## **Troubleshooting**

### **Problem 1: Printer Not Detected**

**Symptoms:** Printer doesn't appear in "Devices and Printers"

**Solutions:**
1. Check USB cable connection (try different USB port)
2. Disconnect and reconnect after 10 seconds
3. Restart the laptop
4. Visit Device Manager - look for USB device with warning icon
5. Right-click unknown device → "Update driver"
6. Reinstall/update driver from TVS website

### **Problem 2: Printer Shows as "Offline"**

**Symptoms:** Printer appears in list but status is "Offline"

**Solutions:**
1. Power cycle printer (turn off → wait 5 sec → turn on)
2. Power cycle laptop
3. Check if port is set to USB001 (not Cloud TCP/IP)
4. Open PowerShell (Admin) and run:
   ```powershell
   Get-PrinterPort -Name "USB001" | Format-List
   ```
5. Verify USB connection with Device Manager

### **Problem 3: Driver Installation Fails**

**Symptoms:** Driver `.exe` won't install or gives error

**Solutions:**
1. Run installer as Administrator
   - Right-click `.exe` → "Run as administrator"
2. Disable antivirus temporarily during installation
3. Restart laptop before/after installation
4. Download latest driver from TVS website
5. Uninstall old driver first (Control Panel → Programs)
6. Clean USB ports (gently blow out dust)

### **Problem 4: Print Jobs Queue But Don't Print**

**Symptoms:** Document appears in queue but nothing prints

**Solutions:**
1. **Check Port Configuration** (CRITICAL)
   ```powershell
   Get-Printer -Name "TVS-E RP 3230" | Format-List PortName
   ```
   - Should output: `PortName : USB001`
   - If shows "Cloud TCP/IP Port", change it:
   ```powershell
   Get-Printer -Name "TVS-E RP 3230" | Set-Printer -PortName "USB001"
   ```

2. **Clear Print Queue**
   ```powershell
   Get-PrintJob -PrinterName "TVS-E RP 3230" | Remove-PrintJob -ErrorAction SilentlyContinue
   Restart-Service -Name spooler -Force
   ```

3. **Restart Print Spooler Service**
   ```powershell
   Restart-Service -Name spooler -Force
   ```

4. **Check USB Connection**
   - Disconnect USB cable for 10 seconds
   - Reconnect firmly
   - Verify in Device Manager

### **Problem 5: Printer Not Cutting Paper**

**Symptoms:** Paper prints but doesn't cut

**Solutions:**
1. Check if cutter blade is installed (open access panel)
2. Clean cutter mechanism (gently tap to remove debris)
3. Ensure paper is loaded correctly
4. Check if cutter motor is working (listen for clicking sound)
5. Try manual cut command:
   ```csharp
   WindowsPrintAPI.CutPaper("TVS-E RP 3230", true);  // Full cut
   ```

### **Problem 6: Garbled or Partial Output**

**Symptoms:** Receipt prints but text is corrupted/incomplete

**Solutions:**
1. Check USB cable quality
2. Restart computer (clears driver state)
3. Reinstall printer driver
4. Use shorter USB cable (less than 5 meters)
5. Avoid USB hubs - connect directly to laptop
6. Update printer firmware (check TVS website)

### **Problem 7: Print Speed Issues**

**Symptoms:** Printer very slow or hangs

**Solutions:**
1. Clean thermal head (use official cleaning card)
2. Check paper quality (use approved thermal paper)
3. Reduce print density (in driver settings)
4. Restart printer
5. Update driver to latest version

---

## **Device Manager Quick Reference**

### **Windows 10/11 - Open Device Manager**

**Method 1:**
- Press `Win + X` → Select "Device Manager"

**Method 2:**
- Right-click "This PC" or "My Computer" → Manage → Device Manager

**Method 3:**
- Press `Win + R` → Type `devmgmt.msc` → Press Enter

### **Check USB Connection in Device Manager**

1. Expand "Ports (COM & LPT)"
2. Look for "USB Serial Port" (printer)
3. Expand "Universal Serial Bus controllers"
4. Should show USB device connected

---

## **Printer Specifications Reference**

| Specification | Value |
|---|---|
| **Model** | TVS RP 3230 |
| **Connection** | USB |
| **Paper Width** | 80mm thermal roll |
| **Print Width** | 72mm |
| **Resolution** | 203 DPI |
| **Speed** | 150mm/s |
| **Cutter** | Automatic partial/full cut |

---

## **Support Resources**

### **TVS Support**
- Website: https://www.tvsrp.com
- Email: support@tvsrp.com
- Phone: Check official website for regional support

### **Driver Download**
- Direct: https://www.tvsrp.com/support/downloads/
- Search: "RP 3230 Windows Driver"

### **Common Driver Files**
- `TVS-E_POS_Printer_Windows_Driver_v2.7.2.0.exe`
- `TVS-E OPOS Setup v1.2.3.0.exe`
- `TVS-EUtilitySetup V1.0.0.0.exe`

---

## **Quick Checklist**

Use this checklist to verify proper installation:

- [ ] USB cable connected (printer powered on)
- [ ] Driver installed (Device Manager shows printer)
- [ ] Printer added to Windows (Devices & Printers)
- [ ] Port set to USB001 (not Cloud TCP/IP)
- [ ] Test page prints successfully
- [ ] Paper cuts correctly
- [ ] Application prints receipts properly
- [ ] Print queue clears automatically

---

## **Final Verification Command**

Run this PowerShell command to verify proper setup:

```powershell
$printer = Get-Printer -Name "TVS-E RP 3230"
Write-Host "Printer Name: $($printer.Name)"
Write-Host "Port Name: $($printer.PortName)"
Write-Host "Status: $($printer.PrinterStatus)"
Write-Host "Driver: $($printer.DriverName)"
```

**Expected Output:**
```
Printer Name: TVS-E RP 3230
Port Name: USB001
Status: Normal
Driver: TVS-E RP 3230 ABW
```

---

**Installation Complete!** Your TVS RP 3230 printer is ready to use with the POS application.

For issues or questions, refer to the **Troubleshooting** section or contact TVS support.
