<div align="center">
  <img src="assets/icon_256.png" width="96" height="96" alt="TaskbarHoverZoom Icon" />
  <h1>TaskbarHoverZoom</h1>
  <p><strong>macOS-style 120fps Dock Wave magnification, mirror reflection, radial glow &amp; glass border for your native Windows taskbar — in a single ~63 KB portable app.</strong></p>

  <p>
    <img src="https://img.shields.io/badge/Platform-Windows%2010%20%2F%2011-0078D6?style=for-the-badge&logo=windows" alt="Windows 10/11" />
    <img src="https://img.shields.io/badge/Size-~63%20KB-34d399?style=for-the-badge" alt="63 KB" />
    <img src="https://img.shields.io/badge/Idle%20CPU-0%25-38bdf8?style=for-the-badge" alt="0% Idle CPU" />
    <img src="https://img.shields.io/badge/License-MIT-a78bfa?style=for-the-badge" alt="MIT License" />
  </p>
</div>

![TaskbarHoverZoom Preview](assets/preview.png)

---

## ✨ What Does It Do?

**TaskbarHoverZoom** brings the signature **macOS Dock magnification & wave effect** directly to your **existing Windows taskbar** — without replacing Explorer, without heavy dock apps, and without breaking your current taskbar setup.

### Key Features
- **⚡ 120fps 2-Tier Proximity Dock Wave:** Smooth critically-damped spring zoom-in & zoom-out, dynamically scaling 1st neighbors (up to 90% at edge) and 2nd neighbors (28% of 1st neighbor).
- **🧲 Magnetic Cursor-Follow:** Subtle bounded cursor-follow parallax on the hovered icon.
- **🪞 Subtle Mirror Reflection:** Glass-style fade-out reflection underneath zoomed icons (with Settings toggle).
- **✨ Per-Pixel Radial Glow & Glass Border:** Customizable glow color, intensity, corner radius, animation speed, and border toggle.
- **🖱️ Upper-Click & Hysteresis Support:** Even when an icon zooms above the taskbar edge, clicking the upper zoomed area still opens/switches the app seamlessly.
- **🪶 Ultra-Lightweight (~63 KB, 0% Idle CPU):** Adaptive tick rate automatically sleeps at 0% CPU when your mouse leaves the taskbar, and switches to 120fps (`timeBeginPeriod(1)`) only while hovering.
- **🎛️ Built-in Dark Settings GUI & System Tray:** Control every visual setting live, with persistent config (`%AppData%\TaskbarHoverZoom\settings.ini`) and optional **Run at Windows Startup**.
- **🔒 Safe & Portable:** Single `.exe`, zero external dependencies (uses built-in Windows `.NET Framework 4.0`), single-instance lock, DPI-aware, no DLL injection.

---

## 🚀 Download & Run (No Installation Needed)

1. Go to the **[Releases](https://github.com/myfunuiai-del/TaskbarHoverZoom/releases)** page and download `TaskbarHoverZoom.exe`.
2. Double-click `TaskbarHoverZoom.exe` — it runs silently in your **System Tray**.
3. Hover over any taskbar icon to see the **60fps Dock Wave** in action!
4. **Double-click** (or right-click → **Settings**) the tray icon to customize glow, border, zoom scale, or enable **Run at Windows Startup**.

---

## 🎨 Complete macOS-Style Taskbar Setup (Recommended Companion Apps)

`TaskbarHoverZoom` is designed to work **conflict-free** alongside the best free Windows taskbar customization tools:

- **Center Taskbar Icons (Windows 10):** [TaskbarX](https://github.com/ChrisAnd1998/TaskbarX) — Centers your taskbar icons automatically with smooth animations. *(Windows 11 already has built-in centered icons!)*
- **Transparent / Blurred / Acrylic Taskbar:** [TranslucentTB](https://github.com/TranslucentTB/TranslucentTB) — Makes your taskbar Clear, Blurred, or Acrylic with dynamic desktop/maximized states.

Combine **TaskbarX + TranslucentTB + TaskbarHoverZoom** for a super clean, lightweight macOS-like taskbar on Windows!

---

## 🔄 Lightweight Alternative To

Looking for macOS Dock-style icon magnification without replacing your Windows taskbar or running heavy background suites? **TaskbarHoverZoom** is a 60 KB, 0% idle CPU alternative to:

- **MyDockFinder** *(paid / heavy RAM & GPU usage)*
- **Winstep Nexus Dock** *(replaces native taskbar)*
- **RocketDock** *(discontinued / outdated)*
- **ObjectDock** *(heavy & paid)*

Unlike full dock replacements, **TaskbarHoverZoom** keeps your native Windows 10/11 taskbar, Start menu, and System Tray intact.

---

## 🛠️ Build From Source

No Visual Studio required! Just run `build.bat` on any Windows 10/11 PC (uses the built-in `.NET Framework 4.0` C# compiler):

```bat
build.bat
```

Output will be compiled to `dist\TaskbarHoverZoom.exe`.

---

## 📄 License

MIT License — free to use, modify, and share.
