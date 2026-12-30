# DualShock 4 protocol

What OpenDS4 reads from the controller and sends to it, and where each fact comes from. Offsets start at 0 and count the report ID.

## Sources

| Name here | Source |
| --- | --- |
| Linux | [`hid-playstation.c`](https://github.com/torvalds/linux/blob/af4f4bb043402c3a61c59ab062f86443f0fd352e/drivers/hid/hid-playstation.c), the Linux driver, with the copyright of Sony Interactive Entertainment |
| SDL | [`SDL_hidapi_ps4.c`](https://github.com/libsdl-org/SDL/blob/1b87ef22fade63105605a0bf785a1a76305fb826/src/joystick/hidapi/SDL_hidapi_ps4.c), the PS4 driver of a common game library |
| DS4Windows | [`DS4Device.cs`](https://github.com/hbashton/DS4Windows/blob/35863275d84856f10a6b9a7fb8e400891724f264/DS4Windows/DS4Library/DS4Device.cs) |
| Measured | Tested for OpenDS4 with one controller: first version (CUH-ZCT1, product ID `05C4`), on Windows 11 |

The links point to fixed versions, so the line numbers stay right.

## Input: buttons and battery

Code: [`ControllerInput.cs`](../src/OpenDS4.Core/Controllers/ControllerInput.cs)

| | USB | Bluetooth |
| --- | --- | --- |
| Report ID | `0x01` | `0x11` |
| Start of the state | 1 | 3 |

Inside the state, both connections use the same layout ([Linux, lines 469 to 505](https://github.com/torvalds/linux/blob/af4f4bb043402c3a61c59ab062f86443f0fd352e/drivers/hid/hid-playstation.c#L469-L505)):

| Offset in the state | Content |
| --- | --- |
| 0 and 1 | Left stick, X and Y |
| 4 | Low 4 bits: D-pad, clockwise from up, 8 when released. Bit 5: Cross. Bit 6: Circle |
| 6 | Bit 0: PS button |
| 29 | Battery: low 4 bits are the level, bit 4 is the cable |

The button bits are in [Linux, lines 98 to 111](https://github.com/torvalds/linux/blob/af4f4bb043402c3a61c59ab062f86443f0fd352e/drivers/hid/hid-playstation.c#L98-L111).

Before its first command, a controller on Bluetooth sends a short report `0x01` with no battery level ([Linux, lines 337 and 338](https://github.com/torvalds/linux/blob/af4f4bb043402c3a61c59ab062f86443f0fd352e/drivers/hid/hid-playstation.c#L337-L338)). OpenDS4 ignores it, and sends the light first, which starts the full report.

## Battery level

Code: [`BatteryStatus.cs`](../src/OpenDS4.Core/Controllers/BatteryStatus.cs)

| Cable | Level | Shown as | Source |
| --- | --- | --- | --- |
| Yes | 0 to 9 | The middle of a 10% band: 5%, 15%, up to 95% | [Linux, lines 2566 to 2607](https://github.com/torvalds/linux/blob/af4f4bb043402c3a61c59ab062f86443f0fd352e/drivers/hid/hid-playstation.c#L2566-L2607) |
| Yes | 10 | 100%, still charging | Linux, same lines |
| Yes | 11 | 100%, full | Linux, same lines |
| Yes | 12 to 15 | Charging error | Linux, same lines |
| No | 0 to 9 | Level divided by 9, from 5% to 100% | Measured |

Without the cable, the sources disagree: Linux counts up to level 10 and DS4Windows up to 8 ([line 212](https://github.com/hbashton/DS4Windows/blob/35863275d84856f10a6b9a7fb8e400891724f264/DS4Windows/DS4Library/DS4Device.cs#L212)). The tested controller reported 11 on the cable after its orange charging light went off, and 9 less than two minutes later without the cable, so OpenDS4 uses 9. A higher level would also show 100%, and a controller that stops at 8 would show 88% when it is full. The same controller also reported 9 on the cable and 7 without it, so the percentage can change when the cable is plugged in.

## Output: the light

Code: [`LightReport.cs`](../src/OpenDS4.Core/Controllers/LightReport.cs) and [`BluetoothChecksum.cs`](../src/OpenDS4.Core/Controllers/BluetoothChecksum.cs)

| | USB | Bluetooth |
| --- | --- | --- |
| Report ID | `0x05` | `0x11` |
| Length | 32 | 78 |
| Byte 1 | Start of the content | `0xC4`: HID data (`0x80`), checksum (`0x40`) and the report interval in milliseconds (`0x04`) |
| Start of the content | 1 | 3 |
| Last 4 bytes | Empty | CRC32 of the byte `0xA2` and the 74 bytes before the checksum, lowest byte first |

The content is the same on both ([Linux, lines 508 to 539](https://github.com/torvalds/linux/blob/af4f4bb043402c3a61c59ab062f86443f0fd352e/drivers/hid/hid-playstation.c#L508-L539)):

| Offset in the content | Content |
| --- | --- |
| 0 | What to change: `0x01` motors, `0x02` color, `0x04` blink. OpenDS4 sends `0x06`, so the motors stay as they are |
| 5, 6 and 7 | Red, green and blue |
| 8 and 9 | Time on and time off of the blink, in steps of 10 ms. Zero in both means no blink |

- **Checksum:** [Linux, lines 2383 to 2400](https://github.com/torvalds/linux/blob/af4f4bb043402c3a61c59ab062f86443f0fd352e/drivers/hid/hid-playstation.c#L2383-L2400), and [SDL, line 1018](https://github.com/libsdl-org/SDL/blob/1b87ef22fade63105605a0bf785a1a76305fb826/src/joystick/hidapi/SDL_hidapi_ps4.c#L1018).
- **Report interval:** every command sets it. 4 ms is the same as on USB ([Linux, lines 375 to 385](https://github.com/torvalds/linux/blob/af4f4bb043402c3a61c59ab062f86443f0fd352e/drivers/hid/hid-playstation.c#L375-L385)).
- **Two ways to send:** the app sends each report with `HidD_SetOutputReport` and with a normal write. Only the combination was confirmed to light the controller (measured).
- **White:** with the three colors at the same level, the light looks salmon. The owner of the tested controller chose `#9BFFFF` by eye, so OpenDS4 lowers red in the white part of a color (measured). Another controller may need another value.

## Bluetooth address

Code: [`PairingReport.cs`](../src/OpenDS4.Core/Controllers/PairingReport.cs) and [`HidController.cs`](../src/OpenDS4/Devices/HidController.cs)

- **USB:** feature report `0x12`, bytes 1 to 6, lowest byte first ([SDL, lines 269 to 281](https://github.com/libsdl-org/SDL/blob/1b87ef22fade63105605a0bf785a1a76305fb826/src/joystick/hidapi/SDL_hidapi_ps4.c#L269-L281)).
- **Bluetooth:** the HID serial number is the address.

A controller that gets a cable stays connected over Bluetooth, so Windows shows it twice. The address tells that both are the same controller. OpenDS4 prefers the cable, as SDL does ([line 462](https://github.com/libsdl-org/SDL/blob/1b87ef22fade63105605a0bf785a1a76305fb826/src/joystick/hidapi/SDL_hidapi_ps4.c#L462)).

## Turn off

Code: [`BluetoothRadio.cs`](../src/OpenDS4/Devices/BluetoothRadio.cs)

OpenDS4 sends no command to the controller for this. Windows ends the Bluetooth connection with the request `0x41000C` (`IOCTL_BTH_DISCONNECT_DEVICE`) to the adapter, and the controller turns itself off, as in [DS4Windows, line 2882](https://github.com/hbashton/DS4Windows/blob/35863275d84856f10a6b9a7fb8e400891724f264/DS4Windows/DS4Library/DS4Device.cs#L2882).
