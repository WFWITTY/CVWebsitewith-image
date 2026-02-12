# CV Website Project - Optimization & Refactor

This project has been updated to ensure full compatibility between **Linux (GitHub Codespaces)** and **Windows (Visual Studio)**, while improving the overall UI/UX of the application.

## 🛠 Key Changes & Improvements

### 1. Project Structure Refactor
- **Root Alignment:** Moved the `.csproj` and `Program.cs` to the root directory. This fixes "Port Forwarding" issues in Codespaces and matches the standard Visual Studio MVC template structure.
- **Cleanup:** Removed nested subfolders (`CVWebsite/CVWebsite/...`) to prevent pathing errors and "Ambiguous View" conflicts.

### 2. Tax Calculator Upgrade
- **Enhanced UI:** Replaced the plain text form with a modern Bootstrap Card design.
- **Structured Results:** Instead of a single string, results are now displayed in a formatted table with:
    - Currency formatting (₦)
    - Red highlights for tax deductions
    - Green highlights for net take-home pay
- **Animation:** Added a subtle "Fade-In" CSS animation (`animate__fadeInUp`) when results are calculated.

### 3. Cross-Platform Compatibility
- **Case Sensitivity Fixes:** Renamed View files and Controller actions to ensure strict "PascalCase" matching. This prevents **404 Errors** when moving the project from Linux (case-sensitive) to Windows.
- **Target Framework:** Set to **.NET 8.0** to ensure it runs on the most stable Long Term Support (LTS) runtime.

### 4. Routing & Controller Logic
- **Unified Controller:** All views (Home, Experience, Education, Skills, and Tax Calculator) are now routed through `CVController.cs`.
- **Privacy Page:** Fixed the broken footer link by adding the `Privacy` action to the `CVController`.
- **Database Fallback:** The `GetCVData()` method remains the primary data provider to ensure the site displays correctly even if a local MySQL instance is not configured.

## How to Run (Visual Studio)
1. Open the folder and double-click `CVWebsite.csproj`.
2. Visual Studio will automatically restore the NuGet packages and recreate the `.sln` file.
3. Press **F5** or click **Start** to run the application.

---
*Developed with an eye for detail and optimized for .NET 8.0.*