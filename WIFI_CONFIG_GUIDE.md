# TVS RP 3230 WiFi Configuration Guide

This guide explains how to connect the TVS RP 3230 thermal printer to a WiFi network (like a mobile hotspot) and print wirelessly from any laptop or desktop.

---

## **Part 1: Initial Setup (Requires USB Cable)**

To configure the WiFi settings inside the printer, you must connect it to a computer via USB first.

### **1. Install the Utility Tool**
*   Ensure the **TVS-E Utility** is installed.
*   **Default Path:** `C:\Program Files (x86)\TVS-E UtilitySetup\TVS-E.Utility.exe`
*   **Action:** Right-click the `.exe` and select **Run as Administrator**.

### **2. Connect to Printer**
*   Connect the USB cable from the printer to your laptop.
*   Power **ON** the printer.
*   In the Utility Tool, select **USB interface** and click **Connect/Open Port**. You should see a "Success" message.

---

## **Part 2: Configuring WiFi Settings**

### **1. Set WiFi Mode**
*   In the Utility Tool, go to the **Network Config** or **WLAN** tab.
*   Set **Work Mode** to **Station** (This allows the printer to connect to your WiFi/Hotspot).

### **2. Enter Network Details**
*   **SSID (Network Name):** Enter your WiFi name (e.g., `TC`).
*   **Password:** Enter your WiFi password (e.g., `12345678`).
*   **Encryption (Auth Mode):** Set to **WPA2** or **WPA2-PSK**. 
    *   *Note: Do not use WEP as most modern devices do not support it.*
*   **DHCP:** Set to **Enable** (Recommended for auto-assignment of IP).

### **3. Apply Settings**
*   Click **Set** or **Apply Configuration**.
*   The printer will beep or print a confirmation slip.
*   **Restart the Printer:** Turn it OFF and ON again.

---

## **Part 3: Finding the Assigned IP Address**

Once the printer restarts, it will try to connect to your WiFi.

1.  Turn **OFF** the printer.
2.  Hold the **FEED** button.
3.  Turn **ON** the printer while still holding **FEED**.
4.  Release **FEED** after 2 seconds.
5.  Check the printed slip for:
    *   `wifi status: Connect` (This means it is successfully on your WiFi).
    *   `IP Address: 10.58.x.x` (or similar). **Write this down.**

---

## **Part 4: Connecting the Laptop/Desktop**

To print from any computer, it **must** be on the same network as the printer.

1.  **WiFi Connection:** Connect your Laptop/Desktop WiFi to the same network (e.g., `TC`).
2.  **Ping Test:** Verify the connection by opening PowerShell and typing:
    ```powershell
    ping [PRINTER_IP_HERE]
    # Example: ping 10.58.9.138
    ```
3.  If you get a reply, the laptop can now communicate with the printer wirelessly.

---

## **Part 5: Printing via your POS Application**

Your application is configured with a shortcut to print Tamil bills wirelessly.

### **Option A: Guided Print**
1.  Run `dotnet run`.
2.  Select **Option 9** (Tamil Receipt).
3.  Select **Option 1** (Print Directly).
4.  Select **Option 2** (WiFi).
5.  Enter the **IP Address** from the Self-Test slip.

### **Option B: Quick Shortcut (Uses Registered IP)**
1.  Run the command directly:
    ```powershell
    dotnet run -- 10
    ```
    *(Note: If the IP changes, update the IP address on line 863 of `Program.cs`)*

---

## **Troubleshooting**

| Issue | Solution |
| :--- | :--- |
| **Status: Disconnect** | Check SSID/Password/Auth Mode in Utility Tool. Ensure Hotspot is ON. |
| **IP: Disabled** | Enable DHCP in the Utility Tool. |
| **Can't Ping Printer** | Ensure Laptop and Printer are on the SAME WiFi network. Check subnet (first 3 numbers of IP must match). |
| **Printer Busy/File Locked**| Run `taskkill /F /IM TvsRp3230PrinterTest.exe` to clear stuck processes. |

---
**Configuration Complete!** You can now move the printer anywhere within your WiFi range and print from any connected laptop.
