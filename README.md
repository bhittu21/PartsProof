![PartsProof. Did your repair shop change your PC parts? Find out.](docs/images/hero.png)

# PartsProof

PartsProof is a small Windows program. It makes a list of the parts inside your computer **before** a repair, then checks them again **after**. If a part is missing or different, it tells you.

### [⬇️ Download PartsProof.exe](https://github.com/bhittu21/PartsProof/raw/HEAD/PartsProof.exe)

It is free, there is nothing to install, and it sends nothing over the internet.

> [!IMPORTANT]
> **This is an early test version (0.9 beta).** It has been tested with made-up parts, but not yet on a real Windows computer. Try it on your own PC first, and don't use it as your only proof.

## How it works

![Three steps. 1, before: PartsProof writes down your parts. 2, repair: the shop does its work. 3, after: PartsProof looks again and compares.](docs/images/steps.png)

## 🟢 Before you go to the shop

You need a USB stick and your phone.

1. **Download PartsProof** and copy it to the USB stick.
2. **Open PartsProof from the USB stick** on the computer that needs repair.
3. Press **1. Before service: save parts** and wait for the list.
4. **Take a photo of the record code.** It looks like `3A9E-CC8A`.
5. If a part has a yellow note, **take a photo of that part** or its sticker too. Don't open the computer if you're not sure how. Ask the shop to show you the part instead.
6. **Take the USB stick home.** Your saved list is on it, in a folder called **PartsProof Records**.

![The PartsProof window after step 1, with a list of parts and a record code to photograph](docs/images/window-before.png)

## 🔧 While it's being repaired

Ask the shop to write every part it replaces on the bill, and to give you the old parts back.

## 🔍 When you get it back

1. Plug in the **same USB stick** and open PartsProof.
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

## Questions people ask

<details>
<summary><b>Windows shows a warning when I open it. Why?</b></summary>
<br>

PartsProof is new and doesn't have a paid security certificate yet, so Windows may say it doesn't recognize it. If you downloaded it from this page and want to go on, click **More info**, then **Run anyway**. If you're not comfortable with that, don't run it.

Windows may also ask if PartsProof can make changes to your device. It asks for this permission so it can read more details, such as how many hours a drive has been used.
</details>

<details>
<summary><b>Which parts can it check?</b></summary>
<br>

Motherboard, processor, RAM (memory), drives, battery, graphics and network card. On laptops, it also checks the screen and camera.

Some parts don't share a serial number. For those, PartsProof can only tell you that the model is the same, or ask you to check by hand.
</details>

<details>
<summary><b>Does it work on my computer?</b></summary>
<br>

It's made for Windows 7, 8, 10 and 11. Windows 7 may need a free Microsoft add-on called .NET Framework 4. It doesn't work on Mac, phones or tablets.
</details>

<details>
<summary><b>My computer won't turn on. Can I still use it?</b></summary>
<br>

No, it needs Windows to be running. Ask the shop to write down the serial numbers of your parts before they start.
</details>

<details>
<summary><b>I can't find my saved list.</b></summary>
<br>

Press **Open records folder** in PartsProof. The folder is normally next to the program. If PartsProof can't save there, it uses your **Documents** folder instead. In that case, copy the **PartsProof Records** folder to your USB stick before the repair.
</details>

<details>
<summary><b>Is my information private?</b></summary>
<br>

Yes. Your lists are saved only as files on your USB stick or computer. They include your computer's name and serial numbers, so don't post them online.
</details>

## Found a problem?

[Tell us here](https://github.com/bhittu21/PartsProof/issues/new). Say what happened and which Windows you have. You need a free GitHub account. If you add a picture, hide your serial numbers first.

## For developers

The code is in [`source`](source). On Windows, run `build.bat` to build it with the compiler that comes with .NET Framework 4.

## License

PartsProof is free under the [MIT License](LICENSE). You can use, copy, change, share and even sell it, as long as you keep the license text with it. It comes with no warranty.
