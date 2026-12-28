<div align="center">

# PartsProof

<!-- how-to video -->
<a href="https://bhittu21.github.io/PartsProof/assets/partsproof-how-to.mp4"><img src="docs/images/video-preview.webp" width="820" alt="Short preview of the how-to video: save your parts list before a repair, then see what changed after it. Click to watch the full video."></a>
<!-- /how-to video -->

### Did your repair shop change your PC parts? Find out.

PartsProof is a free Windows program. It lists the parts inside your computer **before** a repair,<br>checks them again **after**, and tells you what is missing or different.

**✅ Approved and now available on the Microsoft Store**

<a href="https://apps.microsoft.com/detail/9NZTX7W2LJ8V"><img src="https://get.microsoft.com/images/en-us%20dark.svg" width="240" alt="Get PartsProof from the Microsoft Store"></a>

[Setup file](https://github.com/bhittu21/PartsProof/releases/latest/download/PartsProof-Setup.exe) &nbsp;·&nbsp; [USB stick version](https://github.com/bhittu21/PartsProof/releases/latest/download/PartsProof.exe) &nbsp;·&nbsp; [Website](https://bhittu21.github.io/PartsProof/) &nbsp;·&nbsp; [How to use it](#how-to-use-it) &nbsp;·&nbsp; [Questions](#questions-people-ask) &nbsp;·&nbsp; [Get help](#get-help)

[![Available on the Microsoft Store](https://img.shields.io/badge/Microsoft%20Store-available-0067B8)](https://apps.microsoft.com/detail/9NZTX7W2LJ8V)
[![Latest release](https://img.shields.io/github/v/release/bhittu21/PartsProof?label=release&color=3A47E8)](https://github.com/bhittu21/PartsProof/releases/latest)
[![Tested on Windows](https://github.com/bhittu21/PartsProof/actions/workflows/windows.yml/badge.svg?branch=main)](https://github.com/bhittu21/PartsProof/actions/workflows/windows.yml)
[![MIT license](https://img.shields.io/badge/license-MIT-08683F)](LICENSE)

</div>

## Why use it

| | |
| --- | --- |
| **Ready to use** | Get it from the Microsoft Store, or run it straight from a USB stick. No account and no administrator password. |
| **Plain answers** | Each part is marked as the same, changed, missing, or one to check yourself. |
| **Private** | Your lists stay on your computer and your USB stick. PartsProof sends nothing over the internet. |
| **Free and open** | Anyone can use it, read the code and share it. |

![Three steps. 1, before: PartsProof writes down your parts. 2, repair: the shop does its work. 3, after: PartsProof looks again and compares.](docs/images/steps.png)

## Install it

### From the Microsoft Store (easiest)

1. Open [PartsProof on the Microsoft Store](https://apps.microsoft.com/detail/9NZTX7W2LJ8V).
2. Press **Get** or **Install**.
3. Open **PartsProof** from the Start menu.

Microsoft has checked and signed this version, so Windows shouldn't warn you about it. It needs Windows 11, or Windows 10 version 1809 or newer.

### Without the Store

- **Setup file:** [download it](https://github.com/bhittu21/PartsProof/releases/latest/download/PartsProof-Setup.exe), open it and press **Install**. Then open **PartsProof** from your desktop.
- **USB stick:** [download PartsProof.exe](https://github.com/bhittu21/PartsProof/releases/latest/download/PartsProof.exe), put it on the stick and open it from there. Nothing is installed.

> [!NOTE]
> **Windows may warn you about these two downloads, or block them.** Only the Store version is signed by Microsoft. The next part says what to do.

### Windows warned me or blocked it

This can happen with the setup file or the USB stick version. The easiest fix is to [get PartsProof from the Microsoft Store](https://apps.microsoft.com/detail/9NZTX7W2LJ8V) instead. Otherwise, it depends on the message:

| What you see | What to do |
| --- | --- |
| A blue box: **Windows protected your PC** | If you downloaded PartsProof from this page and want to go on, click **More info**, then **Run anyway**. |
| **Smart App Control** blocked it | Use the Microsoft Store version. Please don't turn off your protection just for PartsProof. |
| A **virus or threat** was found | Don't run it. [Send us a picture of the message](https://github.com/bhittu21/PartsProof/issues/new) so we can check it. |

## How to use it

### 1. Before the repair

You need a USB stick and your phone.

1. Open PartsProof and press **1. Before service: save parts**. Wait for the list.
2. **Take a photo of the record code.** It looks like `C5B2-1F77`.
3. If a part has a yellow note, take a photo of that part or its sticker too. Don't open the computer if you're not sure how. Ask the shop to show you the part instead.
4. Plug in the USB stick and press **Copy to USB stick**. **Keep the stick at home.** If the shop replaces your drive, the list on the computer goes with it, but your stick still has a copy.

<div align="center"><img src="docs/images/window-before.png" width="760" alt="The PartsProof window after step 1, with a list of parts and a record code to photograph"></div>

### 2. During the repair

Ask the shop to write every part it replaces on the bill, and to give you the old parts back.

### 3. After the repair

1. Plug in the USB stick and open PartsProof. If it's gone from the computer, install it from the Microsoft Store again or open the copy on the stick. It finds the lists on your stick by itself.
2. Under **Compare with this saved record**, choose the list you saved before.
3. Press **2. After service: compare**.
4. Check that the **record code matches your photo**. If it doesn't, the saved list was changed or you picked a different one.

<div align="center"><img src="docs/images/window-after.png" width="760" alt="The PartsProof window after step 2, with one part missing, one changed and one to check by hand"></div>

*The video and both window pictures use made-up parts.*

## What the results mean

![Red: missing, changed or new, ask the shop. Yellow: not sure, check it yourself. Green: same serial number as before. Grey: same model, no serial number to compare.](docs/images/colors.png)

A **serial number** is like a name tag for one single part. Two parts can be the same model, but they should have different serial numbers.

**Red doesn't always mean cheating.** The shop may have replaced a broken part for you. Look at the bill, then ask politely.

### Check these yourself

No software can check everything, so these are your job:

![Eight things to check by hand: charger, screen, keyboard, sound and camera, ports, fan, Wi-Fi and screws](docs/images/byhand.png)

## Will it work on my computer?

| Your computer | Does it work? |
| --- | --- |
| **Windows 11** | Yes. Tested. |
| **Windows 10, 8 and 7** | Made for these, but not tested on them yet. Windows 8 and 7 need the setup file or the USB stick version, because the Store version is only for Windows 10 and 11. Windows 7 may need a free Microsoft add-on called .NET Framework 4. |
| **Mac, phone or tablet** | No. |

> [!IMPORTANT]
> **Check that your saved list looks right before you go to the shop.** Every version is tested on virtual Windows computers, which don't have a real battery, screen or RAM sticks. It hasn't been tried on a real laptop yet. PartsProof can't catch every swap, so use it together with your photos and the bill.

## Questions people ask

<details>
<summary><b>Can I use it without installing?</b></summary>
<br>

Yes. [Download PartsProof.exe](https://github.com/bhittu21/PartsProof/releases/latest/download/PartsProof.exe), put it on a USB stick and open it from there. Your lists are saved on the stick too.
</details>

<details>
<summary><b>Which parts can it check?</b></summary>
<br>

Motherboard, processor, RAM (memory), drives, battery, graphics and network card. On laptops, it also checks the screen and camera.

Some parts don't share a serial number. For those, PartsProof can only tell you that the model is the same, or ask you to check by hand.
</details>

<details>
<summary><b>My computer won't turn on. Can I still use it?</b></summary>
<br>

No, it needs Windows to be running. Ask the shop to write down the serial numbers of your parts before they start.
</details>

<details>
<summary><b>I can't find my saved list.</b></summary>
<br>

Press **Open records folder** in PartsProof. If you installed it, your lists are in **Documents**, in a folder called **PartsProof Records**. If you use it from a USB stick, that folder is on the stick.
</details>

<details>
<summary><b>Is my information private?</b></summary>
<br>

Yes. Your lists are saved only as files on your computer, and on your USB stick if you copy them there. They include your computer's name and serial numbers, so don't post them online. Read the [privacy policy](PRIVACY.md).
</details>

<details>
<summary><b>How do I remove it?</b></summary>
<br>

1. Open the Windows **Start** menu and type **Add or remove programs**. Open it.
2. Find **PartsProof** and choose **Uninstall**.
3. If you used the setup file, PartsProof asks if you also want to delete your saved lists. **Choose No if your computer still needs its "after" check.**

The Store version doesn't ask. Your lists stay in **Documents**, in the **PartsProof Records** folder, until you delete them.

If you copied PartsProof to a USB stick, delete **PartsProof.exe** and the **PartsProof Records** folder from the stick too.
</details>

## Get help

[Tell us here](https://github.com/bhittu21/PartsProof/issues/new). Say what happened and which Windows you have. You need a free GitHub account. If you add a picture, hide your serial numbers first.

## For developers

The code is in [`source`](source), the tests are in [`tests`](tests) and the setup program is in [`installer`](installer). [`AGENTS.md`](AGENTS.md) explains how to build and test. Every change is built and tried on Windows [automatically](https://github.com/bhittu21/PartsProof/actions).

The `.claude` and `tools` folders are helpers for AI coding agents from [agent-ready-repo](https://github.com/eugenelim/agent-ready-repo), used under its MIT license.

See [what changed in each version](docs/product/changelog.md).

## License

PartsProof is free under the [MIT License](LICENSE). You can use, copy, change, share and even sell it, as long as you keep the license text with it. It comes with no warranty.
