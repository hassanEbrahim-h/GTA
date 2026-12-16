# Setting Up Your New Unity Project

You've created a new Unity project called "GTA". Now you need to copy all the scripts and assets into it.

## Step 1: Find Your New Unity Project Location

Your new Unity project should be located somewhere like:
- `~/Documents/Unity Projects/GTA/` (Mac)
- `C:\Users\YourName\Documents\Unity Projects\GTA\` (Windows)

**To find it:**
1. In Unity Hub, right-click your "GTA" project
2. Click "Show in Finder" (Mac) or "Show in Explorer" (Windows)
3. Note the full path

## Step 2: Copy All Files

You need to copy the entire `Assets` folder structure from this project to your new Unity project.

### Option A: Using Finder/Explorer (Easiest)

1. **Open both folders:**
   - Current project: `/Users/athul/GTAPrototype/Assets`
   - New project: `[Your Unity Project Path]/Assets`

2. **Copy these folders/files:**
   - `Assets/Input/` → Copy entire folder
   - `Assets/Scripts/` → Copy entire folder
   - `Assets/Materials/` → Copy entire folder (if you have materials)
   - `Assets/Prefabs/` → Copy entire folder (if you have prefabs)
   - `Assets/Scenes/` → Copy entire folder (if you have scenes)

3. **Also copy:**
   - `README.md`
   - `QUICK_START.md`

### Option B: Using Terminal (Mac/Linux)

```bash
# Replace [YOUR_UNITY_PROJECT_PATH] with your actual path
UNITY_PROJECT="/path/to/your/Unity/Projects/GTA"

# Copy Assets folder structure
cp -r /Users/athul/GTAPrototype/Assets/Input "$UNITY_PROJECT/Assets/"
cp -r /Users/athul/GTAPrototype/Assets/Scripts "$UNITY_PROJECT/Assets/"
cp -r /Users/athul/GTAPrototype/Assets/Materials "$UNITY_PROJECT/Assets/"
cp -r /Users/athul/GTAPrototype/Assets/Prefabs "$UNITY_PROJECT/Assets/"
cp -r /Users/athul/GTAPrototype/Assets/Scenes "$UNITY_PROJECT/Assets/"

# Copy documentation
cp /Users/athul/GTAPrototype/README.md "$UNITY_PROJECT/"
cp /Users/athul/GTAPrototype/QUICK_START.md "$UNITY_PROJECT/"
```

### Option C: Using Unity Package (Recommended)

1. In Unity Editor, open your NEW "GTA" project
2. Go to `Assets > Import Package > Custom Package...`
3. But first, we need to export from the old project...

**Actually, just copy the folders directly - it's simpler!**

## Step 3: Open Your New Project in Unity

1. Open Unity Hub
2. Click on your "GTA" project to open it
3. Wait for Unity to import all the scripts (you'll see "Compiling..." in the bottom right)

## Step 4: Install Input System Package

**CRITICAL:** You must install the Input System package!

1. In Unity Editor: `Window > Package Manager`
2. Switch dropdown to "Unity Registry"
3. Search for "Input System"
4. Click "Install"
5. When prompted: Click "Yes" to disable old Input Manager (or "No" to keep both)

## Step 5: Verify Scripts Are Imported

1. In Project window, navigate to `Assets/Scripts`
2. You should see all the script folders:
   - NPC/
   - Player/
   - UI/
   - Utils/
   - Vehicle/
   - World/

3. Check that scripts compile:
   - Look at bottom-right corner - should say "All compiler errors have to be fixed before you can enter playmode"
   - If you see errors, check the Console window

## Step 6: Follow Quick Start Guide

Now follow the `QUICK_START.md` guide to set up your scene!

---

## Troubleshooting

**Scripts show errors:**
- Make sure Input System package is installed
- Check Console window for specific errors
- Ensure all namespaces are correct

**Can't find scripts in Add Component menu:**
- Wait for Unity to finish compiling
- Check that scripts are in `Assets/Scripts` folder
- Try refreshing: `Assets > Refresh` (or Ctrl/Cmd + R)

**Input System errors:**
- Make sure Input System package is installed
- Check `PlayerInputActions.inputactions` is in `Assets/Input/` folder

