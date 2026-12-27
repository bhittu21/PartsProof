![PartsProof. Did your repair shop change your PC parts? Find out.](docs/images/hero.png)

# PartsProof

[![Latest release](https://img.shields.io/github/v/release/bhittu21/PartsProof?label=release&color=3A47E8)](https://github.com/bhittu21/PartsProof/releases/latest)
[![Tested on Windows](https://github.com/bhittu21/PartsProof/actions/workflows/windows.yml/badge.svg?branch=main)](https://github.com/bhittu21/PartsProof/actions/workflows/windows.yml)
[![MIT license](https://img.shields.io/badge/license-MIT-08683F)](LICENSE)

**Ready to use. Plug and play.** PartsProof is a free Windows program that makes a list of the parts inside your computer **before** a repair, then checks them again **after**. If a part is missing or different, it tells you.

### [⬇️ Download PartsProof for Windows](https://github.com/bhittu21/PartsProof/releases/latest/download/PartsProof-Setup.exe)

See pictures and guides on the [PartsProof website](https://bhittu21.github.io/PartsProof/).

- 🔌 **Plug and play.** Install it in a few clicks, or [run it straight from a USB stick](https://github.com/bhittu21/PartsProof/releases/latest/download/PartsProof.exe).
- 🔒 **Private.** It sends nothing over the internet.
- 🙌 **Made for everyone.** No tech skills or administrator password needed to install.
- 🧹 **Easy to remove.** Uninstall it like any other program.

> [!NOTE]
> **Windows may warn you about PartsProof, or block it.** It's new, and it isn't signed with a security certificate yet. [See what to do](#windows-warned-me-or-blocked-it).

## How it works

![Three steps. 1, before: PartsProof writes down your parts. 2, repair: the shop does its work. 3, after: PartsProof looks again and compares.](docs/images/steps.png)

## 📦 Install it

![1, download: get the setup file. 2, open it: double-click it, then press Install. 3, done: look for PartsProof on your desktop.](docs/images/install.png)

### Windows warned me or blocked it

Windows is careful with new programs from makers it doesn't know yet. What to do depends on the message:

| What you see | What to do |
| --- | --- |
| A blue box: **Windows protected your PC** | If you downloaded PartsProof from this page and want to go on, click **More info**, then **Run anyway**. |
| **Smart App Control** blocked it | Windows has no "allow" button for one program, so PartsProof can't run on that computer yet. Please don't turn off your protection just for PartsProof. |
| A **virus or threat** was found | Don't run it. [Send us a picture of the message](https://github.com/bhittu21/PartsProof/issues/new) so we can check it. |

## 🟢 Before you go to the shop

You need a USB stick and your phone.

1. **Open PartsProof** from your desktop.
2. Press **1. Before service: save parts** and wait for the list.
3. **Take a photo of the record code.** It looks like `C5B2-1F77`.
4. If a part has a yellow note, **take a photo of that part** or its sticker too. Don't open the computer if you're not sure how. Ask the shop to show you the part instead.
5. Plug in the USB stick and press **Copy to USB stick**. **Keep the stick at home.** If the shop replaces your drive, the list on the computer goes with it, but your stick still has a copy.

![The PartsProof window after step 1, with a list of parts and a record code to photograph](docs/images/window-before.png)

## 🔧 While it's being repaired

Ask the shop to write every part it replaces on the bill, and to give you the old parts back.

## 🔍 When you get it back

1. Plug in the **USB stick** and open PartsProof. If it's gone from the computer, open the copy on the stick.
2. Under **Compare with this saved record**, choose the list you saved before.
3. Press **2. After service: compare**.
4. Check that the **record code matches your photo**. If it doesn't, the saved list was changed or you picked a different one.
5. Look at the colors.

![The PartsProof window after step 2, with one part missing, one changed and one to check by hand](docs/images/window-after.png)

*Both window pictures use made-up parts. The window may look a little different on your computer.*

## What do the colors mean?

![Red: missing, changed or new, ask the shop. Yellow: not sure, check it yourself. Green: same serial number as before. Grey: same model, no serial number to compare.](docs/images/colors.png)

A **serial number** is like a name tag for one single part. Two parts can be the same model, but they should have different serial numbers.

**Red doesn't always mean cheating.** The shop may have replaced a broken part for you. Look at the bill, then ask politely.

## Now check these yourself

No software can check everything, so these are your job:

![Eight things to check by hand: charger, screen, keyboard, sound and camera, ports, fan, Wi-Fi and screws](docs/images/byhand.png)

## 🧹 Remove it

1. Open the Windows **Start** menu and type **Add or remove programs**. Open it.
2. Find **PartsProof** and choose **Uninstall**.
3. PartsProof asks if you also want to delete your saved lists. **Choose No if your computer still needs its "after" check.**

If you copied PartsProof to a USB stick, delete **PartsProof.exe** and the **PartsProof Records** folder from the stick too.

## 💻 Will it work on my computer?

| | |
| --- | --- |
| **Windows 11** | Yes. Tested. |
| **Windows 10, 8 and 7** | Made for these, but not tested on them yet. Windows 7 may need a free Microsoft add-on called .NET Framework 4. |
| **Mac, phone or tablet** | No. |

**Good to know:** every version is tested on virtual Windows computers, which don't have a real battery, screen or RAM sticks. It hasn't been tried on a real laptop yet. So when you save your list, check that the parts look right before you go to the shop. PartsProof can't catch every swap, so use it together with your photos and the bill.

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

Yes. Your lists are saved only as files on your computer, and on your USB stick if you copy them there. They include your computer's name and serial numbers, so don't post them online.
</details>

## Found a problem?

[Tell us here](https://github.com/bhittu21/PartsProof/issues/new). Say what happened and which Windows you have. You need a free GitHub account. If you add a picture, hide your serial numbers first.

## For developers

The code is in [`source`](source), the tests are in [`tests`](tests) and the setup program is in [`installer`](installer). [`AGENTS.md`](AGENTS.md) explains how to build and test. Every change is built and tried on Windows [automatically](https://github.com/bhittu21/PartsProof/actions).

The `.claude` and `tools` folders are helpers for AI coding agents from [agent-ready-repo](https://github.com/eugenelim/agent-ready-repo), used under its MIT license.

## License

PartsProof is free under the [MIT License](LICENSE). You can use, copy, change, share and even sell it, as long as you keep the license text with it. It comes with no warranty.
