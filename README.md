# aacsharp 

A simple winform app of aac 
using dotnet 8.0 construction

---

## 📝 Table of Contents

- [Build](#build)  
- [Installation](#installation)  
- [Usage](#usage)  
- [Configuration](#configuration)  
- [Contributing](#contributing)  
- [License](#license)  

---

## 🚀 Build

- Build app: `dontnet build`  
- Clean project: `dotnet clean`
- Build Release 32-bit : `dotnet publish -c Release -r win-x86 -p:PublishSingleFile=true --self-contained true`
- Build Release 64-bit : `dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true`
---

## 💾 Installation

**Requirements:**
- OS: Only Windows 11 before test  
- Dependencies: https://github.com/waterthreshold/aac.git

**Steps:**
```bash
# Clone the repository
git clone https://github.com/waterthreshold/aac.git

cp -af  acc/assets/ <acc.exe same directory>

## Run aac.exe