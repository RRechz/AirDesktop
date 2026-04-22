# 🌬️ AirDesktop - An AI-powered note-taking app from AirNote

[![Platform](https://img.shields.io/badge/windows-platform?style=for-the-badge&label=platform&labelColor=21262d&color=6e7681)](https://www.windows.com) [![OS](https://img.shields.io/badge/10/11-level?style=for-the-badge&logo=windows&logoColor=3cd382&label=Version&labelColor=21262d&color=ff663b)](https://www.windows.com) [![Release](https://img.shields.io/github/v/release/RRechz/AirDesktop?display_name=tag&style=for-the-badge&logo=github&labelColor=21262d&color=1f6feb)](https://github.com/RRechz/AirDesktop/releases)

**AirDesktop** is a minimalist, AI-powered, local-first workspace. Let AirNote’s AI writing assistant—adapted from Kai for Desktop—help you with your notes.

AirDesktop is an open-source adaptation of AirNote's AI Notes concept designed for Windows devices.

![AirDesktop Banner](https://img.shields.io/badge/WinUI_3-0078D4?style=for-the-badge&logo=windows&logoColor=white) ![.NET 8](https://img.shields.io/badge/.NET_8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white) ![Local First](https://img.shields.io/badge/Local_First-10B981?style=for-the-badge&logo=shield&logoColor=white) ![AI Powered](https://img.shields.io/badge/AI_Powered_by_Kai-F59E0B?style=for-the-badge&logo=googlebard&logoColor=white)

---

## ✨ Key features adapted from [AirNote](https://www.airnote.com.tr)
### 🤖 Kai: Full-Service Writing Assistant  
It’s not just a text-generating bot; it’s a fully-featured assistant that can read, edit, and interact with your notes.
* **Smart Action Plans:** Kai can create, delete, or organize notes based on your commands (JSON-based action architecture).
* **Different Personalities:** Configure Kai as an *Academic Researcher*, *Creative Mind*, or *Professional Strategist* based on your needs.

### 🎨 Minimalist and User-Centric Interface  
A clean, monochromatic (black and white) interface stripped of unnecessary details, designed to help you focus solely on your work.

---

## 🚀 Setup (Non-Stable!)  
If you want to try it out right away without having to compile the app:
1. Go to the [Releases](https://github.com/RRechz/AirDesktop/releases/latest) tab.
2. Download the latest `AirDesktop_Setup.exe` file.
3. Double-click to complete the installation in seconds. (All necessary Windows App SDK components are automatically configured.)

NOTE: The application currently officially supports only the Turkish language.

---

## 👨‍💻Developed by
* Mustafa Burak "RRechz" Özcan

## 🛠️ for Developer

If you want to compile and develop the project on your own machine (subject to the license terms):

### Requirements
* [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)
* .NET 8.0 SDK
* Windows App SDK / WinUI 3 components

### Run
```bash
# Clone repo
git clone https://github.com/RRechz/AirDesktop.git

# go FOlder
cd AirDesktop

# Projeyi çalıştırın
dotnet run
